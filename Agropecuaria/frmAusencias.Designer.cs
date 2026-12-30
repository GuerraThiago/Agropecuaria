namespace Agropecuaria
{
    partial class frmAusencias
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvAusencias = new System.Windows.Forms.DataGridView();
            this.COD_AUSENCIAS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FECHA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.JUSTIFICADA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.MOTIVO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gpbJustificada = new System.Windows.Forms.GroupBox();
            this.rdbSi = new System.Windows.Forms.RadioButton();
            this.rdbNo = new System.Windows.Forms.RadioButton();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.lblAviso = new System.Windows.Forms.Label();
            this.APELLIDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtEmpleado = new System.Windows.Forms.TextBox();
            this.lbl = new System.Windows.Forms.Label();
            this.pan = new System.Windows.Forms.Panel();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip3 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip4 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip5 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip6 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAusencias)).BeginInit();
            this.pan.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAusencias
            // 
            this.dgvAusencias.AllowUserToAddRows = false;
            this.dgvAusencias.AllowUserToDeleteRows = false;
            this.dgvAusencias.AllowUserToResizeColumns = false;
            this.dgvAusencias.AllowUserToResizeRows = false;
            this.dgvAusencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAusencias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COD_AUSENCIAS,
            this.FECHA,
            this.APELLIDO,
            this.NOMBRE,
            this.JUSTIFICADA,
            this.MOTIVO});
            this.dgvAusencias.Location = new System.Drawing.Point(12, 12);
            this.dgvAusencias.Name = "dgvAusencias";
            this.dgvAusencias.ReadOnly = true;
            this.dgvAusencias.RowHeadersVisible = false;
            this.dgvAusencias.Size = new System.Drawing.Size(746, 246);
            this.dgvAusencias.TabIndex = 0;
            this.dgvAusencias.SelectionChanged += new System.EventHandler(this.dgvAusencias_SelectionChanged);
            // 
            // COD_AUSENCIAS
            // 
            this.COD_AUSENCIAS.DataPropertyName = "COD_AUSENCIAS";
            this.COD_AUSENCIAS.HeaderText = "COD_AUSENCIAS";
            this.COD_AUSENCIAS.Name = "COD_AUSENCIAS";
            this.COD_AUSENCIAS.ReadOnly = true;
            this.COD_AUSENCIAS.Visible = false;
            // 
            // FECHA
            // 
            this.FECHA.DataPropertyName = "FECHA";
            this.FECHA.HeaderText = "FECHA";
            this.FECHA.Name = "FECHA";
            this.FECHA.ReadOnly = true;
            this.FECHA.Width = 75;
            // 
            // APELLIDO
            // 
            this.APELLIDO.DataPropertyName = "APELLIDO";
            this.APELLIDO.HeaderText = "APELLIDO";
            this.APELLIDO.Name = "APELLIDO";
            this.APELLIDO.ReadOnly = true;
            // 
            // NOMBRE
            // 
            this.NOMBRE.DataPropertyName = "NOMBRE";
            this.NOMBRE.HeaderText = "NOMBRE";
            this.NOMBRE.Name = "NOMBRE";
            this.NOMBRE.ReadOnly = true;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(868, 17);
            this.dtpFecha.MaxDate = new System.DateTime(3000, 12, 31, 0, 0, 0, 0);
            this.dtpFecha.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(100, 20);
            this.dtpFecha.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(787, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 24;
            this.label4.Text = "FECHA";
            // 
            // txtEmpleado
            // 
            this.txtEmpleado.Enabled = false;
            this.txtEmpleado.Location = new System.Drawing.Point(868, 43);
            this.txtEmpleado.Name = "txtEmpleado";
            this.txtEmpleado.ReadOnly = true;
            this.txtEmpleado.Size = new System.Drawing.Size(101, 20);
            this.txtEmpleado.TabIndex = 0;
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(787, 46);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(66, 13);
            this.lbl.TabIndex = 26;
            this.lbl.Text = "EMPLEADO";
            // 
            // pan
            // 
            this.pan.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pan.Controls.Add(this.btnNuevo);
            this.pan.Controls.Add(this.btnModificar);
            this.pan.Controls.Add(this.btnBorrar);
            this.pan.Controls.Add(this.btnAceptar);
            this.pan.Controls.Add(this.btnCancelar);
            this.pan.Controls.Add(this.btnSalir);
            this.pan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pan.Location = new System.Drawing.Point(0, 267);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(987, 61);
            this.pan.TabIndex = 6;
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnNuevo.Image = global::Agropecuaria.Properties.Resources.Agregar;
            this.btnNuevo.Location = new System.Drawing.Point(12, 10);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(69, 45);
            this.btnNuevo.TabIndex = 0;
            this.toolTip6.SetToolTip(this.btnNuevo, "Nuevo");
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnModificar.Image = global::Agropecuaria.Properties.Resources.Editar;
            this.btnModificar.Location = new System.Drawing.Point(97, 10);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(67, 45);
            this.btnModificar.TabIndex = 1;
            this.toolTip5.SetToolTip(this.btnModificar, "Modificar");
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnBorrar.Image = global::Agropecuaria.Properties.Resources.Borrar;
            this.btnBorrar.Location = new System.Drawing.Point(186, 10);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(69, 45);
            this.btnBorrar.TabIndex = 2;
            this.toolTip4.SetToolTip(this.btnBorrar, "Borrar");
            this.btnBorrar.UseVisualStyleBackColor = false;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnAceptar.Image = global::Agropecuaria.Properties.Resources.Aceptar;
            this.btnAceptar.Location = new System.Drawing.Point(685, 10);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(70, 45);
            this.btnAceptar.TabIndex = 4;
            this.toolTip2.SetToolTip(this.btnAceptar, "Aceptar");
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnCancelar.Image = global::Agropecuaria.Properties.Resources.cancel;
            this.btnCancelar.Location = new System.Drawing.Point(600, 10);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(70, 45);
            this.btnCancelar.TabIndex = 3;
            this.toolTip3.SetToolTip(this.btnCancelar, "Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnSalir.Image = global::Agropecuaria.Properties.Resources.Salir;
            this.btnSalir.Location = new System.Drawing.Point(907, 13);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(74, 45);
            this.btnSalir.TabIndex = 5;
            this.toolTip2.SetToolTip(this.btnSalir, "Salir");
            this.toolTip1.SetToolTip(this.btnSalir, "Salir");
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // JUSTIFICADA
            // 
            this.JUSTIFICADA.DataPropertyName = "JUSTIFICADA";
            this.JUSTIFICADA.HeaderText = "JUSTIFICADA";
            this.JUSTIFICADA.Name = "JUSTIFICADA";
            this.JUSTIFICADA.ReadOnly = true;
            this.JUSTIFICADA.Width = 90;
            // 
            // MOTIVO
            // 
            this.MOTIVO.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MOTIVO.DataPropertyName = "MOTIVO";
            this.MOTIVO.HeaderText = "MOTIVO";
            this.MOTIVO.Name = "MOTIVO";
            this.MOTIVO.ReadOnly = true;
            // 
            // gpbJustificada
            // 
            this.gpbJustificada.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.gpbJustificada.Controls.Add(this.rdbSi);
            this.gpbJustificada.Controls.Add(this.rdbNo);
            this.gpbJustificada.Location = new System.Drawing.Point(787, 69);
            this.gpbJustificada.Name = "gpbJustificada";
            this.gpbJustificada.Size = new System.Drawing.Size(182, 42);
            this.gpbJustificada.TabIndex = 6;
            this.gpbJustificada.TabStop = false;
            this.gpbJustificada.Text = "JUSTIFICADA";
            // 
            // rdbSi
            // 
            this.rdbSi.AutoSize = true;
            this.rdbSi.Location = new System.Drawing.Point(82, 17);
            this.rdbSi.Name = "rdbSi";
            this.rdbSi.TabIndex = 0;
            this.rdbSi.Text = "SI";
            this.rdbSi.UseVisualStyleBackColor = true;
            // 
            // rdbNo
            // 
            this.rdbNo.AutoSize = true;
            this.rdbNo.Location = new System.Drawing.Point(130, 17);
            this.rdbNo.Name = "rdbNo";
            this.rdbNo.TabIndex = 1;
            this.rdbNo.Text = "NO";
            this.rdbNo.UseVisualStyleBackColor = true;
            // 
            // lblMotivo
            // 
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Location = new System.Drawing.Point(787, 120);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Text = "MOTIVO";
            // 
            // txtMotivo
            // 
            this.txtMotivo.Location = new System.Drawing.Point(787, 137);
            this.txtMotivo.MaxLength = 100;
            this.txtMotivo.Multiline = true;
            this.txtMotivo.Name = "txtMotivo";
            this.txtMotivo.Size = new System.Drawing.Size(182, 52);
            this.txtMotivo.TabIndex = 7;
            // 
            // lblAviso
            // 
            this.lblAviso.Location = new System.Drawing.Point(787, 194);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(188, 44);
            this.lblAviso.Text = "No escriba datos médicos (enfermedades, diagnósticos ni tratamientos).";
            // 
            // frmAusencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(987, 328);
            this.Controls.Add(this.gpbJustificada);
            this.Controls.Add(this.lblMotivo);
            this.Controls.Add(this.txtMotivo);
            this.Controls.Add(this.lblAviso);
            this.Controls.Add(this.pan);
            this.Controls.Add(this.txtEmpleado);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgvAusencias);
            this.Name = "frmAusencias";
            this.Text = "FALTAS";
            this.Load += new System.EventHandler(this.frmAusencias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAusencias)).EndInit();
            this.pan.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAusencias;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtEmpleado;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Panel pan;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.ToolTip toolTip3;
        private System.Windows.Forms.ToolTip toolTip4;
        private System.Windows.Forms.ToolTip toolTip6;
        private System.Windows.Forms.ToolTip toolTip5;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_AUSENCIAS;
        private System.Windows.Forms.DataGridViewTextBoxColumn FECHA;
        private System.Windows.Forms.DataGridViewCheckBoxColumn JUSTIFICADA;
        private System.Windows.Forms.DataGridViewTextBoxColumn MOTIVO;
        private System.Windows.Forms.GroupBox gpbJustificada;
        private System.Windows.Forms.RadioButton rdbSi;
        private System.Windows.Forms.RadioButton rdbNo;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.DataGridViewTextBoxColumn APELLIDO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE;
    }
}