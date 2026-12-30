namespace Agropecuaria
{
    partial class frmPlanilla
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pan = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.dgvPlanilla = new System.Windows.Forms.DataGridView();
            this.chkTodos = new System.Windows.Forms.CheckBox();
            this.cboCampo = new System.Windows.Forms.ComboBox();
            this.lblCampo = new System.Windows.Forms.Label();
            this.lblDia = new System.Windows.Forms.Label();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblFecha = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnCompletas = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            // 
            // pan
            // 
            this.pan.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pan.Location = new System.Drawing.Point(0, 494);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(980, 66);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(12, 12);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(130, 42);
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.BackColor = System.Drawing.Color.White;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnGuardar.Image = global::Agropecuaria.Properties.Resources.Aceptar;
            this.btnGuardar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnCompletas
            // 
            this.btnCompletas.Location = new System.Drawing.Point(160, 12);
            this.btnCompletas.Name = "btnCompletas";
            this.btnCompletas.Size = new System.Drawing.Size(240, 42);
            this.btnCompletas.Text = "MARCAR LOS VACÍOS COMO COMPLETA";
            this.btnCompletas.UseVisualStyleBackColor = true;
            this.btnCompletas.BackColor = System.Drawing.Color.White;
            this.btnCompletas.Click += new System.EventHandler(this.btnCompletas_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(890, 12);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 42);
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.BackColor = System.Drawing.Color.White;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            this.btnSalir.Image = global::Agropecuaria.Properties.Resources.Salir;
            // 
            // lblFecha
            // 
            this.lblFecha.Location = new System.Drawing.Point(12, 18);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.AutoSize = true;
            this.lblFecha.Text = "FECHA";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Location = new System.Drawing.Point(60, 15);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(110, 20);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.ValueChanged += new System.EventHandler(this.Filtro_Changed);
            // 
            // btnAnterior
            // 
            this.btnAnterior.Location = new System.Drawing.Point(176, 14);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(30, 22);
            this.btnAnterior.Text = "<";
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.BackColor = System.Drawing.Color.White;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.Location = new System.Drawing.Point(208, 14);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(30, 22);
            this.btnSiguiente.Text = ">";
            this.btnSiguiente.UseVisualStyleBackColor = true;
            this.btnSiguiente.BackColor = System.Drawing.Color.White;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // lblDia
            // 
            this.lblDia.Location = new System.Drawing.Point(246, 18);
            this.lblDia.Name = "lblDia";
            this.lblDia.AutoSize = true;
            this.lblDia.Text = "";
            // 
            // lblCampo
            // 
            this.lblCampo.Location = new System.Drawing.Point(340, 18);
            this.lblCampo.Name = "lblCampo";
            this.lblCampo.AutoSize = true;
            this.lblCampo.Text = "CAMPO";
            // 
            // cboCampo
            // 
            this.cboCampo.Location = new System.Drawing.Point(390, 15);
            this.cboCampo.Name = "cboCampo";
            this.cboCampo.Size = new System.Drawing.Size(220, 21);
            this.cboCampo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCampo.SelectionChangeCommitted += new System.EventHandler(this.Filtro_Changed);
            // 
            // chkTodos
            // 
            this.chkTodos.Location = new System.Drawing.Point(630, 17);
            this.chkTodos.Name = "chkTodos";
            this.chkTodos.AutoSize = true;
            this.chkTodos.Text = "Mostrar empleados de otros campos";
            this.chkTodos.CheckedChanged += new System.EventHandler(this.Filtro_Changed);
            // 
            // dgvPlanilla
            // 
            this.dgvPlanilla.Location = new System.Drawing.Point(12, 50);
            this.dgvPlanilla.Name = "dgvPlanilla";
            this.dgvPlanilla.Size = new System.Drawing.Size(956, 400);
            this.dgvPlanilla.AllowUserToAddRows = false;
            this.dgvPlanilla.AllowUserToDeleteRows = false;
            this.dgvPlanilla.AutoGenerateColumns = false;
            this.dgvPlanilla.RowHeadersVisible = false;
            this.dgvPlanilla.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPlanilla.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvPlanilla.CellParsing += new System.Windows.Forms.DataGridViewCellParsingEventHandler(this.dgvPlanilla_CellParsing);
            this.dgvPlanilla.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvPlanilla_DataError);
            this.dgvPlanilla.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvPlanilla_CurrentCellDirtyStateChanged);
            this.dgvPlanilla.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlanilla_CellValueChanged);
            // 
            // lblEstado
            // 
            this.lblEstado.Location = new System.Drawing.Point(12, 460);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.AutoSize = true;
            this.lblEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEstado.Text = "";
            // 
            // frmPlanilla
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(980, 560);
            this.pan.Controls.Add(this.btnSalir);
            this.pan.Controls.Add(this.btnCompletas);
            this.pan.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.dgvPlanilla);
            this.Controls.Add(this.chkTodos);
            this.Controls.Add(this.cboCampo);
            this.Controls.Add(this.lblCampo);
            this.Controls.Add(this.lblDia);
            this.Controls.Add(this.btnSiguiente);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.pan);
            this.Name = "frmPlanilla";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PLANILLA DIARIA";
            this.Load += new System.EventHandler(this.frmPlanilla_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPlanilla_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pan;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCompletas;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Label lblDia;
        private System.Windows.Forms.Label lblCampo;
        private System.Windows.Forms.ComboBox cboCampo;
        private System.Windows.Forms.CheckBox chkTodos;
        private System.Windows.Forms.DataGridView dgvPlanilla;
        private System.Windows.Forms.Label lblEstado;
    }
}
