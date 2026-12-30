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
    public partial class frmEmpleados : Form
    {
        public frmEmpleados()
        {
            InitializeComponent();
        }


        #region Variables del formulario
        // Variable que me permite saber en que botón hizo click del usuario
        string myEstado = "";
        // Objeto de la clase Empleado
        clsEmpleado myEmpleado = new clsEmpleado();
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

                    this.btnBuscar.TabStop = false;
                    this.btnBuscar.Visible = false;
                    this.btnAceptar.TabStop = true;
                    this.btnAceptar.Visible = true;
                    this.btnCancelar.TabStop = true;
                    this.btnCancelar.Visible = true;
                    this.btnSalir.TabStop = false;
                    this.btnSalir.Visible = false;
                    this.btnBorrar.TabStop = false;
                    this.btnBorrar.Visible = false;
                    this.btnRegistrar.TabStop = false;
                    this.btnRegistrar.Visible = false;
                    this.btnAdelantos.TabStop = false;
                    this.btnAdelantos.Visible = false;
                    this.btnAusencias.TabStop = false;
                    this.btnAusencias.Visible = false;
                    this.btnExtras.TabStop = false;
                    this.btnExtras.Visible = false;
                    return;
                // Si estoy buscando
                case "B":
                    this.btnNuevo.TabStop = false;
                    this.btnNuevo.Visible = false;
                    this.btnModificar.TabStop = false;
                    this.btnModificar.Visible = false;
                    this.btnBuscar.TabStop = false;
                    this.btnBuscar.Visible = false;
                    this.btnAceptar.TabStop = true;
                    this.btnAceptar.Visible = true;
                    this.btnCancelar.TabStop = true;
                    this.btnCancelar.Visible = true;
                    this.btnSalir.TabStop = false;
                    this.btnSalir.Visible = false;
                    this.btnRegistrar.TabStop = false;
                    this.btnRegistrar.Visible = false;
                    this.btnBorrar.TabStop = false;
                    this.btnBorrar.Visible = false;
                    this.btnAdelantos.TabStop = false;
                    this.btnAdelantos.Visible = false;
                    this.btnAusencias.TabStop = false;
                    this.btnAusencias.Visible = false;
                    this.btnExtras.TabStop = false;
                    this.btnExtras.Visible = false;
                    break;
                // Si el usuario no hace nada
                case "C":
                    this.btnNuevo.TabStop = true;
                    this.btnNuevo.Visible = true;
                    this.btnModificar.TabStop = true && (dgvEmpleados.RowCount != 0);
                    this.btnModificar.Visible = true && (dgvEmpleados.RowCount != 0);
                    this.btnBuscar.TabStop = true && (dgvEmpleados.RowCount != 0);
                    this.btnBuscar.Visible = true && (dgvEmpleados.RowCount != 0);
                    this.btnAceptar.TabStop = false;
                    this.btnAceptar.Visible = false;
                    this.btnCancelar.TabStop = false;
                    this.btnCancelar.Visible = false;
                    this.btnSalir.TabStop = true;
                    this.btnSalir.Visible = true;

                    this.btnBorrar.TabStop = true && (dgvEmpleados.RowCount != 0);
                    this.btnBorrar.Visible = true && (dgvEmpleados.RowCount != 0);

                    this.btnRegistrar.TabStop = true;
                    this.btnRegistrar.Visible = true;
                    this.btnAdelantos.TabStop = true;
                    this.btnAdelantos.Visible = true;
                    this.btnAusencias.TabStop = true;
                    this.btnAusencias.Visible = true;
                    this.btnExtras.TabStop = true;
                    this.btnExtras.Visible = true;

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
                    dgvEmpleados.Enabled = false;
                    dgvEmpleados.Height = 269;
                    gpbBusqueda.Visible = false;
                    txtNombre.Enabled = true;
                    txtApellido.Enabled = true;
                    txtTelefono.Enabled = true;
                    txtDni.Enabled = true;
                    txtLegajo.Enabled = true;
                    txtDireccion.Enabled = true;
                    cboPuesto.Enabled = true;
                    cboCampo.Enabled = true;
                    cboFormaCobro.Enabled = true;
                    break;
                // Si el usuario está buscando
                case "B":
                    // Habilito la grilla, muestro la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvEmpleados.Enabled = true;
                    dgvEmpleados.Height = 178;
                    gpbBusqueda.Visible = true;
                    txtNombre.Enabled = false;
                    txtApellido.Enabled = false;
                    txtTelefono.Enabled = false;
                    txtDni.Enabled = false;
                    txtLegajo.Enabled = false;
                    txtDireccion.Enabled = false;
                    cboPuesto.Enabled = false;
                    cboCampo.Enabled = false;
                    cboFormaCobro.Enabled = false;
                    break;
                // Si el usuario no hace nada
                case "C":
                    // Habilito la grilla, oculto la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvEmpleados.Enabled = true;
                    dgvEmpleados.Height = 269;
                    gpbBusqueda.Visible = false;
                    txtNombre.Enabled = false;
                    txtApellido.Enabled = false;
                    txtTelefono.Enabled = false;
                    txtDni.Enabled = false;
                    txtLegajo.Enabled = false;
                    txtDireccion.Enabled = false;
                    cboPuesto.Enabled = false;
                    cboCampo.Enabled = false;
                    cboFormaCobro.Enabled = false;
                    break;
            }
        }
        #endregion

        #region Método que carga la grilla
        private void CargarGrilla()
        {
            // Armo la consulta
            string sMyCad = "select * from Vista_Empleados order by APELLIDO";
            // Ejecuto la consulta y almaceno la respuesta en un datatable
            DataTable myDt = clsMetodos.GetSql(sMyCad);
            // Evito que se generen columnas en la grilla que no necesito ver
            dgvEmpleados.AutoGenerateColumns = false;
            // Asigno el datatable con los datos a la grilla
            dgvEmpleados.DataSource = myDt;
        }
        #endregion

        #region Método que pasa los datos de la grilla al objeto
        private void GrillaObjeto()
        {
            // Tomo los datos de la fila seleccionada. Si la grilla está vacía, no hay nada que pasar.
            myEmpleado = clsEmpleado.DesdeGrilla(dgvEmpleados) ?? new clsEmpleado();
        }
        #endregion

        #region Método que pasa los datos del objeto a los controles
        private void ObjetoControles()
        {
            // Paso los datos de las propiedades del objeto a sus correspondientes controles
            txtNombre.Text = myEmpleado.NOMBRE;
            txtApellido.Text = myEmpleado.APELLIDO;
            txtTelefono.Text = myEmpleado.TELEFONO;
            txtDni.Text = myEmpleado.DNI;
            txtLegajo.Text = myEmpleado.LEGAJO.ToString();
            txtDireccion.Text = myEmpleado.DIRECCION;
            cboPuesto.SelectedValue = myEmpleado.COD_PUESTO;
            cboCampo.SelectedValue = myEmpleado.COD_CAMPO;
            cboFormaCobro.SelectedValue = myEmpleado.FORMA_COBRO ?? "Q";
            
        }
        #endregion

        #region Método que limpia los controles
        private void LimpiarControles()
        {
            // Dejo vacíos todos los controles
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtTelefono.Text = "";
            txtDni.Text = "";
            txtLegajo.Text = "";
            txtDireccion.Text = "";
            cboPuesto.SelectedIndex = -1;
            cboCampo.SelectedIndex = -1;
            cboFormaCobro.SelectedValue = "Q";
            
        }
        #endregion

        #region Método que pasa los datos de los controles al objeto
        // Devuelve false si falta algún dato o no es válido
        private bool ControlesObjeto()
        {
            int legajo;
            if (!int.TryParse(txtLegajo.Text.Trim(), out legajo) || legajo <= 0)
            {
                clsMetodos.Avisar("El legajo debe ser un número.");
                txtLegajo.Focus();
                return false;
            }
            if (txtNombre.Text.Trim() == "" || txtApellido.Text.Trim() == "" || txtDni.Text.Trim() == "" || cboPuesto.SelectedValue == null)
            {
                clsMetodos.Avisar("Complete nombre, apellido, DNI y puesto.");
                return false;
            }

            myEmpleado.NOMBRE = txtNombre.Text.Trim();
            myEmpleado.APELLIDO = txtApellido.Text.Trim();
            myEmpleado.TELEFONO = txtTelefono.Text.Trim();
            myEmpleado.DNI = txtDni.Text.Trim();
            myEmpleado.LEGAJO = legajo;
            myEmpleado.DIRECCION = txtDireccion.Text.Trim();
            myEmpleado.COD_PUESTO = clsMetodos.Entero(cboPuesto.SelectedValue);
            myEmpleado.COD_CAMPO = clsMetodos.Entero(cboCampo.SelectedValue);
            myEmpleado.FORMA_COBRO = Convert.ToString(cboFormaCobro.SelectedValue);
            return true;
        }

        #endregion

        #region Método que selecciona una fila en la grilla dependiendo del 
        private void ReposicionarById(int myId)
        {
            //recorro la grilla para encontrar el Id o Cod buscado
            foreach (DataGridViewRow myRow in this.dgvEmpleados.Rows)
            {
                // Cuando lo encuentro, selecciono la fila (eso actualiza los controles)
                if (Convert.ToInt32(myRow.Cells["COD_EMPLEADOS"].Value) == myId)
                {
                    this.dgvEmpleados.CurrentCell = myRow.Cells["APELLIDO"];
                    GrillaObjeto();
                    ObjetoControles();
                    return;
                }
            }
        }
        #endregion
        #endregion

        #region Eventos del formulario

        #region Evento Load del formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargo el combobok del tipo de plantas
            clsMetodos.CargarCombo(cboPuesto, "PUESTO_TRABAJO", "NOMBRE_PUESTO", "COD_PUESTO");
            clsMetodos.CargarCombo(cboCampo, "CAMPO", "NOMBRE", "COD_CAMPO");
            clsPeriodo.CargarFormasCobro(cboFormaCobro);
            // Cargo los datos en la grilla
            CargarGrilla();
            // Establezco mi estado en espera
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();

        }
        #endregion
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
            txtNombre.Focus();
        }
        #endregion

        #region Evento Click del botón Buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Establezco mi estado en espera
            myEstado = "B";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
            // Limpio el control de la búsqueda
            txtApellido_Busqueda.Text = "";
            // Pongo el foco en el campo de búsqueda
            txtApellido_Busqueda.Focus();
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
            if (dgvEmpleados.CurrentRow == null) return;
            GrillaObjeto();
            // Almaceno la respuesta del usuario a la pregunta si confirma la eliminación del registro
            DialogResult myRespuesta = MessageBox.Show("Confirma eliminar el registro seleccionado ? ", "ADVERTENCIA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (myRespuesta == DialogResult.Yes)
            {
                clsMetodos.Intentar(() => clsEmpleado.Borrar(myEmpleado.COD_EMPLEADOS));
                // Recargo la grilla para que se reflejen los cambios.
                CargarGrilla();
                ActivarBotones();
            }
        }
        #endregion

        #region Evento TextChanged del campo de búsqueda
        private void txtApellido_busqueda_TextChanged(object sender, EventArgs e)
        {
            // A medida que el usuario va escribiendo lo que busca, actualizo la grilla
            dgvEmpleados.AutoGenerateColumns = false;
            dgvEmpleados.DataSource = clsMetodos.GetSql(
                "select * from Vista_Empleados where APELLIDO like @apellido order by APELLIDO",
                clsMetodos.Par("@apellido", clsMetodos.EmpiezaCon(txtApellido_Busqueda.Text)));
        }
        #endregion

        #region Evento Click del botón Aceptar
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Según lo que está haciendo el usuario en la ventana (en que botón hizo click)
            switch (myEstado)
            {
                // Haciendo un alta
                case "A":
                    myEmpleado = new clsEmpleado();
                    if (!ControlesObjeto() || !clsMetodos.Intentar(() => myEmpleado.Alta())) return;
                    break;
                // Está modificando
                case "M":
                    if (!ControlesObjeto() || !clsMetodos.Intentar(() => myEmpleado.Modificar())) return;
                    break;
            }
            int codigo = myEmpleado.COD_EMPLEADOS;
            // Recargo los datos a la grilla para que se vean los cambios y me posiciono en el empleado
            CargarGrilla();
            ReposicionarById(codigo);
            // Cambio el estado de la variable de control
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
        }
        #endregion

        #endregion


        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            // Paso los datos de la grilla al objeto y del objeto a los controles
            GrillaObjeto();
            ObjetoControles();
        }

        private void lblTelefono_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null) return;
            GrillaObjeto();
            clsGlobales.EmpleadoPublico = myEmpleado;

            frmRegistroHoras myForm = new frmRegistroHoras();
            myForm.ShowDialog();
        }

        private void btnExtras_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null) return;
            GrillaObjeto();
            clsGlobales.EmpleadoPublico = myEmpleado;

            frmExtras myForm = new frmExtras();
            myForm.ShowDialog();
        }

        private void btnAdelantos_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null) return;
            GrillaObjeto();
            clsGlobales.EmpleadoPublico = myEmpleado;

            frmAdelantos myForm = new frmAdelantos();
            myForm.ShowDialog();
        }

        private void btnAusencias_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null) return;
            GrillaObjeto();
            clsGlobales.EmpleadoPublico = myEmpleado;

            frmAusencias myForm = new frmAusencias();
            myForm.ShowDialog();
        }
    }
   }

