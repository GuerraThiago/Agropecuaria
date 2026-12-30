namespace Agropecuaria
{
    partial class frmPuestoTrabajo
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
            this.btnQuitar = new System.Windows.Forms.Button();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblDesde = new System.Windows.Forms.Label();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.dgvPuesto = new System.Windows.Forms.DataGridView();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.pan = new System.Windows.Forms.Panel();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.gpbBusquedad_Nombre = new System.Windows.Forms.GroupBox();
            this.txtNombre_Busquedad = new System.Windows.Forms.TextBox();
            this.lblNombre2 = new System.Windows.Forms.Label();
            this.txtJornal = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip3 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip4 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip5 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip6 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip7 = new System.Windows.Forms.ToolTip(this.components);
            this.COD_PUESTO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE_PUESTO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.JORNAL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuesto)).BeginInit();
            this.pan.SuspendLayout();
            this.gpbBusquedad_Nombre.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblNombre.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombre.Location = new System.Drawing.Point(409, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(54, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "PUESTO";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(483, 28);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(119, 21);
            this.txtNombre.TabIndex = 1;
            // 
            // dgvPuesto
            // 
            this.dgvPuesto.AllowUserToAddRows = false;
            this.dgvPuesto.AllowUserToDeleteRows = false;
            this.dgvPuesto.AllowUserToResizeColumns = false;
            this.dgvPuesto.AllowUserToResizeRows = false;
            this.dgvPuesto.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvPuesto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPuesto.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COD_PUESTO,
            this.NOMBRE_PUESTO,
            this.JORNAL});
            this.dgvPuesto.Location = new System.Drawing.Point(19, 14);
            this.dgvPuesto.Name = "dgvPuesto";
            this.dgvPuesto.ReadOnly = true;
            this.dgvPuesto.RowHeadersVisible = false;
            this.dgvPuesto.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvPuesto.Size = new System.Drawing.Size(306, 155);
            this.dgvPuesto.TabIndex = 2;
            this.dgvPuesto.SelectionChanged += new System.EventHandler(this.dgvPuesto_SelectionChanged);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnCancelar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.Image = global::Agropecuaria.Properties.Resources.cancel;
            this.btnCancelar.Location = new System.Drawing.Point(536, 17);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 45);
            this.btnCancelar.TabIndex = 5;
            this.toolTip2.SetToolTip(this.btnCancelar, "Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnNuevo.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNuevo.Image = global::Agropecuaria.Properties.Resources.Agregar;
            this.btnNuevo.Location = new System.Drawing.Point(12, 17);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(90, 45);
            this.btnNuevo.TabIndex = 0;
            this.toolTip7.SetToolTip(this.btnNuevo, "Nuevo");
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnBorrar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnBorrar.Image = global::Agropecuaria.Properties.Resources.Borrar;
            this.btnBorrar.Location = new System.Drawing.Point(221, 17);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(90, 45);
            this.btnBorrar.TabIndex = 2;
            this.toolTip5.SetToolTip(this.btnBorrar, "Borrar");
            this.btnBorrar.UseVisualStyleBackColor = false;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnModificar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnModificar.Image = global::Agropecuaria.Properties.Resources.Editar;
            this.btnModificar.Location = new System.Drawing.Point(108, 17);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(107, 45);
            this.btnModificar.TabIndex = 1;
            this.toolTip6.SetToolTip(this.btnModificar, "Modificar");
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnSalir.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnSalir.Image = global::Agropecuaria.Properties.Resources.Salir1;
            this.btnSalir.Location = new System.Drawing.Point(858, 17);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(90, 45);
            this.btnSalir.TabIndex = 6;
            this.toolTip1.SetToolTip(this.btnSalir, "Salir");
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnAceptar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAceptar.Image = global::Agropecuaria.Properties.Resources.Aceptar;
            this.btnAceptar.Location = new System.Drawing.Point(440, 17);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(90, 45);
            this.btnAceptar.TabIndex = 4;
            this.toolTip3.SetToolTip(this.btnAceptar, "Aceptar");
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // pan
            // 
            this.pan.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pan.Controls.Add(this.btnBuscar);
            this.pan.Controls.Add(this.btnNuevo);
            this.pan.Controls.Add(this.btnModificar);
            this.pan.Controls.Add(this.btnAceptar);
            this.pan.Controls.Add(this.btnBorrar);
            this.pan.Controls.Add(this.btnCancelar);
            this.pan.Controls.Add(this.btnSalir);
            this.pan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pan.Location = new System.Drawing.Point(0, 176);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(960, 81);
            this.pan.TabIndex = 4;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnBuscar.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.Image = global::Agropecuaria.Properties.Resources.find;
            this.btnBuscar.Location = new System.Drawing.Point(317, 17);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(90, 45);
            this.btnBuscar.TabIndex = 3;
            this.toolTip4.SetToolTip(this.btnBuscar, "Buscar");
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // gpbBusquedad_Nombre
            // 
            this.gpbBusquedad_Nombre.BackColor = System.Drawing.SystemColors.ControlLight;
            this.gpbBusquedad_Nombre.Controls.Add(this.txtNombre_Busquedad);
            this.gpbBusquedad_Nombre.Controls.Add(this.lblNombre2);
            this.gpbBusquedad_Nombre.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.gpbBusquedad_Nombre.Location = new System.Drawing.Point(356, 108);
            this.gpbBusquedad_Nombre.Name = "gpbBusquedad_Nombre";
            this.gpbBusquedad_Nombre.Size = new System.Drawing.Size(247, 62);
            this.gpbBusquedad_Nombre.TabIndex = 3;
            this.gpbBusquedad_Nombre.TabStop = false;
            this.gpbBusquedad_Nombre.Text = "BÚSQUEDA";
            // 
            // txtNombre_Busquedad
            // 
            this.txtNombre_Busquedad.Location = new System.Drawing.Point(77, 25);
            this.txtNombre_Busquedad.Name = "txtNombre_Busquedad";
            this.txtNombre_Busquedad.Size = new System.Drawing.Size(116, 21);
            this.txtNombre_Busquedad.TabIndex = 1;
            this.txtNombre_Busquedad.Click += new System.EventHandler(this.txtNombre_busqueda_TextChanged);
            this.txtNombre_Busquedad.TextChanged += new System.EventHandler(this.txtNombre_busqueda_TextChanged);
            // 
            // lblNombre2
            // 
            this.lblNombre2.AutoSize = true;
            this.lblNombre2.Location = new System.Drawing.Point(7, 29);
            this.lblNombre2.Name = "lblNombre2";
            this.lblNombre2.Size = new System.Drawing.Size(54, 15);
            this.lblNombre2.TabIndex = 0;
            this.lblNombre2.Text = "PUESTO";
            // 
            // txtJornal
            // 
            this.txtJornal.Location = new System.Drawing.Point(483, 55);
            this.txtJornal.Name = "txtJornal";
            this.txtJornal.Size = new System.Drawing.Size(119, 21);
            this.txtJornal.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(409, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "JORNAL";
            // 
            // COD_PUESTO
            // 
            this.COD_PUESTO.DataPropertyName = "COD_PUESTO";
            this.COD_PUESTO.HeaderText = "COD_PUESTO";
            this.COD_PUESTO.Name = "COD_PUESTO";
            this.COD_PUESTO.ReadOnly = true;
            this.COD_PUESTO.Visible = false;
            // 
            // NOMBRE_PUESTO
            // 
            this.NOMBRE_PUESTO.DataPropertyName = "NOMBRE_PUESTO";
            this.NOMBRE_PUESTO.HeaderText = "PUESTO";
            this.NOMBRE_PUESTO.Name = "NOMBRE_PUESTO";
            this.NOMBRE_PUESTO.ReadOnly = true;
            // 
            // JORNAL
            // 
            this.JORNAL.DataPropertyName = "JORNAL";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.JORNAL.DefaultCellStyle = dataGridViewCellStyle1;
            this.JORNAL.HeaderText = "JORNAL";
            this.JORNAL.Name = "JORNAL";
            this.JORNAL.ReadOnly = true;
            // 
            // lblDesde
            // 
            this.lblDesde.Location = new System.Drawing.Point(395, 85);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.AutoSize = true;
            this.lblDesde.Text = "RIGE DESDE";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Location = new System.Drawing.Point(483, 82);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(119, 21);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // dgvHistorial
            // 
            this.dgvHistorial.Location = new System.Drawing.Point(640, 14);
            this.dgvHistorial.Name = "dgvHistorial";
            this.dgvHistorial.Size = new System.Drawing.Size(300, 125);
            this.dgvHistorial.AllowUserToAddRows = false;
            this.dgvHistorial.AllowUserToDeleteRows = false;
            this.dgvHistorial.ReadOnly = true;
            this.dgvHistorial.MultiSelect = false;
            this.dgvHistorial.RowHeadersVisible = false;
            this.dgvHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // btnQuitar
            // 
            this.btnQuitar.Location = new System.Drawing.Point(640, 143);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(130, 26);
            this.btnQuitar.Text = "QUITAR JORNAL";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // frmPuestoTrabajo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(960, 257);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.dgvHistorial);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.txtJornal);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gpbBusquedad_Nombre);
            this.Controls.Add(this.pan);
            this.Controls.Add(this.dgvPuesto);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPuestoTrabajo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PUESTOS DE TRABAJO";
            this.Load += new System.EventHandler(this.frmPuestoTrabajo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuesto)).EndInit();
            this.pan.ResumeLayout(false);
            this.gpbBusquedad_Nombre.ResumeLayout(false);
            this.gpbBusquedad_Nombre.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.DataGridView dgvPuesto;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Panel pan;
        private System.Windows.Forms.GroupBox gpbBusquedad_Nombre;
        private System.Windows.Forms.TextBox txtNombre_Busquedad;
        private System.Windows.Forms.Label lblNombre2;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtJornal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.ToolTip toolTip7;
        private System.Windows.Forms.ToolTip toolTip5;
        private System.Windows.Forms.ToolTip toolTip6;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip3;
        private System.Windows.Forms.ToolTip toolTip4;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_PUESTO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE_PUESTO;
        private System.Windows.Forms.DataGridViewTextBoxColumn JORNAL;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.Button btnQuitar;
    }
}