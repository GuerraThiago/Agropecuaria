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
        }

        // Carga los empleados que cumplen la búsqueda (todos, si no se buscó nada)
        private void CargarGrillaEmpleados()
        {
            clsEmpleado anterior = clsEmpleado.DesdeGrilla(dgvEmpleados);

            bCargando = true;
            dgvEmpleados.AutoGenerateColumns = false;
            dgvEmpleados.DataSource = clsMetodos.GetSql(
                "select * from Vista_Empleados where CONVERT(varchar(12), LEGAJO) like @legajo"
                + " and (@puesto = 0 or COD_PUESTO = @puesto) order by APELLIDO, NOMBRE",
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
                + (myLiquidacion.Presentismo > 0 ? " = " + Mostrar(myLiquidacion.Presentismo) : "");
            txtSueldo.Text = Mostrar(myLiquidacion == null ? 0 : myLiquidacion.Sueldo);
            txtExtras.Text = Mostrar(myLiquidacion == null ? 0 : myLiquidacion.TotalExtras);
            txtAdelantos.Text = Mostrar(myLiquidacion == null ? 0 : myLiquidacion.TotalDescuentos);
            txtTotal.Text = Mostrar(myLiquidacion == null ? 0 : myLiquidacion.Total);
            btnImprimir.Enabled = myLiquidacion != null;
        }

        private static string Mostrar(decimal importe)
        {
            return importe.ToString("#0.00");
        }

        // Liquidaciones para "Imprimir todo". Los mensuales se incluyen al cerrar el mes (fecha en la
        // 2.ª quincena), para que no salga un comprobante a mitad de mes y otro al final.
        private static List<clsLiquidacion> LiquidarTodos(DateTime fecha)
        {
            List<clsLiquidacion> lista = new List<clsLiquidacion>();
            foreach (DataRow fila in clsMetodos.GetSql("select * from Vista_Empleados order by APELLIDO, NOMBRE").Rows)
            {
                clsLiquidacion liq = new clsLiquidacion(clsEmpleado.DesdeFila(fila), fecha);
                bool mensualSinCerrar = liq.Periodo.Codigo == clsPeriodo.Mensual && fecha.Day <= 15;
                if (liq.TieneMovimientos && !mensualSinCerrar)
                {
                    lista.Add(liq);
                }
            }
            return lista;
        }
        #endregion

        #region Eventos del formulario
        private void frmLiquidacionSueldo_Load(object sender, EventArgs e)
        {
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
            if (!bCargando) Liquidar();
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

        // Comprobantes de todos los empleados con movimientos en el período
        private void btnImprimirTodo_Click(object sender, EventArgs e)
        {
            List<clsLiquidacion> todos = LiquidarTodos(dtpFecha.Value.Date);
            if (todos.Count == 0)
            {
                clsMetodos.Avisar("Ningún empleado tiene movimientos para liquidar en este período.");
                return;
            }
            VistaPrevia(todos);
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