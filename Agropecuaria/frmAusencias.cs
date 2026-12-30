using System;
using System.Windows.Forms;

namespace Agropecuaria
{
    // Faltas de un empleado. Una falta injustificada quita el presentismo del período en que cae.
    public partial class frmAusencias : Form
    {
        public frmAusencias()
        {
            InitializeComponent();
        }

        #region Variables del formulario
        // "A" = alta, "M" = modificando, "C" = en espera
        string myEstado = "C";
        clsAusencia myAusencia = new clsAusencia();
        #endregion

        #region Métodos del formulario
        // Muestra los botones y habilita los controles según el estado
        private void ActivarControles()
        {
            bool editando = myEstado != "C";
            bool hayFilas = dgvAusencias.RowCount != 0;
            btnNuevo.Visible = !editando;
            btnModificar.Visible = !editando && hayFilas;
            btnBorrar.Visible = !editando && hayFilas;
            btnSalir.Visible = !editando;
            btnAceptar.Visible = editando;
            btnCancelar.Visible = editando;

            dgvAusencias.Enabled = !editando;
            dtpFecha.Enabled = editando;
            gpbJustificada.Enabled = editando;
            txtMotivo.Enabled = editando;
        }

        private void CargarGrilla()
        {
            dgvAusencias.AutoGenerateColumns = false;
            dgvAusencias.DataSource = clsMetodos.GetSql("select * from Vista_Ausencias where COD_EMPLEADOS = @emp order by FECHA desc",
                clsMetodos.Par("@emp", clsGlobales.EmpleadoPublico.COD_EMPLEADOS));
            if (dgvAusencias.RowCount == 0)
            {
                LimpiarControles();
            }
        }

        private void GrillaObjeto()
        {
            DataGridViewCellCollection celdas = dgvAusencias.CurrentRow.Cells;
            myAusencia.COD_AUSENCIAS = Convert.ToInt32(celdas["COD_AUSENCIAS"].Value);
            myAusencia.FECHA = Convert.ToDateTime(celdas["FECHA"].Value);
            myAusencia.JUSTIFICADA = Convert.ToBoolean(celdas["JUSTIFICADA"].Value);
            myAusencia.MOTIVO = Convert.ToString(celdas["MOTIVO"].Value);
        }

        private void ObjetoControles()
        {
            dtpFecha.Value = myAusencia.FECHA;
            rdbSi.Checked = myAusencia.JUSTIFICADA;
            rdbNo.Checked = !myAusencia.JUSTIFICADA;
            txtMotivo.Text = myAusencia.MOTIVO;
        }

        // Devuelve false si falta algún dato
        private bool ControlesObjeto()
        {
            if (!rdbSi.Checked && !rdbNo.Checked)
            {
                clsMetodos.Avisar("Indique si la falta está justificada.");
                return false;
            }
            myAusencia.FECHA = dtpFecha.Value.Date;
            myAusencia.JUSTIFICADA = rdbSi.Checked;
            myAusencia.MOTIVO = txtMotivo.Text.Trim();
            return true;
        }

        private void LimpiarControles()
        {
            dtpFecha.Value = DateTime.Today;
            rdbSi.Checked = false;
            rdbNo.Checked = false;
            txtMotivo.Text = "";
        }

        private void ReposicionarByFecha(DateTime fecha)
        {
            foreach (DataGridViewRow myRow in dgvAusencias.Rows)
            {
                if (Convert.ToDateTime(myRow.Cells["FECHA"].Value) == fecha)
                {
                    dgvAusencias.CurrentCell = myRow.Cells["FECHA"];
                    GrillaObjeto();
                    ObjetoControles();
                    return;
                }
            }
        }
        #endregion

        #region Eventos del formulario
        private void frmAusencias_Load(object sender, EventArgs e)
        {
            txtEmpleado.Text = clsGlobales.EmpleadoPublico.APELLIDO + ", " + clsGlobales.EmpleadoPublico.NOMBRE;
            CargarGrilla();
            ActivarControles();
        }

        private void dgvAusencias_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAusencias.CurrentRow != null)
            {
                GrillaObjeto();
                ObjetoControles();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            myEstado = "A";
            ActivarControles();
            LimpiarControles();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvAusencias.CurrentRow == null) return;
            GrillaObjeto();
            ObjetoControles();
            myEstado = "M";
            ActivarControles();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgvAusencias.CurrentRow == null) return;
            GrillaObjeto();
            DialogResult myRespuesta = MessageBox.Show("Confirma eliminar el registro seleccionado ? ", "ADVERTENCIA", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (myRespuesta == DialogResult.Yes)
            {
                clsMetodos.Intentar(() => clsMetodos.Ejecutar("delete from AUSENCIAS where COD_AUSENCIAS = @cod", clsMetodos.Par("@cod", myAusencia.COD_AUSENCIAS)));
                CargarGrilla();
                ActivarControles();
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!ControlesObjeto()) return;
            string sql = myEstado == "A"
                ? "insert into AUSENCIAS (COD_EMPLEADOS, FECHA, JUSTIFICADA, MOTIVO) values (@emp, @fecha, @justificada, nullif(@motivo, ''))"
                : "update AUSENCIAS set FECHA = @fecha, JUSTIFICADA = @justificada, MOTIVO = nullif(@motivo, '') where COD_AUSENCIAS = @cod";
            if (!clsMetodos.Intentar(() => clsMetodos.Ejecutar(sql,
                clsMetodos.Par("@emp", clsGlobales.EmpleadoPublico.COD_EMPLEADOS),
                clsMetodos.Par("@fecha", myAusencia.FECHA),
                clsMetodos.Par("@justificada", myAusencia.JUSTIFICADA),
                clsMetodos.Par("@motivo", myAusencia.MOTIVO),
                clsMetodos.Par("@cod", myAusencia.COD_AUSENCIAS)))) return;

            DateTime fecha = myAusencia.FECHA;
            CargarGrilla();
            ReposicionarByFecha(fecha);
            myEstado = "C";
            ActivarControles();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            CargarGrilla();
            myEstado = "C";
            ActivarControles();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
