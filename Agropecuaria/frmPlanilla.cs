using System;
using System.Data;
using System.Windows.Forms;

namespace Agropecuaria
{
    // Carga la jornada, las horas extra y las faltas de todos los empleados de un campo en una sola pantalla
    public partial class frmPlanilla : Form
    {
        public frmPlanilla()
        {
            InitializeComponent();
        }

        #region Variables del formulario
        DataTable planilla;
        // Día y campo que se ven en la grilla
        DateTime fechaVista;
        int campoVisto;
        bool todosVistos;
        bool bCargando = true;
        #endregion

        #region Métodos del formulario
        private void CrearColumnas()
        {
            clsMetodos.AgregarColumna(dgvPlanilla, "LEGAJO", "LEGAJO", 70);
            clsMetodos.AgregarColumna(dgvPlanilla, "EMPLEADO", "EMPLEADO", 200);
            dgvPlanilla.Columns.Add(new DataGridViewComboBoxColumn
            {
                Name = "JORNADA",
                DataPropertyName = "JORNADA",
                HeaderText = "JORNADA",
                Width = 180,
                ValueMember = "CODIGO",
                DisplayMember = "NOMBRE",
                DataSource = clsPlanilla.Opciones(),
                FlatStyle = FlatStyle.Flat
            });
            dgvPlanilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "HORAS", DataPropertyName = "HORAS", HeaderText = "HORAS EXTRA", Width = 90 });
            dgvPlanilla.Columns["HORAS"].DefaultCellStyle.Format = "0.##";
            dgvPlanilla.Columns["HORAS"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPlanilla.Columns.Add(new DataGridViewTextBoxColumn { Name = "MOTIVO", DataPropertyName = "MOTIVO", HeaderText = "MOTIVO DE LA FALTA", Width = 180, MaxInputLength = 100 });
            clsMetodos.AgregarColumna(dgvPlanilla, "NOTA", "NOTA", 210);
            dgvPlanilla.Columns["NOTA"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void CargarPlanilla()
        {
            fechaVista = dtpFecha.Value.Date;
            campoVisto = clsMetodos.Entero(cboCampo.SelectedValue);
            todosVistos = chkTodos.Checked;
            planilla = clsPlanilla.Cargar(fechaVista, campoVisto, todosVistos);
            dgvPlanilla.DataSource = planilla;
            foreach (DataGridViewRow fila in dgvPlanilla.Rows)
            {
                // Lo que ya está cerrado se ve, pero no se edita
                if (Convert.ToBoolean(((DataRowView)fila.DataBoundItem)["CERRADO"]))
                {
                    fila.ReadOnly = true;
                    fila.DefaultCellStyle.BackColor = System.Drawing.Color.Gainsboro;
                }
            }
            lblDia.Text = clsMetodos.Argentina.DateTimeFormat.GetDayName(fechaVista.DayOfWeek);
            MostrarEstado();
        }

        private bool HayCambios()
        {
            dgvPlanilla.EndEdit();
            if (BindingContext[planilla] != null) BindingContext[planilla].EndCurrentEdit();
            return planilla.GetChanges() != null;
        }

        private void MostrarEstado()
        {
            int vacios = 0, enOtroCampo = 0;
            foreach (DataRow fila in planilla.Rows)
            {
                if (Convert.ToString(fila["JORNADA"]) != "") continue;
                if (Convert.ToString(fila["NOTA"]).Contains("También en")) enOtroCampo++;
                else vacios++;
            }
            lblEstado.Text = planilla.Rows.Count == 0
                ? "No hay empleados con este campo asignado. Marque \"Mostrar empleados de otros campos\" para verlos."
                : planilla.Rows.Count + " empleados, " + vacios + " sin cargar" + (enOtroCampo > 0 ? ", " + enOtroCampo + " con jornada en otro campo." : ".");
        }

        private bool Guardar()
        {
            if (!HayCambios()) return true;
            int guardadas = 0;
            if (!clsMetodos.Intentar(() => guardadas = clsPlanilla.Guardar(fechaVista, campoVisto, planilla))) return false;
            CargarVista();
            lblEstado.Text = "Guardado: " + guardadas + (guardadas == 1 ? " empleado. " : " empleados. ") + lblEstado.Text;
            return true;
        }

        // Vuelve a leer el día y el campo que estaban en pantalla
        private void CargarVista()
        {
            RestaurarFiltro();
            CargarPlanilla();
        }

        private void RestaurarFiltro()
        {
            bCargando = true;
            dtpFecha.Value = fechaVista;
            cboCampo.SelectedValue = campoVisto;
            chkTodos.Checked = todosVistos;
            bCargando = false;
        }

        // Si hay cambios sin guardar, pregunta qué hacer. Devuelve false si hay que quedarse donde estaba.
        private bool PuedeSeguir()
        {
            if (!HayCambios()) return true;
            DialogResult respuesta = MessageBox.Show("Hay cambios sin guardar en la planilla del " + fechaVista.ToString("dd/MM/yyyy") + ". ¿Guardarlos?",
                "CONFIRMAR", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Cancel) return false;
            if (respuesta == DialogResult.No) return true;
            return clsMetodos.Intentar(() => clsPlanilla.Guardar(fechaVista, campoVisto, planilla));
        }
        #endregion

        #region Eventos del formulario
        private void frmPlanilla_Load(object sender, EventArgs e)
        {
            CrearColumnas();
            clsMetodos.CargarCombo(cboCampo, "CAMPO", "NOMBRE", "COD_CAMPO");
            dtpFecha.Value = DateTime.Today;
            CargarPlanilla();
            bCargando = false;
        }

        private void Filtro_Changed(object sender, EventArgs e)
        {
            if (bCargando) return;
            if (PuedeSeguir()) CargarPlanilla();
            else RestaurarFiltro();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            dtpFecha.Value = dtpFecha.Value.AddDays(-1);
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            dtpFecha.Value = dtpFecha.Value.AddDays(1);
        }

        // Marca jornada completa a quienes no tienen nada cargado ese día. No guarda: antes se pueden corregir.
        private void btnCompletas_Click(object sender, EventArgs e)
        {
            HayCambios(); // termina la edición de la celda actual
            foreach (DataRow fila in planilla.Rows)
            {
                if (Convert.ToString(fila["JORNADA"]) == "" && Convert.ToString(fila["NOTA"]) == "")
                {
                    fila["JORNADA"] = clsPlanilla.Completa;
                }
            }
            MostrarEstado();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPlanilla_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (planilla != null && !PuedeSeguir()) e.Cancel = true;
        }

        // La opción elegida en la lista se toma en el momento, sin esperar a salir de la celda
        private void dgvPlanilla_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPlanilla.IsCurrentCellDirty && dgvPlanilla.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvPlanilla.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvPlanilla_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (planilla != null && !bCargando) MostrarEstado();
        }

        // Las horas aceptan coma o punto decimal, como en el resto del programa
        private void dgvPlanilla_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            decimal horas;
            if (dgvPlanilla.Columns[e.ColumnIndex].Name == "HORAS" && clsMetodos.InterpretarDecimal(Convert.ToString(e.Value), out horas))
            {
                e.Value = horas;
                e.ParsingApplied = true;
            }
        }

        private void dgvPlanilla_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            clsMetodos.Avisar("El valor no es válido. Las horas extra se escriben, por ejemplo, 2 o 2,5.");
            e.Cancel = true;
        }
        #endregion
    }
}
