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
    public partial class frmCampo : Form
    {
        public frmCampo()
        {
            InitializeComponent();
            titulo = this.Text;
        }

        #region Variables del formulario
        readonly string titulo;
        // Variable que me permite saber en que botón hizo click del usuario
        string myEstado = "";
        // Objeto de la clase Empleado
        clsCampo myCampo = new clsCampo();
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
                    this.btnImprimir.TabStop = false;
                    this.btnImprimir.Visible = false;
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
                    this.btnImprimir.TabStop = false;
                    this.btnImprimir.Visible = false;
                    this.btnBorrar.TabStop = false;
                    this.btnBorrar.Visible = false;
                    break;
                // Si el usuario no hace nada
                case "C":
                    this.btnNuevo.TabStop = true;
                    this.btnNuevo.Visible = true;
                    this.btnModificar.TabStop = true && (dgvCampo.RowCount != 0);
                    this.btnModificar.Visible = true && (dgvCampo.RowCount != 0);
                    this.btnBuscar.TabStop = true && (dgvCampo.RowCount != 0);
                    this.btnBuscar.Visible = true && (dgvCampo.RowCount != 0);
                    this.btnAceptar.TabStop = false;
                    this.btnAceptar.Visible = false;
                    this.btnCancelar.TabStop = false;
                    this.btnCancelar.Visible = false;
                    this.btnSalir.TabStop = true;
                    this.btnSalir.Visible = true;

                    this.btnBorrar.TabStop = true && (dgvCampo.RowCount != 0);
                    this.btnBorrar.Visible = true && (dgvCampo.RowCount != 0);

                    this.btnImprimir.TabStop = true && (dgvCampo.RowCount != 0);
                    this.btnImprimir.Visible = true && (dgvCampo.RowCount != 0);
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
                    dgvCampo.Enabled = false;
                    dgvCampo.Height = 192;
                    gpbBusqueda.Visible = false; 
                    txtLocalidad.Enabled = true;
                    txtNombre.Enabled = true;
                    break;
                // Si el usuario está buscando
                case "B":
                    // Habilito la grilla, muestro la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvCampo.Enabled = true;
                    dgvCampo.Height = 192;
                    gpbBusqueda.Visible = true;
                    txtLocalidad.Enabled = false;
                    txtNombre.Enabled = false;
                    break;
                // Si el usuario no hace nada
                case "C":
                    // Habilito la grilla, oculto la búsqueda y deshabilito los controles para el ingreso de datos
                    dgvCampo.Enabled = true;
                    dgvCampo.Height = 192;
                    gpbBusqueda.Visible = false;
                    txtLocalidad.Enabled = false;
                    txtNombre.Enabled = false;
                    break;
            }
        }
        #endregion

        #region Método que carga la grilla
        private void CargarGrilla()
        {
            this.Text = titulo;
            // Armo la consulta
            string sMyCad = "select * from Campo order by NOMBRE";
            // Ejecuto la consulta y almaceno la respuesta en un datatable
            DataTable myDt = clsMetodos.GetSql(sMyCad);
            // Evito que se generen columnas en la grilla que no necesito ver
            dgvCampo.AutoGenerateColumns = false;
            // Asigno el datatable con los datos a la grilla
            dgvCampo.DataSource = myDt;
        }
        #endregion

        #region Método que pasa los datos de la grilla al objeto
        private void GrillaObjeto()
        {
            if (dgvCampo.CurrentRow == null) return;
            // Tomo los datos de cada una de las columnas de la grilla y seteo las propiedades correspondientes del objeto.
            myCampo.COD_CAMPO = Convert.ToInt32(dgvCampo.CurrentRow.Cells["COD_CAMPO"].Value);
            myCampo.UBICACION = dgvCampo.CurrentRow.Cells["LOCALIDAD"].Value.ToString();
            myCampo.NOMBRE = dgvCampo.CurrentRow.Cells["NOMBRE"].Value.ToString();
        }
        #endregion

        #region Método que pasa los datos del objeto a los controles
        private void ObjetoControles()
        {
            // Paso los datos de las propiedades del objeto a sus correspondientes controles
            txtNombre.Text = myCampo.NOMBRE;
            txtLocalidad.Text = myCampo.UBICACION;
            


        }
        #endregion

        #region Método que limpia los controles
        private void LimpiarControles()
        {
            // Dejo vacíos todos los controles
            txtNombre.Text = "";
            txtLocalidad.Text = "";
            


        }
        #endregion

        #region Método que pasa los datos de los controles al objeto
        private void ControlesObjeto()
        {
            // Método que pasa los datos de los controles al objeto
            myCampo.NOMBRE = txtNombre.Text.Trim();
            myCampo.UBICACION = txtLocalidad.Text.Trim();
         
          
            

        }
        #endregion

        #region Método que selecciona una fila en la grilla dependiendo del 
        private void ReposicionarById(int myId)
        {
            //recorro la grilla para encontrar el Id o Cod buscado
            foreach (DataGridViewRow myRow in this.dgvCampo.Rows)
            {
                // Cuando lo encuentro
                if (Convert.ToInt32(myRow.Cells["COD_CAMPO"].Value) == myId)
                {
                    // Devuelvo el foco a la fila de la grilla desde donde se llamó
                    this.dgvCampo.CurrentCell = dgvCampo[1, myRow.Index];
                    // Ejecuto el evento Selection Changed de la grilla para que me pase el detalle del comprobante a la grilla de abajo
                    EventArgs ea = new EventArgs();
                    this.dgvCampo_SelectionChanged(this.dgvCampo, ea);
                }
            }
        }
        #endregion
        #endregion

        #region Eventos del formulario

        #region Evento Load del formulario

        private void frmCampo_Load(object sender, EventArgs e)
        {
            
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
            if (dgvCampo.CurrentRow == null) return;
            GrillaObjeto();
            // Almaceno la respuesta del usuario a la pregunta si confirma la eliminación del registro
            DialogResult myRespuesta = MessageBox.Show("Confirma eliminar el registro seleccionado ? ", "ADVERTENCIA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (myRespuesta == DialogResult.Yes)
            {
                clsMetodos.Intentar(() => clsMetodos.Ejecutar("delete from CAMPO where COD_CAMPO = @cod", clsMetodos.Par("@cod", myCampo.COD_CAMPO)));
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
            dgvCampo.AutoGenerateColumns = false;
            dgvCampo.DataSource = clsMetodos.GetSql("select * from CAMPO where NOMBRE like @nombre order by NOMBRE",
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
            if (txtNombre.Text.Trim() == "")
            {
                clsMetodos.Avisar("Escriba el nombre del campo.");
                txtNombre.Focus();
                return;
            }
            // Paso los datos de los controles al objeto
            ControlesObjeto();
            if (!clsMetodos.Intentar(() =>
            {
                if (myEstado == "A")
                {
                    myCampo.COD_CAMPO = clsMetodos.Insertar("insert into CAMPO (UBICACION, NOMBRE) values (@ubicacion, @nombre)",
                        clsMetodos.Par("@ubicacion", myCampo.UBICACION), clsMetodos.Par("@nombre", myCampo.NOMBRE));
                }
                else
                {
                    clsMetodos.Ejecutar("update CAMPO set NOMBRE = @nombre, UBICACION = @ubicacion where COD_CAMPO = @cod",
                        clsMetodos.Par("@ubicacion", myCampo.UBICACION), clsMetodos.Par("@nombre", myCampo.NOMBRE), clsMetodos.Par("@cod", myCampo.COD_CAMPO));
                }
            })) return;
            int codigo = myCampo.COD_CAMPO;
            // Recargo los datos a la grilla para que se vean los cambios
            CargarGrilla();
            ReposicionarById(codigo);
            // Cambio el estado de la variable de control
            myEstado = "C";
            // Activo los botones y habilito los controles
            ActivarBotones();
            HabilitarControles();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            using (clsImpresion doc = clsImpresion.Listado("Listado de campos", dgvCampo))
            {
                doc.VistaPrevia(this);
            }
        }
        #endregion

        #endregion


        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            // Paso los datos de la grilla al objeto y del objeto a los controles
            GrillaObjeto();
            ObjetoControles();
        }

        private void dgvCampo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Paso los datos de la grilla al objeto y del objeto a los controles
            GrillaObjeto();
            ObjetoControles();

        }

       

        private void txtLocalidad2_TextChanged(object sender, EventArgs e)
        {
            txtApellido_busqueda_TextChanged(sender, e);
        }

        private void dgvCampo_SelectionChanged(object sender, EventArgs e)
        {
            // Paso los datos de la grilla al objeto y del objeto a los controles
            GrillaObjeto();
            ObjetoControles();
        }

        private void txtLocalidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void gpbBusqueda_Enter(object sender, EventArgs e)
        {

        }
    }
}
