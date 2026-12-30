namespace Agropecuaria
{
    partial class frmConfiguracion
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
            this.btnAgregarAño = new System.Windows.Forms.Button();
            this.lstAños = new System.Windows.Forms.ListBox();
            this.lblAños = new System.Windows.Forms.Label();
            this.lblNota = new System.Windows.Forms.Label();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.txtPorcentaje = new System.Windows.Forms.TextBox();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dgvPorcentajes = new System.Windows.Forms.DataGridView();
            this.lblPresentismo = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            // 
            // pan
            // 
            this.pan.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pan.Location = new System.Drawing.Point(0, 334);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(620, 66);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(530, 12);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 42);
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.BackColor = System.Drawing.Color.White;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            this.btnSalir.Image = global::Agropecuaria.Properties.Resources.Salir;
            // 
            // lblPresentismo
            // 
            this.lblPresentismo.Location = new System.Drawing.Point(12, 15);
            this.lblPresentismo.Name = "lblPresentismo";
            this.lblPresentismo.AutoSize = true;
            this.lblPresentismo.Text = "PORCENTAJE DE PRESENTISMO";
            // 
            // dgvPorcentajes
            // 
            this.dgvPorcentajes.Location = new System.Drawing.Point(12, 35);
            this.dgvPorcentajes.Name = "dgvPorcentajes";
            this.dgvPorcentajes.Size = new System.Drawing.Size(330, 180);
            this.dgvPorcentajes.AllowUserToAddRows = false;
            this.dgvPorcentajes.AllowUserToDeleteRows = false;
            this.dgvPorcentajes.ReadOnly = true;
            this.dgvPorcentajes.MultiSelect = false;
            this.dgvPorcentajes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPorcentajes.RowHeadersVisible = false;
            // 
            // lblDesde
            // 
            this.lblDesde.Location = new System.Drawing.Point(12, 230);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.AutoSize = true;
            this.lblDesde.Text = "RIGE DESDE";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Location = new System.Drawing.Point(95, 227);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(110, 20);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.Location = new System.Drawing.Point(215, 230);
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Text = "PORCENTAJE";
            // 
            // txtPorcentaje
            // 
            this.txtPorcentaje.Location = new System.Drawing.Point(292, 227);
            this.txtPorcentaje.Name = "txtPorcentaje";
            this.txtPorcentaje.Size = new System.Drawing.Size(50, 20);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(12, 255);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(130, 30);
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.BackColor = System.Drawing.Color.White;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnQuitar
            // 
            this.btnQuitar.Location = new System.Drawing.Point(152, 255);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(130, 30);
            this.btnQuitar.Text = "QUITAR";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.BackColor = System.Drawing.Color.White;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // lblNota
            // 
            this.lblNota.Location = new System.Drawing.Point(12, 296);
            this.lblNota.Name = "lblNota";
            this.lblNota.AutoSize = true;
            this.lblNota.Text = "Cada período usa el porcentaje que rige en su primer día. Los cerrados no cambian.";
            // 
            // lblAños
            // 
            this.lblAños.Location = new System.Drawing.Point(390, 15);
            this.lblAños.Name = "lblAños";
            this.lblAños.AutoSize = true;
            this.lblAños.Text = "AÑOS DISPONIBLES";
            // 
            // lstAños
            // 
            this.lstAños.Location = new System.Drawing.Point(390, 35);
            this.lstAños.Name = "lstAños";
            this.lstAños.Size = new System.Drawing.Size(200, 180);
            // 
            // btnAgregarAño
            // 
            this.btnAgregarAño.Location = new System.Drawing.Point(390, 227);
            this.btnAgregarAño.Name = "btnAgregarAño";
            this.btnAgregarAño.Size = new System.Drawing.Size(200, 30);
            this.btnAgregarAño.Text = "AGREGAR EL AÑO SIGUIENTE";
            this.btnAgregarAño.UseVisualStyleBackColor = true;
            this.btnAgregarAño.BackColor = System.Drawing.Color.White;
            this.btnAgregarAño.Click += new System.EventHandler(this.btnAgregarAño_Click);
            // 
            // frmConfiguracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(620, 400);
            this.pan.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnAgregarAño);
            this.Controls.Add(this.lstAños);
            this.Controls.Add(this.lblAños);
            this.Controls.Add(this.lblNota);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtPorcentaje);
            this.Controls.Add(this.lblPorcentaje);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.dgvPorcentajes);
            this.Controls.Add(this.lblPresentismo);
            this.Controls.Add(this.pan);
            this.Name = "frmConfiguracion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CONFIGURACIÓN";
            this.Load += new System.EventHandler(this.frmConfiguracion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pan;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblPresentismo;
        private System.Windows.Forms.DataGridView dgvPorcentajes;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.TextBox txtPorcentaje;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.Label lblAños;
        private System.Windows.Forms.ListBox lstAños;
        private System.Windows.Forms.Button btnAgregarAño;
    }
}
