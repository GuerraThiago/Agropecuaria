namespace Agropecuaria
{
    partial class frmExtras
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
            this.txtDetalle = new System.Windows.Forms.TextBox();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.txtAjuste = new System.Windows.Forms.TextBox();
            this.lblAjuste = new System.Windows.Forms.Label();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pan = new System.Windows.Forms.Panel();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.dgvExtra = new System.Windows.Forms.DataGridView();
            this.txtViatico = new System.Windows.Forms.TextBox();
            this.txtNafta = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.txtEmpleado = new System.Windows.Forms.TextBox();
            this.cboMes = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip3 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip4 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip5 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip6 = new System.Windows.Forms.ToolTip(this.components);
            this.cboAños = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPulverizadora = new System.Windows.Forms.TextBox();
            this.COD_EXTRAS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_MESES = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_AÑOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_EMPLEADOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.APELLIDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FECHA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AÑOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MES = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PERIODO_NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VIATICO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NAFTA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PULVERIZADORA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExtra)).BeginInit();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cboPeriodo = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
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
            this.pan.Location = new System.Drawing.Point(0, 298);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(1033, 61);
            this.pan.TabIndex = 6;
            this.pan.Paint += new System.Windows.Forms.PaintEventHandler(this.pan_Paint);
            // 
            // btnNuevo
            // 
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnNuevo.Image = global::Agropecuaria.Properties.Resources.Agregar;
            this.btnNuevo.Location = new System.Drawing.Point(92, 10);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(68, 43);
            this.btnNuevo.TabIndex = 0;
            this.toolTip6.SetToolTip(this.btnNuevo, "Nuevo");
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnModificar.Image = global::Agropecuaria.Properties.Resources.Editar;
            this.btnModificar.Location = new System.Drawing.Point(166, 10);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(68, 43);
            this.btnModificar.TabIndex = 1;
            this.toolTip5.SetToolTip(this.btnModificar, "Modificar");
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnBorrar.Image = global::Agropecuaria.Properties.Resources.Borrar;
            this.btnBorrar.Location = new System.Drawing.Point(240, 10);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(68, 43);
            this.btnBorrar.TabIndex = 2;
            this.toolTip4.SetToolTip(this.btnBorrar, "Borrar");
            this.btnBorrar.UseVisualStyleBackColor = false;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnAceptar.Image = global::Agropecuaria.Properties.Resources.Aceptar;
            this.btnAceptar.Location = new System.Drawing.Point(692, 10);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(68, 43);
            this.btnAceptar.TabIndex = 4;
            this.toolTip2.SetToolTip(this.btnAceptar, "Aceptar");
            this.toolTip1.SetToolTip(this.btnAceptar, "Aceptar");
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnCancelar.Image = global::Agropecuaria.Properties.Resources.cancel;
            this.btnCancelar.Location = new System.Drawing.Point(595, 10);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(68, 43);
            this.btnCancelar.TabIndex = 3;
            this.toolTip3.SetToolTip(this.btnCancelar, "Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnSalir.Image = global::Agropecuaria.Properties.Resources.Salir;
            this.btnSalir.Location = new System.Drawing.Point(953, 6);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(68, 43);
            this.btnSalir.TabIndex = 5;
            this.toolTip1.SetToolTip(this.btnSalir, "Salir");
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // dgvExtra
            // 
            this.dgvExtra.AllowUserToAddRows = false;
            this.dgvExtra.AllowUserToDeleteRows = false;
            this.dgvExtra.AllowUserToResizeColumns = false;
            this.dgvExtra.AllowUserToResizeRows = false;
            this.dgvExtra.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.dgvExtra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExtra.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COD_EXTRAS,
            this.COD_MESES,
            this.COD_AÑOS,
            this.COD_EMPLEADOS,
            this.APELLIDO,
            this.NOMBRE,
            this.FECHA,
            this.AÑOS,
            this.MES,
            this.PERIODO_NOMBRE,
            this.VIATICO,
            this.NAFTA,
            this.PULVERIZADORA});
            this.dgvExtra.Location = new System.Drawing.Point(0, 2);
            this.dgvExtra.Name = "dgvExtra";
            this.dgvExtra.RowHeadersVisible = false;
            this.dgvExtra.Size = new System.Drawing.Size(815, 250);
            this.dgvExtra.TabIndex = 0;
            this.dgvExtra.SelectionChanged += new System.EventHandler(this.dgvExtra_SelectionChanged);
            // 
            // txtViatico
            // 
            this.txtViatico.Location = new System.Drawing.Point(925, 114);
            this.txtViatico.Name = "txtViatico";
            this.txtViatico.Size = new System.Drawing.Size(96, 20);
            this.txtViatico.TabIndex = 2;
            // 
            // txtNafta
            // 
            this.txtNafta.Location = new System.Drawing.Point(925, 142);
            this.txtNafta.Name = "txtNafta";
            this.txtNafta.Size = new System.Drawing.Size(96, 20);
            this.txtNafta.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(844, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "VIATICO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(844, 149);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 36;
            this.label2.Text = "NAFTA";
            // 
            // lblEmpleado
            // 
            this.lblEmpleado.AutoSize = true;
            this.lblEmpleado.Location = new System.Drawing.Point(844, 37);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(66, 13);
            this.lblEmpleado.TabIndex = 37;
            this.lblEmpleado.Text = "EMPLEADO";
            // 
            // txtEmpleado
            // 
            this.txtEmpleado.Enabled = false;
            this.txtEmpleado.Location = new System.Drawing.Point(925, 30);
            this.txtEmpleado.Name = "txtEmpleado";
            this.txtEmpleado.Size = new System.Drawing.Size(96, 20);
            this.txtEmpleado.TabIndex = 1;
            // 
            // cboMes
            // 
            this.cboMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMes.FormattingEnabled = true;
            this.cboMes.Location = new System.Drawing.Point(925, 87);
            this.cboMes.Name = "cboMes";
            this.cboMes.SelectionChangeCommitted += new System.EventHandler(this.cboMesAño_SelectionChangeCommitted);
            this.cboMes.Size = new System.Drawing.Size(96, 21);
            this.cboMes.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(844, 95);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 40;
            this.label5.Text = "MES";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(925, 3);
            this.dtpFecha.MaxDate = new System.DateTime(3000, 12, 31, 0, 0, 0, 0);
            this.dtpFecha.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);
            this.dtpFecha.Size = new System.Drawing.Size(96, 20);
            this.dtpFecha.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(844, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 42;
            this.label4.Text = "FECHA";
            // 
            // cboAños
            // 
            this.cboAños.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAños.FormattingEnabled = true;
            this.cboAños.Location = new System.Drawing.Point(925, 56);
            this.cboAños.Name = "cboAños";
            this.cboAños.SelectionChangeCommitted += new System.EventHandler(this.cboMesAño_SelectionChangeCommitted);
            this.cboAños.Size = new System.Drawing.Size(96, 21);
            this.cboAños.TabIndex = 43;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(844, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 13);
            this.label3.TabIndex = 44;
            this.label3.Text = "AÑOS";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(821, 171);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 13);
            this.label6.TabIndex = 46;
            this.label6.Text = "PULVERIZADORA";
            // 
            // txtPulverizadora
            // 
            this.txtPulverizadora.Location = new System.Drawing.Point(925, 168);
            this.txtPulverizadora.Name = "txtPulverizadora";
            this.txtPulverizadora.Size = new System.Drawing.Size(96, 20);
            this.txtPulverizadora.TabIndex = 45;
            // 
            // COD_EXTRAS
            // 
            this.COD_EXTRAS.DataPropertyName = "COD_EXTRAS";
            this.COD_EXTRAS.HeaderText = "COD_EXTRA";
            this.COD_EXTRAS.Name = "COD_EXTRAS";
            this.COD_EXTRAS.Visible = false;
            // 
            // COD_MESES
            // 
            this.COD_MESES.DataPropertyName = "COD_MESES";
            this.COD_MESES.HeaderText = "COD_MESES";
            this.COD_MESES.Name = "COD_MESES";
            this.COD_MESES.Visible = false;
            // 
            // COD_AÑOS
            // 
            this.COD_AÑOS.DataPropertyName = "COD_AÑOS";
            this.COD_AÑOS.HeaderText = "COD_AÑOS";
            this.COD_AÑOS.Name = "COD_AÑOS";
            this.COD_AÑOS.Visible = false;
            // 
            // COD_EMPLEADOS
            // 
            this.COD_EMPLEADOS.DataPropertyName = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.HeaderText = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.Name = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.Visible = false;
            // 
            // APELLIDO
            // 
            this.APELLIDO.DataPropertyName = "APELLIDO";
            this.APELLIDO.HeaderText = "APELLIDO";
            this.APELLIDO.Name = "APELLIDO";
            // 
            // NOMBRE
            // 
            this.NOMBRE.DataPropertyName = "NOMBRE";
            this.NOMBRE.HeaderText = "NOMBRE";
            this.NOMBRE.Name = "NOMBRE";
            // 
            // FECHA
            // 
            this.FECHA.DataPropertyName = "FECHA";
            this.FECHA.HeaderText = "FECHA";
            this.FECHA.Name = "FECHA";
            // 
            // AÑOS
            // 
            this.AÑOS.DataPropertyName = "AÑOS";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.AÑOS.DefaultCellStyle = dataGridViewCellStyle1;
            this.AÑOS.HeaderText = "AÑO";
            this.AÑOS.Name = "AÑOS";
            this.AÑOS.Width = 75;
            // 
            // MES
            // 
            this.MES.DataPropertyName = "MES";
            this.MES.HeaderText = "MES";
            this.MES.Name = "MES";
            this.MES.Width = 80;
            // 
            // PERIODO_NOMBRE
            // 
            this.PERIODO_NOMBRE.DataPropertyName = "PERIODO_NOMBRE";
            this.PERIODO_NOMBRE.HeaderText = "PERIODO";
            this.PERIODO_NOMBRE.Name = "PERIODO_NOMBRE";
            this.PERIODO_NOMBRE.ReadOnly = true;
            // 
            // VIATICO
            // 
            this.VIATICO.DataPropertyName = "VIATICO";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.VIATICO.DefaultCellStyle = dataGridViewCellStyle2;
            this.VIATICO.HeaderText = "VIATICO";
            this.VIATICO.Name = "VIATICO";
            this.VIATICO.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VIATICO.Width = 80;
            // 
            // NAFTA
            // 
            this.NAFTA.DataPropertyName = "NAFTA";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.NAFTA.DefaultCellStyle = dataGridViewCellStyle3;
            this.NAFTA.HeaderText = "NAFTA";
            this.NAFTA.Name = "NAFTA";
            this.NAFTA.Width = 80;
            // 
            // PULVERIZADORA
            // 
            this.PULVERIZADORA.DataPropertyName = "PULVERIZADORA";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.PULVERIZADORA.DefaultCellStyle = dataGridViewCellStyle4;
            this.PULVERIZADORA.HeaderText = "PULVERIZADORA";
            this.PULVERIZADORA.Name = "PULVERIZADORA";
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.AutoSize = true;
            this.lblPeriodo.Location = new System.Drawing.Point(844, 203);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Text = "PERIODO";
            // 
            // cboPeriodo
            // 
            this.cboPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriodo.Location = new System.Drawing.Point(925, 200);
            this.cboPeriodo.Name = "cboPeriodo";
            this.cboPeriodo.Size = new System.Drawing.Size(96, 21);
            // 
            // lblAjuste
            // 
            this.lblAjuste.Location = new System.Drawing.Point(844, 234);
            this.lblAjuste.Name = "lblAjuste";
            this.lblAjuste.AutoSize = true;
            this.lblAjuste.Text = "AJUSTE (+/-)";
            // 
            // txtAjuste
            // 
            this.txtAjuste.Location = new System.Drawing.Point(925, 231);
            this.txtAjuste.Name = "txtAjuste";
            this.txtAjuste.Size = new System.Drawing.Size(96, 20);
            // 
            // lblDetalle
            // 
            this.lblDetalle.Location = new System.Drawing.Point(844, 262);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Text = "DETALLE";
            // 
            // txtDetalle
            // 
            this.txtDetalle.Location = new System.Drawing.Point(925, 259);
            this.txtDetalle.Name = "txtDetalle";
            this.txtDetalle.Size = new System.Drawing.Size(96, 20);
            this.txtDetalle.MaxLength = 100;
            // 
            // frmExtras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1033, 359);
            this.Controls.Add(this.txtDetalle);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.txtAjuste);
            this.Controls.Add(this.lblAjuste);
            this.Controls.Add(this.lblPeriodo);
            this.Controls.Add(this.cboPeriodo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtPulverizadora);
            this.Controls.Add(this.cboAños);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtEmpleado);
            this.Controls.Add(this.cboMes);
            this.Controls.Add(this.lblEmpleado);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNafta);
            this.Controls.Add(this.txtViatico);
            this.Controls.Add(this.pan);
            this.Controls.Add(this.dgvExtra);
            this.Name = "frmExtras";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EXTRAS";
            this.Load += new System.EventHandler(this.frnExtras_Load);
            this.pan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExtra)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn PERIODO_NOMBRE;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cboPeriodo;
        private System.Windows.Forms.Panel pan;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.DataGridView dgvExtra;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.TextBox txtViatico;
        private System.Windows.Forms.TextBox txtNafta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.TextBox txtEmpleado;
        private System.Windows.Forms.ComboBox cboMes;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip4;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.ToolTip toolTip3;
        private System.Windows.Forms.ToolTip toolTip6;
        private System.Windows.Forms.ToolTip toolTip5;
        private System.Windows.Forms.ComboBox cboAños;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPulverizadora;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_EXTRAS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_MESES;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_AÑOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_EMPLEADOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn APELLIDO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE;
        private System.Windows.Forms.DataGridViewTextBoxColumn FECHA;
        private System.Windows.Forms.DataGridViewTextBoxColumn AÑOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MES;
        private System.Windows.Forms.DataGridViewTextBoxColumn VIATICO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NAFTA;
        private System.Windows.Forms.DataGridViewTextBoxColumn PULVERIZADORA;
        private System.Windows.Forms.Label lblAjuste;
        private System.Windows.Forms.TextBox txtAjuste;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.TextBox txtDetalle;
    }
}