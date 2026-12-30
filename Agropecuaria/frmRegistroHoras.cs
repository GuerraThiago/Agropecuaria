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
    public partial class frmRegistroHoras : Form
    {
        public frmRegistroHoras()
        {
            InitializeComponent();
            titulo = this.Text;
        }

        #region Variables del formulario
        readonly string titulo;
        // Variable que me permite saber en que botón hizo click del usuario
        string myEstado = "";
        // Objeto de la clase Empleado
        clsRegistroHoras myRegistro = new clsRegistroHoras();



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
                    this.btnAgregar.TabStop = false;
                    this.btnAgregar.Visible = false;
                    this.btnModificar.TabStop = false;
                    this.btnModificar.Visible = false;
                    this.btnAceptar.TabStop = true;
                    this.btnAceptar.Visible = true;
                    this.btnCancelar.TabStop = true;
                    this.btnCancelar.Visible = true;
                    this.btnBuscar.TabStop = false;
                    this.btnBuscar.Visible = false;
                    this.btnSalir.TabStop = false;
                    this.btnSalir.Visible = false;
                    this.btnBorrar.TabStop = false;
                    this.btnBorrar.Visible = false;
                    this.btnImprimir.TabStop = false;
                    this.btnImprimir.Visible = false;
                    return;
                // Si estoy buscando
                case "B":
                    this.btnNuevo.TabStop = false;
                    this.btnNuevo.Visible = false;
                    this.btnAgregar.TabStop = false;
                    this.btnAgregar.Visible = false;
                    this.btnModificar.TabStop = false;
                    this.btnModificar.Visible = false;
                    this.btnAceptar.TabStop = true;
                    this.btnAceptar.Visible = true;
                    this.btnCancelar.TabStop = true;
                    this.btnCancelar.Visible = true;
                    this.btnBuscar.TabStop = false;
                    this.btnBuscar.Visible = false;
                    this.btnSalir.TabStop = false;
                    this.btnSalir.Visible = false;
                    this.btnImprimir.TabStop = false;
                    this.btnImprimir.Visible = false;
                    this.btnBorrar.TabStop = false;
                    this.btnBorrar.Visible = false;
                    break;
                // Si el usuario no hace nada
                case "C":
                    this.btnNuevo.TabStop = true;
                    this.btnNuevo.Visible = true;
                    this.btnAgregar.TabStop = true;
                    this.btnAgregar.Visible = true;
                    this.btnModificar.TabStop = true && (dgvRegistroHoras.RowCount != 0);
                    this.btnModificar.Visible = true && (dgvRegistroHoras.RowCount != 0);
                    this.btnAceptar.TabStop = false;
                    this.btnAceptar.Visible = false;
                    this.btnCancelar.TabStop = false;
                    this.btnCancelar.Visible = false;
                    this.btnBuscar.TabStop = true;
                    this.btnBuscar.Visible = true;
                    this.btnSalir.TabStop = true;
                    this.btnSalir.Visible = true;

                    this.btnBorrar.TabStop = true && (dgvRegistroHoras.RowCount != 0);
                    this.btnBorrar.Visible = true && (dgvRegistroHoras.RowCount != 0);

                    this.btnImprimir.TabStop = true && (dgvRegistroHoras.RowCount != 0);
                    this.btnImprimir.Visible = true && (dgvRegistroHoras.RowCount != 0);
                    return;
            }
        }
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
                    dgvRegistroHoras.Enabled = false;
                    dgvRegistroHoras.Height = 269;
                    gpbBusqueda.Visible = false;
                    txtEmpleado.Enabled = true;
                    dtpFecha.Enabled = true;
                    cboCampo.Enabled = true;
                    cboMes.Enabled = false;
                    cboAños.Enabled = false;
                    gpbJornada.Enabled = true;
                    gpbQuincena.Enabled = false;
                    txtHorasExtra.Enabled = true;
                    break;
                // Si el usuario está buscando
                case "B":
                    // Habilito la grilla, muestro la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvRegistroHoras.Enabled = true;
                    dgvRegistroHoras.Height = 178;
                    gpbBusqueda.Visible = true;
                    txtEmpleado.Enabled = false;
                    dtpFecha.Enabled = false;
                    cboCampo.Enabled = false;
                    cboMes.Enabled = false;
                    cboAños.Enabled = false;
                    gpbJornada.Enabled = false;
                    gpbQuincena.Enabled = false;
                    txtHorasExtra.Enabled = false;
                    break;
                // Si el usuario no hace nada
                case "C":
                    // Habilito la grilla, oculto la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvRegistroHoras.Enabled = true;
                    dgvRegistroHoras.Height = 269;
                    gpbBusqueda.Visible = false;
                    txtEmpleado.Enabled = false;
                    dtpFecha.Enabled = false;
                    cboCampo.Enabled = false;
                    cboMes.Enabled = false;
                    cboAños.Enabled = false;
                    gpbJornada.Enabled = false;
                    gpbQuincena.Enabled = false;
                    txtHorasExtra.Enabled = false;
                    break;
            }
        }
        #endregion
        #endregion

        private void CargarGrilla()
        {
            this.Text = titulo;
            // Evito que se generen columnas en la grilla que no necesito ver
            dgvRegistroHoras.AutoGenerateColumns = false;
            dgvRegistroHoras.DataSource = clsMetodos.GetSql("select * from Vista_Registro where COD_EMPLEADOS = @emp order by FECHA desc",
                clsMetodos.Par("@emp", clsGlobales.EmpleadoPublico.COD_EMPLEADOS));
        }

        // El mes, el año y la quincena se muestran a partir de la fecha
        private void MostrarPeriodo()
        {
            cboMes.SelectedValue = dtpFecha.Value.Month;
            cboAños.SelectedIndex = cboAños.FindStringExact(dtpFecha.Value.Year.ToString());
            rdbPrimera.Checked = dtpFecha.Value.Day <= 15;
            rdbSegunda.Checked = !rdbPrimera.Checked;
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            MostrarPeriodo();
        }

        #region Método que pasa los datos de la grilla al objeto
        private void GrillaObjeto()
        {
            if (dgvRegistroHoras.CurrentRow == null) return;
            // Tomo los datos de cada una de las columnas de la grilla y seteo las propiedades correspondientes del objeto.
            DataGridViewCellCollection celdas = dgvRegistroHoras.CurrentRow.Cells;
            myRegistro.COD_REGISTRO = Convert.ToInt32(celdas["COD_REGISTRO"].Value);
            myRegistro.COD_EMPLEADOS = Convert.ToInt32(celdas["COD_EMPLEADOS"].Value);
            myRegistro.COD_CAMPO = Convert.ToInt32(celdas["COD_CAMPO"].Value);
            myRegistro.FECHA = Convert.ToDateTime(celdas["FECHA"].Value);
            myRegistro.JORNADA_COMPLETA = Convert.ToBoolean(celdas["JORNADA_COMPLETA"].Value);
            myRegistro.HORAS_EXTRAS = Convert.ToDecimal(celdas["HORAS_EXTRAS"].Value);
        }
        #endregion

        #region Método que pasa los datos del objeto a los controles
        private void ObjetoControles()
        {
            if (dgvRegistroHoras.CurrentRow == null) return;
            // Paso los datos de las propiedades del objeto a sus correspondientes controles
            cboCampo.SelectedValue = myRegistro.COD_CAMPO;
            dtpFecha.Value = myRegistro.FECHA;
            MostrarPeriodo();
            txtHorasExtra.Text = clsMetodos.Mostrar(myRegistro.HORAS_EXTRAS);
            rdbCompleta.Checked = myRegistro.JORNADA_COMPLETA;
            rdbMedia.Checked = !myRegistro.JORNADA_COMPLETA;
        }
        #endregion
        
              
        #region Método que pasa los datos de los controles al objeto
        // Devuelve false si falta algún dato o no es válido
        private bool ControlesObjeto()
        {
            decimal horas;
            if (!clsMetodos.LeerDecimal(txtHorasExtra.Text, "horas extra", out horas)) return false;
            if (cboCampo.SelectedValue == null || (!rdbCompleta.Checked && !rdbMedia.Checked))
            {
                clsMetodos.Avisar("Elija el campo y si la jornada fue completa o media.");
                return false;
            }
            if (myEstado == "A")
            {
                myRegistro.COD_EMPLEADOS = clsGlobales.EmpleadoPublico.COD_EMPLEADOS;
            }
            myRegistro.COD_CAMPO = Convert.ToInt32(cboCampo.SelectedValue);
            myRegistro.HORAS_EXTRAS = horas;
            myRegistro.JORNADA_COMPLETA = rdbCompleta.Checked;
            myRegistro.FECHA = dtpFecha.Value.Date;
            return true;
        }

        #endregion


        #region Método que limpia los controles
        private void LimpiarControles()
        {
            // Dejo vacíos todos los controles
            cboCampo.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            MostrarPeriodo();
            rdbCompleta.Checked = false;
            rdbMedia.Checked = false;
            txtHorasExtra.Text = "0,00";
        }
        #endregion


        #region Método que limpia los controles
        private void LimpiarControlesParaAgregar()
        {
            // Copia el campo y la jornada del registro elegido, y propone el día hábil siguiente
            DateTime fecha = dtpFecha.Value.Date.AddDays(1);
            while (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                fecha = fecha.AddDays(1);
            }
            dtpFecha.Value = fecha > DateTime.Today ? DateTime.Today : fecha;
        }
        #endregion


        #region Método que selecciona una fila en la grilla dependiendo del 
        private void ReposicionarById(int myId)
        {
            //recorro la grilla para encontrar el Id o Cod buscado
            foreach (DataGridViewRow myRow in this.dgvRegistroHoras.Rows)
            {
                if (Convert.ToInt32(myRow.Cells["COD_REGISTRO"].Value) == myId)
                {
                    // Selecciono la fila (eso actualiza los controles)
                    this.dgvRegistroHoras.CurrentCell = myRow.Cells["FECHA"];
                    GrillaObjeto();
                    ObjetoControles();
                    return;
                }
            }
        }
        #endregion
        #region Eventos del formulario

        
        #region Evento Click del botón Nuevo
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
        #endregion

        #region Evento Click del botón Editar
        private void btnEditar_Click(object sender, EventArgs e)
        {
            GrillaObjeto();
            ObjetoControles();
            // Establezco mi estado en espera
            myEstado = "M";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
            // Pongo el foco en el primer control
            txtEmpleado.Focus();
        }
        #endregion

        #region Evento Click del botón Cancelar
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
        #endregion
        #endregion

        #region Evento Click del botón Salir
        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Cierro el formulario
            this.Close();
        }
        #endregion



        #region Evento Click del botón Borrar
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgvRegistroHoras.CurrentRow == null) return;
            GrillaObjeto();
            // Almaceno la respuesta del usuario a la pregunta si confirma la eliminación del registro
            DialogResult myRespuesta = MessageBox.Show("Confirma eliminar el registro seleccionado ? ", "ADVERTENCIA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (myRespuesta == DialogResult.Yes)
            {
                clsMetodos.Intentar(() => clsMetodos.Ejecutar("delete from REGISTRO where COD_REGISTRO = @cod", clsMetodos.Par("@cod", myRegistro.COD_REGISTRO)));
                // Recargo la grilla para que se reflejen los cambios.
                CargarGrilla();
                ActivarBotones();
            }
        }
        #endregion


        #region Evento Click del botón Aceptar
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // En una búsqueda, Aceptar deja la lista filtrada. Para volver a verla completa, se pulsa Buscar y Cancelar.
            if (myEstado == "B")
            {
                myEstado = "C";
                if (cboBusquedaMes.SelectedValue != null) this.Text = titulo + " - filtro: " + cboBusquedaMes.Text + " de " + cboBusquedaAño.Text;
                ActivarBotones();
                HabilitarControles();
                return;
            }
            // Paso los datos de los controles al objeto
            if (!ControlesObjeto()) return;
            if (!clsMetodos.Intentar(() =>
            {
                if (myEstado == "A")
                {
                    myRegistro.COD_REGISTRO = clsMetodos.Insertar(
                        "insert into REGISTRO (COD_EMPLEADOS, COD_CAMPO, FECHA, JORNADA_COMPLETA, HORAS_EXTRAS) values (@emp, @campo, @fecha, @completa, @horas)",
                        ParametrosRegistro());
                }
                else
                {
                    clsMetodos.Ejecutar(
                        "update REGISTRO set COD_CAMPO = @campo, FECHA = @fecha, JORNADA_COMPLETA = @completa, HORAS_EXTRAS = @horas where COD_REGISTRO = @cod",
                        ParametrosRegistro());
                }
            })) return;
            if (myRegistro.HORAS_EXTRAS > 0)
            {
                foreach (string aviso in clsLiquidacion.AvisosHorasExtras(myRegistro.COD_EMPLEADOS, myRegistro.FECHA))
                {
                    clsMetodos.Avisar(aviso);
                }
            }
            int codigo = myRegistro.COD_REGISTRO;
            // Recargo los datos a la grilla para que se vean los cambios
            CargarGrilla();
            ReposicionarById(codigo);
            // Cambio el estado de la variable de control
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
        }

        private System.Data.SqlClient.SqlParameter[] ParametrosRegistro()
        {
            return new[]
            {
                clsMetodos.Par("@emp", myRegistro.COD_EMPLEADOS),
                clsMetodos.Par("@campo", myRegistro.COD_CAMPO),
                clsMetodos.Par("@fecha", myRegistro.FECHA),
                clsMetodos.Par("@completa", myRegistro.JORNADA_COMPLETA),
                clsMetodos.Par("@horas", myRegistro.HORAS_EXTRAS),
                clsMetodos.Par("@cod", myRegistro.COD_REGISTRO)
            };
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            using (clsImpresion doc = clsImpresion.Listado("Registro de horas - " + txtEmpleado.Text, dgvRegistroHoras))
            {
                doc.VistaPrevia(this);
            }
        }
        #endregion
        private void  dgvRegistro_SelectionChanged(object sender, EventArgs e)
        {
            // Paso los datos de la grilla al objeto y del objeto a los controles
            GrillaObjeto();
            ObjetoControles();
        }


        private void frmRegistroHoras_Load(object sender, EventArgs e)
        {
            txtEmpleado.Text = clsGlobales.EmpleadoPublico.APELLIDO + ", " + clsGlobales.EmpleadoPublico.NOMBRE;
            
            clsMetodos.CargarCombo(cboMes, "MESES", "MES", "COD_MESES");
            clsMetodos.CargarCombo(cboAños, "AÑOS", "AÑOS", "COD_AÑOS");
            clsMetodos.CargarCombo(cboCampo, "CAMPO", "NOMBRE", "COD_CAMPO");
            clsMetodos.CargarCombo(cboBusquedaMes, "MESES", "MES", "COD_MESES");
            clsMetodos.CargarCombo(cboBusquedaAño, "AÑOS", "AÑOS", "AÑOS");
            // Cargo los datos en la grilla
            CargarGrilla();
            // Establezco mi estado en espera
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();

        }

        private void dgvRegistroHoras_SelectionChanged(object sender, EventArgs e)
        {
            GrillaObjeto();
            ObjetoControles();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Establezco mi estado en espera
            myEstado = "A";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
            // Borro el contenido de los controles
            LimpiarControlesParaAgregar();

            btnAceptar.Focus();
        }
        
        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            // Establezco mi estado en espera
            myEstado = "B";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
            // Limpio el control de la búsqueda
            cboBusquedaMes.SelectedIndex = -1;
            cboBusquedaAño.SelectedValue = DateTime.Today.Year;
            // Pongo el foco en el campo de búsqueda
            cboBusquedaMes.Focus();
        }

        private void cboBusquedaMes_SelectedValueChanged(object sender, EventArgs e)
        {
            if (myEstado == "B" && cboBusquedaMes.SelectedValue != null && cboBusquedaAño.SelectedValue != null)
            {
                dgvRegistroHoras.AutoGenerateColumns = false;
                dgvRegistroHoras.DataSource = clsMetodos.GetSql(
                    "select * from Vista_Registro where COD_EMPLEADOS = @emp and COD_MESES = @mes and AÑOS = @anio order by FECHA desc",
                    clsMetodos.Par("@emp", clsGlobales.EmpleadoPublico.COD_EMPLEADOS),
                    clsMetodos.Par("@mes", clsMetodos.Entero(cboBusquedaMes.SelectedValue)),
                    clsMetodos.Par("@anio", clsMetodos.Entero(cboBusquedaAño.SelectedValue)));
            }
        }
    }
} 