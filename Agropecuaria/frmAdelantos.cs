using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agropecuaria
{
    public partial class frmAdelantos : Form
    {
        public frmAdelantos()
        {
            InitializeComponent();
        }

        #region Variables del formulario
        // Variable que me permite saber en que botón hizo click del usuario
        string myEstado = "";
        // Objeto de la clase Empleado
        clsAdelantos myDescuento = new clsAdelantos();
        #endregion


        #region Métodos del formulario
        #region Método para activar los botones del formulario
        //--------------------------------------------------------------
        //ACTIVAR BOTONES
        //SEGUN EL ESTADO (A, B, M, C) - MUESTRA U OCULTA BOTONES
        //--------------------------------------------------------------
        private void ActivarBotones()
        {
            switch (myEstado)
            {
                // Si estoy haciendo un alta o midificando
                case "A":
                case "M":
                    this.btnNuevo.TabStop = false;
                    this.btnNuevo.Visible = false;
                    this.btnModificar.TabStop = false;
                    this.btnModificar.Visible = false;
                    this.btnAceptar.TabStop = true;
                    this.btnAceptar.Visible = true;
                    this.btnCancelar.TabStop = true;
                    this.btnCancelar.Visible = true;
                    this.btnSalir.TabStop = false;
                    this.btnSalir.Visible = false;
                    this.btnBorrar.TabStop = false;
                    this.btnBorrar.Visible = false;
                    return;
                // Si estoy buscando
                case "B":
                    this.btnNuevo.TabStop = false;
                    this.btnNuevo.Visible = false;
                    this.btnModificar.TabStop = false;
                    this.btnModificar.Visible = false;
                    this.btnAceptar.TabStop = true;
                    this.btnAceptar.Visible = true;
                    this.btnCancelar.TabStop = true;
                    this.btnCancelar.Visible = true;
                    this.btnSalir.TabStop = false;
                    this.btnSalir.Visible = false;
                    this.btnBorrar.TabStop = false;
                    this.btnBorrar.Visible = false;
                    break;
                // Si el usuario no hace nada

                case "C":
                    this.btnNuevo.TabStop = true;
                    this.btnNuevo.Visible = true;
                    this.btnModificar.TabStop = true && (dgvDescuentos.RowCount != 0);
                    this.btnModificar.Visible = true && (dgvDescuentos.RowCount != 0);
                    this.btnAceptar.TabStop = false;
                    this.btnAceptar.Visible = false;
                    this.btnCancelar.TabStop = false;
                    this.btnCancelar.Visible = false;
                    this.btnSalir.TabStop = true;
                    this.btnSalir.Visible = true;

                    this.btnBorrar.TabStop = true && (dgvDescuentos.RowCount != 0);
                    this.btnBorrar.Visible = true && (dgvDescuentos.RowCount != 0);

                    return;

            }
        }

        #endregion
        #endregion
        #region Método que habilita los controles o no según lo que hace el usuario
        //--------------------------------------------------------------
        //ACTIVAR BOTONES
        //SEGUN EL ESTADO (A, B, M, C) - HABILITA O DESHABILITA LOS CONTROLES
        //--------------------------------------------------------------
        private void HabilitarControles()
        {
            switch (myEstado)
            {
                // Si el usuario está haciendo un alta o modificando
                case "A":
                case "M":
                    // Deshabilito la grilla, oculto la búsqueda y habilito los controles para el ingreso de datos
                    dgvDescuentos.Enabled = false;
                    dgvDescuentos.Height = 192;
                    // Las cuotas se eligen al cargar el préstamo; después, cada una se corrige por separado
                    nudCuotas.Enabled = myEstado == "A";
                    txtPrestamo.Enabled = true;
                    txtAdelantos.Enabled = true;
                    txtTransferencia.Enabled = true;
                    cboMes.Enabled = true;
                    cboAños.Enabled = true;
                    cboPeriodo.Enabled = true;
                    dtpFecha.Enabled = true;
                    txtEmpleado.Enabled = false;
                    break;
                // Si el usuario está buscando
                case "B":
                    // Habilito la grilla, muestro la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvDescuentos.Enabled = true;
                    dgvDescuentos.Height = 192;
                    cboAños.Enabled = false;
                    cboPeriodo.Enabled = false;
                    nudCuotas.Enabled = false;
                    txtPrestamo.Enabled = false;
                    txtAdelantos.Enabled = false;
                    txtTransferencia.Enabled = false;
                    cboMes.Enabled = false;
                    dtpFecha.Enabled = false;
                    txtEmpleado.Enabled = false;
                    break;
                // Si el usuario no hace nada
                case "C":
                    // Habilito la grilla, oculto la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvDescuentos.Enabled = true;
                    dgvDescuentos.Height = 192;
                    nudCuotas.Enabled = false;
                    txtPrestamo.Enabled = false;
                    txtAdelantos.Enabled = false;
                    txtTransferencia.Enabled = false;
                    cboMes.Enabled = false;
                    cboAños.Enabled = false;
                    cboPeriodo.Enabled = false;
                    dtpFecha.Enabled = false;
                    txtEmpleado.Enabled = false;
                    break;

            }
        }

        #endregion

        #region Método que carga la grilla
        private void CargarGrilla()
        {
            // Evito que se generen columnas en la grilla que no necesito ver
            dgvDescuentos.AutoGenerateColumns = false;
            dgvDescuentos.DataSource = clsMetodos.GetSql("select * from Vista_Descuentos where COD_EMPLEADOS = @emp order by FECHA desc",
                clsMetodos.Par("@emp", clsGlobales.EmpleadoPublico.COD_EMPLEADOS));
        }

        #endregion

        #region Método que pasa los datos de la grilla al objeto
        private void GrillaObjeto()
        {
            // Tomo los datos de cada una de las columnas de la grilla y seteo las propiedades correspondientes del objeto.
            DataGridViewCellCollection celdas = dgvDescuentos.CurrentRow.Cells;
            myDescuento.COD_DESCUENTOS = Convert.ToInt32(celdas["COD_DESCUENTOS"].Value);
            myDescuento.PRESTAMOS = clsMetodos.Importe(celdas["PRESTAMOS"].Value);
            myDescuento.ADELANTOS = clsMetodos.Importe(celdas["ADELANTOS"].Value);
            myDescuento.TRANSFERENCIA = clsMetodos.Importe(celdas["TRANSFERENCIA"].Value);
            myDescuento.FECHA = Convert.ToDateTime(celdas["FECHA"].Value);
            myDescuento.COD_AÑOS = Convert.ToInt32(celdas["COD_AÑOS"].Value);
            myDescuento.COD_MESES = Convert.ToInt32(celdas["COD_MESES"].Value);
            myDescuento.COD_EMPLEADOS = Convert.ToInt32(celdas["COD_EMPLEADOS"].Value);
            DataRowView fila = (DataRowView)dgvDescuentos.CurrentRow.DataBoundItem;
            myDescuento.PERIODO = Convert.ToInt32(fila["PERIODO"]);
            myDescuento.COD_PRESTAMO = clsMetodos.Entero(fila["COD_PRESTAMO"]);
        }
        #endregion


        #region Método que pasa los datos del objeto a los controles
        private void ObjetoControles()
        {
            // Paso los datos de las propiedades del objeto a sus correspondientes controles
            txtEmpleado.Text = clsGlobales.EmpleadoPublico.APELLIDO + ", " + clsGlobales.EmpleadoPublico.NOMBRE;
            txtPrestamo.Text = clsMetodos.Mostrar(myDescuento.PRESTAMOS);
            txtAdelantos.Text = clsMetodos.Mostrar(myDescuento.ADELANTOS);
            txtTransferencia.Text = clsMetodos.Mostrar(myDescuento.TRANSFERENCIA);
            nudCuotas.Value = 1;
            cboMes.SelectedValue = myDescuento.COD_MESES;
            cboAños.SelectedValue = myDescuento.COD_AÑOS;
            dtpFecha.Value = myDescuento.FECHA;
            clsPeriodo.CargarCombo(cboPeriodo, "", myDescuento.PERIODO, myDescuento.PERIODO);

            
        }
        #endregion
        // Devuelve false si falta algún dato o no es válido
        private bool ControlesObjeto()
        {
            decimal prestamo, adelanto, transferencia;
            if (!clsMetodos.LeerDecimal(txtPrestamo.Text, "préstamo", out prestamo)
                || !clsMetodos.LeerDecimal(txtAdelantos.Text, "adelantos", out adelanto)
                || !clsMetodos.LeerDecimal(txtTransferencia.Text, "transferencia", out transferencia)) return false;
            if (prestamo + adelanto + transferencia <= 0)
            {
                clsMetodos.Avisar("Escriba al menos un importe.");
                return false;
            }
            if (cboMes.SelectedValue == null || cboAños.SelectedValue == null || cboPeriodo.SelectedValue == null)
            {
                clsMetodos.Avisar("Elija el año, el mes y el período en que se descuenta.");
                return false;
            }
            if (nudCuotas.Value > 1 && prestamo == 0)
            {
                clsMetodos.Avisar("Las cuotas son solo para préstamos. Escriba el importe del préstamo o deje una cuota.");
                return false;
            }
            if (myDescuento.COD_PRESTAMO > 0 && myEstado == "M" && prestamo == 0)
            {
                clsMetodos.Avisar("Es la cuota de un préstamo. Si ya no corresponde, bórrela.");
                return false;
            }
            if (!clsPeriodo.ConfirmarFecha(dtpFecha.Value.Date, int.Parse(cboAños.Text), clsMetodos.Entero(cboMes.SelectedValue), clsMetodos.Entero(cboPeriodo.SelectedValue))) return false;
            if (myEstado == "A")
            {
                myDescuento.COD_DESCUENTOS = 0;
                myDescuento.COD_PRESTAMO = 0;
                myDescuento.COD_EMPLEADOS = clsGlobales.EmpleadoPublico.COD_EMPLEADOS;
            }
            myDescuento.PRESTAMOS = prestamo;
            myDescuento.ADELANTOS = adelanto;
            myDescuento.TRANSFERENCIA = transferencia;
            myDescuento.COD_MESES = Convert.ToInt32(cboMes.SelectedValue);
            myDescuento.COD_AÑOS = Convert.ToInt32(cboAños.SelectedValue);
            myDescuento.PERIODO = Convert.ToInt32(cboPeriodo.SelectedValue);
            myDescuento.FECHA = dtpFecha.Value.Date;
            return true;
        }

        #region Método que limpia los controles
        private void LimpiarControles()
        {
            // Dejo vacíos todos los controles
            txtPrestamo.Text = "";
            txtAdelantos.Text = "";
            txtTransferencia.Text = "";
            nudCuotas.Value = 1;
            dtpFecha.Value = DateTime.Today;
            ProponerPeriodo();
        }
        #endregion


        #region Método que selecciona una fila en la grilla dependiendo del 
        private void ReposicionarById(int myId)
        {
            //recorro la grilla para encontrar el Id o Cod buscado
            foreach (DataGridViewRow myRow in this.dgvDescuentos.Rows)
            {
                if (Convert.ToInt32(myRow.Cells["COD_DESCUENTOS"].Value) == myId)
                {
                    // Selecciono la fila (eso actualiza los controles)
                    this.dgvDescuentos.CurrentCell = myRow.Cells["FECHA"];
                    GrillaObjeto();
                    ObjetoControles();
                    return;
                }
            }
        }



        #endregion

        private void dgvDescuentos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDescuentos.CurrentRow != null)
            {

                // Paso los datos de la grilla al objeto y del objeto a los controles
                GrillaObjeto();
                ObjetoControles();
            }
        }
        #region Período: primera quincena, segunda quincena o mensual
        // Al cargar uno nuevo, propone año, mes y período según la fecha
        private void ProponerPeriodo()
        {
            cboMes.SelectedValue = dtpFecha.Value.Month;
            cboAños.SelectedIndex = cboAños.FindStringExact(dtpFecha.Value.Year.ToString());
            CargarPeriodos(-1);
        }

        // Ofrece solo los períodos que admite el empleado en el mes elegido
        private void CargarPeriodos(int guardado)
        {
            int año;
            if (cboMes.SelectedValue == null || !int.TryParse(cboAños.Text, out año)) return;
            string forma = clsPeriodo.FormaCobro(clsGlobales.EmpleadoPublico.COD_EMPLEADOS, año, clsMetodos.Entero(cboMes.SelectedValue));
            int propuesto = guardado >= 0 ? guardado : clsPeriodo.Proponer(dtpFecha.Value, forma);
            clsPeriodo.CargarCombo(cboPeriodo, forma, propuesto, guardado);
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            if (myEstado == "A") ProponerPeriodo();
        }

        // El usuario eligió otro mes u otro año
        private void cboMesAño_SelectionChangeCommitted(object sender, EventArgs e)
        {
            CargarPeriodos(-1);
        }
        #endregion
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Paso los datos de los controles al objeto
            if (!ControlesObjeto()) return;
            int cuotas = myEstado == "A" ? (int)nudCuotas.Value : 1;
            if (!clsMetodos.Intentar(() =>
            {
                if (cuotas > 1) myDescuento.AltaEnCuotas(cuotas);
                else myDescuento.Guardar();
            })) return;
            AvisarSiSupera();
            int codigo = myDescuento.COD_DESCUENTOS;
            // Recargo los datos a la grilla para que se vean los cambios y me posiciono en el registro
            CargarGrilla();
            ReposicionarById(codigo);
            // Cambio el estado de la variable de control
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
        }



        // Si los descuentos superan lo ganado hasta hoy en ese período, avisa cuánto pasaría al siguiente
        private void AvisarSiSupera()
        {
            DateTime dia = clsPeriodo.PrimerDia(int.Parse(cboAños.Text), myDescuento.COD_MESES, myDescuento.PERIODO);
            if (dia > DateTime.Today) return;
            clsLiquidacion liq = new clsLiquidacion(clsGlobales.EmpleadoPublico, dia);
            if (liq.Cuenta.SaldoSiguiente > 0)
            {
                clsMetodos.Avisar("El descuento quedó guardado, pero supera lo que el empleado ganó hasta ahora en " + liq.Periodo
                    + ".\n\nSi el período se cierra así, " + clsMetodos.Mostrar(liq.Cuenta.SaldoSiguiente) + " pasan al período siguiente.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Recargo la grilla
            CargarGrilla();
            // Establezco mi estado en espera
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
        }

        private void frmAdelantos_Load(object sender, EventArgs e)
        {
            txtEmpleado.Text = clsGlobales.EmpleadoPublico.APELLIDO + ", " + clsGlobales.EmpleadoPublico.NOMBRE;

            clsMetodos.CargarCombo(cboMes, "MESES", "MES", "COD_MESES");
            clsMetodos.CargarCombo(cboAños, "AÑOS", "AÑOS", "COD_AÑOS");

            // La pantalla es de un solo empleado: su nombre ya se ve a la derecha
            dgvDescuentos.Columns["APELLIDO"].Visible = false;
            dgvDescuentos.Columns["NOMBRE"].Visible = false;
            clsMetodos.AgregarColumna(dgvDescuentos, "CUOTA_NOMBRE", "CUOTA", 70);
            clsMetodos.FormatoImportes(dgvDescuentos, "PRESTAMOS", "ADELANTOS", "TRANSFERENCIA");
            // Cargo los datos en la grilla
            CargarGrilla();
            // Establezco mi estado en espera
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            // Establezco mi estado en espera
            myEstado = "A";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
            // Borro el contenido de los controles
            LimpiarControles();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            GrillaObjeto();
            ObjetoControles();

            // Establezco mi estado en espera
            myEstado = "M";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
            CargarPeriodos(myDescuento.PERIODO);
        }



        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgvDescuentos.CurrentRow == null) return;
            GrillaObjeto();
            bool todas = false;
            if (myDescuento.COD_PRESTAMO > 0)
            {
                DialogResult respuesta = MessageBox.Show("Es la cuota de un préstamo.\n\nSí: borra todas las cuotas que no estén en un período cerrado."
                    + "\nNo: borra solo esta cuota.", "ADVERTENCIA", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
                if (respuesta == DialogResult.Cancel) return;
                todas = respuesta == DialogResult.Yes;
            }
            else if (!clsMetodos.Confirmar("¿Eliminar el registro seleccionado?")) return;

            clsMetodos.Intentar(() => myDescuento.Borrar(todas));
            // Recargo la grilla para que se reflejen los cambios.
            CargarGrilla();
            ActivarBotones();
        }

        private void pan_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
