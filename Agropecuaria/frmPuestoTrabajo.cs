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
    public partial class frmPuestoTrabajo : Form
    {
        public frmPuestoTrabajo()
        {
            InitializeComponent();
            titulo = this.Text;
        }

        #region Variables del formulario
        readonly string titulo;
        // Variable que me permite saber en que botón hizo click del usuario
        string myEstado = "";
        // Objeto de la clase Empleado
        clsPuesto myPuesto = new clsPuesto();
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
                    return;
                // Si estoy buscando
                case "B":
                    this.btnNuevo.TabStop = false;
                    this.btnNuevo.Visible = false;
                    this.btnModificar.TabStop = false;
                    this.btnModificar.Visible = false;
                    this.btnAceptar.TabStop = true;
                    this.btnBuscar.TabStop = false;
                    this.btnBuscar.Visible = false;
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
                    this.btnModificar.TabStop = true && (dgvPuesto.RowCount != 0);
                    this.btnModificar.Visible = true && (dgvPuesto.RowCount != 0);
                    this.btnBuscar.TabStop = true;
                    this.btnBuscar.Visible = true;
                    this.btnAceptar.TabStop = false;
                    this.btnAceptar.Visible = false;
                    this.btnCancelar.TabStop = false;
                    this.btnCancelar.Visible = false;
                    this.btnSalir.TabStop = true;
                    this.btnSalir.Visible = true;

                    this.btnBorrar.TabStop = true && (dgvPuesto.RowCount != 0);
                    this.btnBorrar.Visible = true && (dgvPuesto.RowCount != 0);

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
                    dgvPuesto.Enabled = false;
                    dgvPuesto.Height = pan.Top - dgvPuesto.Top - 7;
                    gpbBusquedad_Nombre.Visible = false;
                    txtNombre.Enabled = true;
                    txtJornal.Enabled = true;
                    dtpDesde.Enabled = true;
                    btnQuitar.Enabled = false;
                    break;
                // Si el usuario está buscando
                case "B":
                    // Habilito la grilla, muestro la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvPuesto.Enabled = true;
                    dgvPuesto.Height = pan.Top - dgvPuesto.Top - 7;
                    gpbBusquedad_Nombre.Visible = true;
                    txtNombre.Enabled = false;
                    txtJornal.Enabled = false;
                    dtpDesde.Enabled = false;
                    btnQuitar.Enabled = true;
                    break;
                // Si el usuario no hace nada
                case "C":
                    // Habilito la grilla, oculto la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvPuesto.Enabled = true;
                    dgvPuesto.Height = pan.Top - dgvPuesto.Top - 7;
                    gpbBusquedad_Nombre.Visible = false;
                    txtNombre.Enabled = false;
                    txtJornal.Enabled = false;
                    dtpDesde.Enabled = false;
                    btnQuitar.Enabled = true;
                    break;

            }
        }

               #endregion

            #region Método que carga la grilla
        private void CargarGrilla()
        {
            this.Text = titulo;
            // Armo la consulta
            string sMyCad = "select * from Vista_Puestos order by NOMBRE_PUESTO";
            // Ejecuto la consulta y almaceno la respuesta en un datatable
            DataTable myDt = clsMetodos.GetSql(sMyCad);
            // Evito que se generen columnas en la grilla que no necesito ver
            dgvPuesto.AutoGenerateColumns = false;
            // Asigno el datatable con los datos a la grilla
            dgvPuesto.DataSource = myDt;
        }
        #endregion

        #region Método que pasa los datos de la grilla al objeto
        private void GrillaObjeto()
        {
            if (dgvPuesto.CurrentRow == null) return;
            myPuesto.NOMBRE_PUESTO = Convert.ToString(dgvPuesto.CurrentRow.Cells["NOMBRE_PUESTO"].Value);
            myPuesto.JORNAL = Convert.ToDecimal(dgvPuesto.CurrentRow.Cells["JORNAL"].Value);
            myPuesto.COD_PUESTO = Convert.ToInt32(dgvPuesto.CurrentRow.Cells["COD_PUESTO"].Value);
        }
        #endregion

        #region Método que pasa los datos del objeto a los controles
        private void ObjetoControles()
        {
            // Paso los datos de las propiedades del objeto a sus correspondientes controles
            txtNombre.Text = myPuesto.NOMBRE_PUESTO;
            txtJornal.Text = clsMetodos.Mostrar(myPuesto.JORNAL);
            CargarHistorial();

        }
        #endregion
        #region

 
        #endregion

        // Devuelve false si falta algún dato o no es válido
        private bool ControlesObjeto()
        {
            decimal jornal;
            if (!clsMetodos.LeerDecimal(txtJornal.Text, "jornal", out jornal)) return false;
            if (txtNombre.Text.Trim() == "" || jornal <= 0)
            {
                clsMetodos.Avisar("Complete el nombre del puesto y un jornal mayor que cero.");
                return false;
            }
            if (myEstado == "M" && clsCalculo.CambioGrande(myPuesto.JORNAL, jornal)
                && !clsMetodos.Confirmar("El jornal pasa de " + clsMetodos.Mostrar(myPuesto.JORNAL) + " a " + clsMetodos.Mostrar(jornal) + ". ¿Es correcto?"))
            {
                txtJornal.Focus();
                return false;
            }
            myPuesto.NOMBRE_PUESTO = txtNombre.Text.Trim();
            myPuesto.JORNAL = jornal;
            return true;
        }

        #region Método que limpia los controles
        private void LimpiarControles()
        {
            // Dejo vacíos todos los controles
            txtNombre.Text = "";
            txtJornal.Text = "";
            dtpDesde.Value = DateTime.Today;
            dgvHistorial.DataSource = null;

        }
        #endregion

        private void frmPuestoTrabajo_Load(object sender, EventArgs e)
        {
            clsMetodos.FormatoImportes(dgvPuesto, "JORNAL");
            dgvHistorial.AutoGenerateColumns = false;
            clsMetodos.AgregarColumna(dgvHistorial, "DESDE", "RIGE DESDE", 110);
            clsMetodos.AgregarColumna(dgvHistorial, "JORNAL", "JORNAL", 120);
            clsMetodos.FormatoImportes(dgvHistorial, "JORNAL");
            CargarGrilla();
            myEstado = "C";
            ActivarBotones();
            HabilitarControles();

        }

        #region Método que selecciona una fila en la grilla dependiendo del 
        private void ReposicionarById(int myId)
        {
            //recorro la grilla para encontrar el Id o Cod buscado
            foreach (DataGridViewRow myRow in this.dgvPuesto.Rows)
            {
                // Cuando lo encuentro
                if (Convert.ToInt32(myRow.Cells["COD_PUESTO"].Value) == myId)
                {
                    // Devuelvo el foco a la fila de la grilla desde donde se llamó
                    this.dgvPuesto.CurrentCell = dgvPuesto[1, myRow.Index];
                    // Ejecuto el evento Selection Changed de la grilla para que me pase el detalle del comprobante a la grilla de abajo
                    EventArgs ea = new EventArgs();
                    this.dgvPuesto_SelectionChanged(this.dgvPuesto, ea);
                }
            }
        }
        #endregion


        #region Eventos del formulario

        //#region Evento Load del formulario
      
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
            dtpDesde.Value = DateTime.Today;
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
            txtNombre_Busquedad.Text = "";
            // Pongo el foco en el campo de búsqueda
            txtNombre_Busquedad.Focus();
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
            if (dgvPuesto.CurrentRow == null) return;
            GrillaObjeto();
            // Almaceno la respuesta del usuario a la pregunta si confirma la eliminación del registro
            DialogResult myRespuesta = MessageBox.Show("Confirma eliminar el registro seleccionado ? ", "ADVERTENCIA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (myRespuesta == DialogResult.Yes)
            {
                clsMetodos.Intentar(() => clsMetodos.EnTransaccion(() =>
                {
                    clsMetodos.Ejecutar("delete from JORNAL_PUESTO where COD_PUESTO = @cod", clsMetodos.Par("@cod", myPuesto.COD_PUESTO));
                    clsMetodos.Ejecutar("delete from PUESTO_TRABAJO where COD_PUESTO = @cod", clsMetodos.Par("@cod", myPuesto.COD_PUESTO));
                }));
                // Recargo la grilla para que se reflejen los cambios.
                CargarGrilla();
                ActivarBotones();
            }
        }
        #endregion

        #region Evento TextChanged del campo de búsqueda
        private void txtNombre_busqueda_TextChanged(object sender, EventArgs e)
        {
            // A medida que el usuario va escribiendo lo que busca, actualizo la grilla
            dgvPuesto.AutoGenerateColumns = false;
            dgvPuesto.DataSource = clsMetodos.GetSql("select * from Vista_Puestos where NOMBRE_PUESTO like @nombre order by NOMBRE_PUESTO",
                clsMetodos.Par("@nombre", clsMetodos.EmpiezaCon(txtNombre_Busquedad.Text)));
        }
        #endregion

        #region Evento Click del botón Aceptar
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // En una búsqueda, Aceptar deja la lista filtrada. Para volver a verla completa, se pulsa Buscar otra vez.
            if (myEstado == "B")
            {
                myEstado = "C";
                if (txtNombre_Busquedad.Text != "") this.Text = titulo + " - filtro: " + txtNombre_Busquedad.Text;
                ActivarBotones();
                HabilitarControles();
                return;
            }
            if (!ControlesObjeto() || !clsMetodos.Intentar(() => clsMetodos.EnTransaccion(Guardar))) return;
            int codigo = myPuesto.COD_PUESTO;
            // Recargo los datos a la grilla para que se vean los cambios
            CargarGrilla();
            ReposicionarById(codigo);
            // Cambio el estado de la variable de control
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
        }
        #endregion


        // El jornal se guarda con la fecha desde la que rige. Los días anteriores conservan el suyo.
        private void Guardar()
        {
            if (myEstado == "A")
            {
                myPuesto.COD_PUESTO = clsMetodos.Insertar("insert into PUESTO_TRABAJO (NOMBRE_PUESTO) values (@nombre)",
                    clsMetodos.Par("@nombre", myPuesto.NOMBRE_PUESTO));
            }
            else
            {
                clsMetodos.Ejecutar("update PUESTO_TRABAJO set NOMBRE_PUESTO = @nombre where COD_PUESTO = @cod",
                    clsMetodos.Par("@nombre", myPuesto.NOMBRE_PUESTO), clsMetodos.Par("@cod", myPuesto.COD_PUESTO));
            }
            // Si solo cambió el nombre, no hace falta una vigencia nueva
            clsMetodos.Ejecutar("if isnull(dbo.fn_Jornal(@cod, @desde), 0) <> @jornal exec dbo.usp_CambiarJornal @cod, @desde, @jornal",
                clsMetodos.Par("@cod", myPuesto.COD_PUESTO), clsMetodos.Par("@desde", dtpDesde.Value), clsMetodos.Par("@jornal", myPuesto.JORNAL));
        }

        private void CargarHistorial()
        {
            dgvHistorial.DataSource = clsMetodos.GetSql("select DESDE, JORNAL from JORNAL_PUESTO where COD_PUESTO = @cod order by DESDE desc",
                clsMetodos.Par("@cod", myPuesto.COD_PUESTO));
        }

        // Quita un jornal cargado por error. Siempre tiene que quedar uno.
        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvHistorial.CurrentRow == null) return;
            if (dgvHistorial.RowCount == 1)
            {
                clsMetodos.Avisar("El puesto necesita al menos un jornal. Modifíquelo en lugar de quitarlo.");
                return;
            }
            DateTime desde = Convert.ToDateTime(dgvHistorial.CurrentRow.Cells["DESDE"].Value);
            if (!clsMetodos.Confirmar("¿Quitar el jornal que rige desde el " + desde.ToString("dd/MM/yyyy") + "? Los períodos cerrados no cambian.")) return;
            int codigo = myPuesto.COD_PUESTO;
            clsMetodos.Intentar(() => clsMetodos.Ejecutar("delete from JORNAL_PUESTO where COD_PUESTO = @cod and DESDE = @desde",
                clsMetodos.Par("@cod", codigo), clsMetodos.Par("@desde", desde)));
            CargarGrilla();
            ReposicionarById(codigo);
        }

        private void dgvPuesto_SelectionChanged(object sender, EventArgs e)
        {
            // Paso los datos de la grilla al objeto y del objeto a los controles
            GrillaObjeto();
            ObjetoControles();
        }

        
    }
}

