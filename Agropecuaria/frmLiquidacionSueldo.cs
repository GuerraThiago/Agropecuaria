using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Agropecuaria
{
    public partial class frmLiquidacionSueldo : Form
    {
        public frmLiquidacionSueldo()
        {
            InitializeComponent();
        }

        #region Variables del formulario
        // "B" = buscando, "C" = en espera
        string myEstado = "C";
        // Evita recalcular mientras se cargan los controles
        bool bCargando = true;
        static readonly string[] importes = { "VIATICO", "NAFTA", "PULVERIZADORA", "AJUSTE", "ADELANTOS", "PRESTAMOS", "TRANSFERENCIA" };
        // Liquidación del empleado y el período que se ven en pantalla
        clsLiquidacion myLiquidacion = null;
        #endregion

        #region Métodos del formulario
        // Muestra u oculta botones y habilita la búsqueda según el estado
        private void ActivarControles()
        {
            bool buscando = myEstado == "B";
            this.btnBuscar.Visible = !buscando;
            this.btnCancelar.Visible = buscando;
            this.gpbLegajoBusqueda.Enabled = buscando;
            this.gpbPuestoBusqueda.Enabled = buscando;
            bool hay = myLiquidacion != null;
            btnImprimir.Enabled = hay;
            btnCerrar.Enabled = hay && !myLiquidacion.Cerrada && myLiquidacion.TieneMovimientos;
            btnPagar.Enabled = hay && myLiquidacion.Estado == "C";
            btnAnular.Enabled = hay && myLiquidacion.Estado == "C";
        }

        // Carga los empleados que cumplen la búsqueda (todos, si no se buscó nada)
        private void CargarGrillaEmpleados()
        {
            clsEmpleado anterior = clsEmpleado.DesdeGrilla(dgvEmpleados);

            bCargando = true;
            dgvEmpleados.AutoGenerateColumns = false;
            DateTime fecha = dtpFecha.Value.Date;
            // Un empleado dado de baja se sigue viendo si trabajó o tiene algo para liquidar en ese mes
            dgvEmpleados.DataSource = clsMetodos.GetSql(
                "select e.*, case l.ESTADO when 'C' then 'Cerrada' when 'P' then 'Pagada' else 'Borrador' end as ESTADO"
                + " from Vista_Empleados e"
                + " left join LIQUIDACION l on l.COD_EMPLEADOS = e.COD_EMPLEADOS and l.ESTADO in ('C', 'P') and @fecha between l.DESDE and l.HASTA"
                + " where CONVERT(varchar(12), e.LEGAJO) like @legajo and (@puesto = 0 or e.COD_PUESTO = @puesto)"
                + " and (e.FECHA_BAJA is null or e.FECHA_BAJA >= @mes or l.NUMERO is not null"
                + "   or exists (select 1 from Vista_Extras x where x.COD_EMPLEADOS = e.COD_EMPLEADOS and x.AÑOS = year(@mes) and x.COD_MESES = month(@mes))"
                + "   or exists (select 1 from Vista_Descuentos d where d.COD_EMPLEADOS = e.COD_EMPLEADOS and d.AÑOS = year(@mes) and d.COD_MESES = month(@mes)))"
                + " order by e.APELLIDO, e.NOMBRE",
                clsMetodos.Par("@fecha", fecha),
                clsMetodos.Par("@mes", new DateTime(fecha.Year, fecha.Month, 1)),
                clsMetodos.Par("@legajo", clsMetodos.EmpiezaCon(txtLegajo.Text.Trim())),
                clsMetodos.Par("@puesto", clsMetodos.Entero(cboPuesto.SelectedValue)));
            // Si el empleado que estaba elegido sigue en la lista, lo vuelvo a elegir
            foreach (DataGridViewRow fila in dgvEmpleados.Rows)
            {
                if (anterior != null && clsMetodos.Entero(fila.Cells["COD_EMPLEADOS"].Value) == anterior.COD_EMPLEADOS)
                {
                    dgvEmpleados.CurrentCell = fila.Cells["APELLIDO"];
                    break;
                }
            }
            bCargando = false;
            Liquidar();
        }

        // Calcula y muestra la liquidación del empleado elegido
        private void Liquidar()
        {
            clsEmpleado empleado = clsEmpleado.DesdeGrilla(dgvEmpleados);
            myLiquidacion = empleado == null ? null : new clsLiquidacion(empleado, dtpFecha.Value.Date);

            dgvRegistroHoras.AutoGenerateColumns = false;
            dgvExtra.AutoGenerateColumns = false;
            dgvDescuentos.AutoGenerateColumns = false;
            dgvRegistroHoras.DataSource = myLiquidacion == null ? null : myLiquidacion.Registros;
            dgvExtra.DataSource = myLiquidacion == null ? null : myLiquidacion.Extras;
            dgvDescuentos.DataSource = myLiquidacion == null ? null : myLiquidacion.Descuentos;

            lblPeriodo.Text = myLiquidacion == null ? "" : "Período: " + myLiquidacion.Periodo;
            lblPresentismo.Text = myLiquidacion == null ? "" : myLiquidacion.PresentismoTexto
                + (myLiquidacion.Cuenta.Presentismo > 0 ? " = " + clsMetodos.Mostrar(myLiquidacion.Cuenta.Presentismo) : "");
            clsCalculo cuenta = myLiquidacion == null ? new clsCalculo() : myLiquidacion.Cuenta;
            txtSueldo.Text = clsMetodos.Mostrar(cuenta.ImporteJornadas + cuenta.ImporteHorasExtras);
            txtExtras.Text = clsMetodos.Mostrar(cuenta.TotalExtras);
            txtAdelantos.Text = clsMetodos.Mostrar(cuenta.TotalDescuentos);
            txtTotal.Text = clsMetodos.Mostrar(cuenta.Total);
            txtSaldoAnterior.Text = clsMetodos.Mostrar(cuenta.SaldoAnterior);
            txtSaldoSiguiente.Text = clsMetodos.Mostrar(cuenta.SaldoSiguiente);
            lblEstado.Text = myLiquidacion == null ? "" : myLiquidacion.EstadoTexto;
            lblAvisos.Text = myLiquidacion == null ? "" : string.Join(Environment.NewLine, myLiquidacion.Avisos);
            ActivarControles();
        }

        // Liquida a todos los empleados de la lista, con el filtro que tenga puesto. Quedan afuera, y se
        // informan, los que no tienen movimientos y los mensuales antes del día 16: cobran al cerrar el mes.
        private List<clsLiquidacion> LiquidarLista(out string omitidos)
        {
            List<clsLiquidacion> lista = new List<clsLiquidacion>();
            List<string> mensuales = new List<string>();
            List<string> vacios = new List<string>();
            foreach (DataRow fila in ((DataTable)dgvEmpleados.DataSource).Rows)
            {
                clsLiquidacion liq = new clsLiquidacion(clsEmpleado.DesdeFila(fila), dtpFecha.Value.Date);
                string nombre = liq.Empleado.APELLIDO + ", " + liq.Empleado.NOMBRE;
                if (!liq.TieneMovimientos)
                {
                    vacios.Add(nombre);
                }
                else if (liq.Periodo.Codigo == clsPeriodo.Mensual && dtpFecha.Value.Day <= 15)
                {
                    mensuales.Add(nombre);
                }
                else
                {
                    lista.Add(liq);
                }
            }
            omitidos = (vacios.Count == 0 ? "" : "Sin movimientos en el período: " + Resumir(vacios, "; ") + ".")
                + (vacios.Count > 0 && mensuales.Count > 0 ? "\n" : "")
                + (mensuales.Count == 0 ? "" : "Cobran por mes (elija una fecha desde el día 16): " + Resumir(mensuales, "; ") + ".");
            return lista;
        }

        // Hasta 10 elementos, para que el mensaje entre en la pantalla
        private static string Resumir(List<string> textos, string separador)
        {
            return textos.Count <= 10
                ? string.Join(separador, textos)
                : string.Join(separador, textos.GetRange(0, 10)) + separador + "y " + (textos.Count - 10) + " más";
        }
        #endregion

        #region Eventos del formulario
        private void frmLiquidacionSueldo_Load(object sender, EventArgs e)
        {
            clsMetodos.AgregarColumna(dgvEmpleados, "ESTADO", "ESTADO", 80);
            clsMetodos.AgregarColumna(dgvExtra, "AJUSTE", "AJUSTE", 80);
            clsMetodos.AgregarColumna(dgvExtra, "DETALLE", "DETALLE", 160);
            clsMetodos.AgregarColumna(dgvDescuentos, "CUOTA_NOMBRE", "CUOTA", 70);
            foreach (DataGridView grilla in new[] { dgvExtra, dgvDescuentos })
            {
                foreach (DataGridViewColumn columna in grilla.Columns)
                {
                    if (Array.IndexOf(importes, columna.DataPropertyName) >= 0) clsMetodos.FormatoImportes(grilla, columna.Name);
                }
            }
            clsMetodos.CargarCombo(cboPuesto, "PUESTO_TRABAJO", "NOMBRE_PUESTO", "COD_PUESTO");
            cboPuesto.SelectedIndex = -1;
            ActivarControles();
            CargarGrillaEmpleados();
        }

        private void dgvEmpleados_SelectionChanged_1(object sender, EventArgs e)
        {
            if (!bCargando) Liquidar();
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            if (!bCargando) CargarGrillaEmpleados();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            myEstado = "B";
            ActivarControles();
            txtLegajo.Focus();
        }

        // Termina la búsqueda y vuelve a mostrar todos los empleados
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            bCargando = true;
            txtLegajo.Text = "";
            cboPuesto.SelectedIndex = -1;
            myEstado = "C";
            ActivarControles();
            CargarGrillaEmpleados();
        }

        private void txtLegajo_TextChanged(object sender, EventArgs e)
        {
            if (!bCargando) CargarGrillaEmpleados();
        }

        private void cboPuesto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!bCargando) CargarGrillaEmpleados();
        }

        // Comprobante del empleado elegido
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            Liquidar(); // con los datos del momento
            if (myLiquidacion == null) return;
            VistaPrevia(new List<clsLiquidacion> { myLiquidacion });
        }

        // Comprobantes de todos los empleados de la lista
        private void btnImprimirTodo_Click(object sender, EventArgs e)
        {
            string omitidos;
            List<clsLiquidacion> todos = LiquidarLista(out omitidos);
            if (omitidos != "")
            {
                clsMetodos.Avisar((todos.Count == 0 ? "No hay nada para imprimir.\n\n" : "Se van a mostrar " + todos.Count + " comprobantes.\n\n") + omitidos);
            }
            if (todos.Count > 0) VistaPrevia(todos);
        }

        #region Cierre
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Liquidar(); // con los datos del momento
            clsLiquidacion liq = myLiquidacion;
            if (liq == null || liq.Cerrada) return;
            if (!clsMetodos.Confirmar("¿Cerrar la liquidación de " + liq.Empleado.APELLIDO + ", " + liq.Empleado.NOMBRE + "?\n" + liq.Periodo
                + "\nTotal a cobrar: " + clsMetodos.Mostrar(liq.Cuenta.Total)
                + (liq.Avisos.Count == 0 ? "" : "\n\nPara revisar:\n- " + string.Join("\n- ", liq.Avisos))
                + "\n\nDespués del cierre no se pueden cambiar las jornadas, faltas, extras ni adelantos de este período.")) return;
            clsMetodos.Intentar(() => clsLiquidacion.Cerrar(liq.Empleado, dtpFecha.Value.Date, liq));
            CargarGrillaEmpleados();
        }

        // Cierra las de todos los empleados de la lista. Si una no se puede cerrar, sigue con las demás y lo informa.
        private void btnCerrarTodos_Click(object sender, EventArgs e)
        {
            string omitidos;
            List<clsLiquidacion> abiertas = LiquidarLista(out omitidos).FindAll(l => !l.Cerrada);
            if (abiertas.Count == 0)
            {
                clsMetodos.Avisar("No hay liquidaciones para cerrar en este período." + (omitidos == "" ? "" : "\n\n" + omitidos));
                return;
            }
            decimal total = 0;
            List<string> revisar = new List<string>();
            foreach (clsLiquidacion liq in abiertas)
            {
                total += liq.Cuenta.Total;
                if (liq.Avisos.Count > 0) revisar.Add(liq.Empleado.APELLIDO + ": " + string.Join(" ", liq.Avisos));
            }
            if (!clsMetodos.Confirmar("¿Cerrar " + abiertas.Count + " liquidaciones por un total de " + clsMetodos.Mostrar(total) + "?"
                + (revisar.Count == 0 ? "" : "\n\nPara revisar:\n- " + Resumir(revisar, "\n- "))
                + (omitidos == "" ? "" : "\n\nQuedan afuera:\n" + omitidos))) return;

            int cerradas = 0;
            List<string> errores = new List<string>();
            foreach (clsLiquidacion liq in abiertas)
            {
                try
                {
                    clsLiquidacion.Cerrar(liq.Empleado, dtpFecha.Value.Date, liq);
                    cerradas++;
                }
                catch (clsAvisoException ex)
                {
                    errores.Add(liq.Empleado.APELLIDO + ": " + ex.Message);
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    errores.Add(liq.Empleado.APELLIDO + ": " + clsMetodos.MensajeDeError(ex));
                }
            }
            CargarGrillaEmpleados();
            if (errores.Count > 0)
            {
                clsMetodos.Avisar("Se cerraron " + cerradas + " de " + abiertas.Count + ". No se pudo cerrar:\n- " + Resumir(errores, "\n- "));
            }
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            if (myLiquidacion == null || !clsMetodos.Confirmar("¿Marcar como pagada hoy la liquidación n.º " + myLiquidacion.Numero + "?\n\n"
                + "Una liquidación pagada ya no se puede anular. Si después hay que corregir algo, se carga un ajuste en el período siguiente.")) return;
            clsMetodos.Intentar(() => clsLiquidacion.Pagar(myLiquidacion.Numero, DateTime.Today));
            CargarGrillaEmpleados();
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (myLiquidacion == null || !clsMetodos.Confirmar("¿Anular la liquidación n.º " + myLiquidacion.Numero
                + "?\n\nEl período vuelve a quedar abierto para corregirlo. Al cerrarlo otra vez recibe un número nuevo.")) return;
            clsMetodos.Intentar(() => clsLiquidacion.Anular(myLiquidacion.Numero));
            CargarGrillaEmpleados();
        }
        #endregion

        // Resumen del período en Excel, con un empleado por fila
        private void btnExcel_Click(object sender, EventArgs e)
        {
            string omitidos;
            List<clsLiquidacion> todos = LiquidarLista(out omitidos);
            if (todos.Count == 0)
            {
                clsMetodos.Avisar("No hay nada para exportar.\n\n" + omitidos);
                return;
            }
            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Libro de Excel (*.xlsx)|*.xlsx";
                dialogo.FileName = "Liquidacion " + dtpFecha.Value.ToString("yyyy-MM-dd") + ".xlsx";
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Exportar(dialogo.FileName, todos);
                    MessageBox.Show("Se exportaron " + todos.Count + " liquidaciones." + (omitidos == "" ? "" : "\n\n" + omitidos),
                        "EXCEL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    if (!(ex is System.IO.IOException) && !(ex is UnauthorizedAccessException)) throw;
                    clsMetodos.Avisar("No se pudo guardar el archivo. Si está abierto en Excel, ciérrelo y pruebe de nuevo.");
                }
            }
        }

        internal static void Exportar(string archivo, List<clsLiquidacion> liquidaciones)
        {
            string[] titulos = { "Legajo", "Apellido", "Nombre", "Puesto", "Período", "Estado", "Días", "Horas extra", "Jornadas",
                "Importe horas extra", "Presentismo", "Extras", "Descuentos", "Saldo anterior", "Total a cobrar", "Pasa al siguiente" };
            List<object[]> filas = new List<object[]>();
            foreach (clsLiquidacion liq in liquidaciones)
            {
                clsCalculo c = liq.Cuenta;
                filas.Add(new object[] { liq.Empleado.LEGAJO, liq.Empleado.APELLIDO, liq.Empleado.NOMBRE, liq.Puesto, liq.Periodo.ToString(), liq.EstadoTexto,
                    c.Dias, c.HorasExtras, c.ImporteJornadas, c.ImporteHorasExtras, c.Presentismo, c.TotalExtras, c.TotalDescuentos, c.SaldoAnterior, c.Total, c.SaldoSiguiente });
            }
            clsExcel.Guardar(archivo, "Liquidación", titulos, filas);
        }

        private void VistaPrevia(List<clsLiquidacion> liquidaciones)
        {
            using (clsImpresion doc = clsImpresion.Recibos(liquidaciones))
            {
                doc.VistaPrevia(this);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}