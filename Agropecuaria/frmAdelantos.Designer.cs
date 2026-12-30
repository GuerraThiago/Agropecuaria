namespace Agropecuaria
{
    partial class frmAdelantos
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
            this.nudCuotas = new System.Windows.Forms.NumericUpDown();
            this.lblCuotas = new System.Windows.Forms.Label();
            this.dgvDescuentos = new System.Windows.Forms.DataGridView();
            this.COD_MESES = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_AÑOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_EMPLEADOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_DESCUENTOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FECHA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.APELLIDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AÑOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MES = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PERIODO_NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ADELANTOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PRESTAMOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TRANSFERENCIA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPrestamo = new System.Windows.Forms.TextBox();
            this.txtAdelantos = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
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
            this.cboMes = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTransferencia = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip3 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip4 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip5 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip6 = new System.Windows.Forms.ToolTip(this.components);
            this.cboAños = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDescuentos)).BeginInit();
            this.pan.SuspendLayout();
            this.lblPeriodo = new System.Windows.Forms.Label();
            this.cboPeriodo = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // dgvDescuentos
            // 
            this.dgvDescuentos.AllowUserToAddRows = false;
            this.dgvDescuentos.AllowUserToDeleteRows = false;
            this.dgvDescuentos.AllowUserToResizeColumns = false;
            this.dgvDescuentos.AllowUserToResizeRows = false;
            this.dgvDescuentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDescuentos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COD_MESES,
            this.COD_AÑOS,
            this.COD_EMPLEADOS,
            this.COD_DESCUENTOS,
            this.FECHA,
            this.APELLIDO,
            this.NOMBRE,
            this.AÑOS,
            this.MES,
            this.PERIODO_NOMBRE,
            this.ADELANTOS,
            this.PRESTAMOS,
            this.TRANSFERENCIA});
            this.dgvDescuentos.Location = new System.Drawing.Point(12, 12);
            this.dgvDescuentos.Name = "dgvDescuentos";
            this.dgvDescuentos.ReadOnly = true;
            this.dgvDescuentos.RowHeadersVisible = false;
            this.dgvDescuentos.Size = new System.Drawing.Size(746, 246);
            this.dgvDescuentos.TabIndex = 0;
            this.dgvDescuentos.SelectionChanged += new System.EventHandler(this.dgvDescuentos_SelectionChanged);
            // 
            // COD_MESES
            // 
            this.COD_MESES.DataPropertyName = "COD_MESES";
            this.COD_MESES.HeaderText = "COD_MESES";
            this.COD_MESES.Name = "COD_MESES";
            this.COD_MESES.ReadOnly = true;
            this.COD_MESES.Visible = false;
            // 
            // COD_AÑOS
            // 
            this.COD_AÑOS.DataPropertyName = "COD_AÑOS";
            this.COD_AÑOS.HeaderText = "COD_AÑOS";
            this.COD_AÑOS.Name = "COD_AÑOS";
            this.COD_AÑOS.ReadOnly = true;
            this.COD_AÑOS.Visible = false;
            // 
            // COD_EMPLEADOS
            // 
            this.COD_EMPLEADOS.DataPropertyName = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.HeaderText = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.Name = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.ReadOnly = true;
            this.COD_EMPLEADOS.Visible = false;
            // 
            // COD_DESCUENTOS
            // 
            this.COD_DESCUENTOS.DataPropertyName = "COD_DESCUENTOS";
            this.COD_DESCUENTOS.HeaderText = "COD_DESCUENTOS";
            this.COD_DESCUENTOS.Name = "COD_DESCUENTOS";
            this.COD_DESCUENTOS.ReadOnly = true;
            this.COD_DESCUENTOS.Visible = false;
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
            // AÑOS
            // 
            this.AÑOS.DataPropertyName = "AÑOS";
            this.AÑOS.HeaderText = "AÑO";
            this.AÑOS.Name = "AÑOS";
            this.AÑOS.ReadOnly = true;
            // 
            // MES
            // 
            this.MES.DataPropertyName = "MES";
            this.MES.HeaderText = "MES";
            this.MES.Name = "MES";
            this.MES.ReadOnly = true;
            this.MES.Width = 80;
            // 
            // PERIODO_NOMBRE
            // 
            this.PERIODO_NOMBRE.DataPropertyName = "PERIODO_NOMBRE";
            this.PERIODO_NOMBRE.HeaderText = "PERIODO";
            this.PERIODO_NOMBRE.Name = "PERIODO_NOMBRE";
            this.PERIODO_NOMBRE.ReadOnly = true;
            // 
            // ADELANTOS
            // 
            this.ADELANTOS.DataPropertyName = "ADELANTOS";
            this.ADELANTOS.HeaderText = "ADELANTOS";
            this.ADELANTOS.Name = "ADELANTOS";
            this.ADELANTOS.ReadOnly = true;
            this.ADELANTOS.Width = 90;
            // 
            // PRESTAMOS
            // 
            this.PRESTAMOS.DataPropertyName = "PRESTAMOS";
            this.PRESTAMOS.HeaderText = "PRESTAMO";
            this.PRESTAMOS.Name = "PRESTAMOS";
            this.PRESTAMOS.ReadOnly = true;
            this.PRESTAMOS.Width = 90;
            // 
            // TRANSFERENCIA
            // 
            this.TRANSFERENCIA.DataPropertyName = "TRANSFERENCIA";
            this.TRANSFERENCIA.HeaderText = "TRANSFERENCIA";
            this.TRANSFERENCIA.Name = "TRANSFERENCIA";
            this.TRANSFERENCIA.ReadOnly = true;
            this.TRANSFERENCIA.Width = 110;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(788, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "PRESTAMO";
            // 
            // txtPrestamo
            // 
            this.txtPrestamo.Location = new System.Drawing.Point(869, 121);
            this.txtPrestamo.Name = "txtPrestamo";
            this.txtPrestamo.Size = new System.Drawing.Size(100, 20);
            this.txtPrestamo.TabIndex = 1;
            // 
            // txtAdelantos
            // 
            this.txtAdelantos.Location = new System.Drawing.Point(869, 147);
            this.txtAdelantos.Name = "txtAdelantos";
            this.txtAdelantos.Size = new System.Drawing.Size(100, 20);
            this.txtAdelantos.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(788, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "ADELANTOS";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(868, 17);
            this.dtpFecha.MaxDate = new System.DateTime(3000, 12, 31, 0, 0, 0, 0);
            this.dtpFecha.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);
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
            this.pan.Location = new System.Drawing.Point(0, 277);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(987, 61);
            this.pan.TabIndex = 6;
            this.pan.Paint += new System.Windows.Forms.PaintEventHandler(this.pan_Paint);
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
            // cboMes
            // 
            this.cboMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMes.FormattingEnabled = true;
            this.cboMes.Location = new System.Drawing.Point(869, 94);
            this.cboMes.Name = "cboMes";
            this.cboMes.SelectionChangeCommitted += new System.EventHandler(this.cboMesAño_SelectionChangeCommitted);
            this.cboMes.Size = new System.Drawing.Size(100, 21);
            this.cboMes.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(788, 97);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 42;
            this.label5.Text = "MES";
            // 
            // txtTransferencia
            // 
            this.txtTransferencia.Location = new System.Drawing.Point(869, 173);
            this.txtTransferencia.Name = "txtTransferencia";
            this.txtTransferencia.Size = new System.Drawing.Size(100, 20);
            this.txtTransferencia.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(766, 176);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 13);
            this.label3.TabIndex = 44;
            this.label3.Text = "TRANSFERENCIA";
            // 
            // cboAños
            // 
            this.cboAños.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAños.FormattingEnabled = true;
            this.cboAños.Location = new System.Drawing.Point(868, 67);
            this.cboAños.Name = "cboAños";
            this.cboAños.SelectionChangeCommitted += new System.EventHandler(this.cboMesAño_SelectionChangeCommitted);
            this.cboAños.Size = new System.Drawing.Size(100, 21);
            this.cboAños.TabIndex = 45;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(787, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 13);
            this.label6.TabIndex = 46;
            this.label6.Text = "AÑOS";
            // 
            // lblPeriodo
            // 
            this.lblPeriodo.AutoSize = true;
            this.lblPeriodo.Location = new System.Drawing.Point(788, 202);
            this.lblPeriodo.Name = "lblPeriodo";
            this.lblPeriodo.Text = "PERIODO";
            // 
            // cboPeriodo
            // 
            this.cboPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriodo.Location = new System.Drawing.Point(869, 199);
            this.cboPeriodo.Name = "cboPeriodo";
            this.cboPeriodo.Size = new System.Drawing.Size(100, 21);
            // 
            // lblCuotas
            // 
            this.lblCuotas.Location = new System.Drawing.Point(788, 230);
            this.lblCuotas.Name = "lblCuotas";
            this.lblCuotas.AutoSize = true;
            this.lblCuotas.Text = "CUOTAS";
            // 
            // nudCuotas
            // 
            this.nudCuotas.Location = new System.Drawing.Point(869, 227);
            this.nudCuotas.Name = "nudCuotas";
            this.nudCuotas.Size = new System.Drawing.Size(100, 20);
            this.nudCuotas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCuotas.Maximum = new decimal(new int[] { 48, 0, 0, 0 });
            this.nudCuotas.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // frmAdelantos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(987, 338);
            this.Controls.Add(this.nudCuotas);
            this.Controls.Add(this.lblCuotas);
            this.Controls.Add(this.lblPeriodo);
            this.Controls.Add(this.cboPeriodo);
            this.Controls.Add(this.cboAños);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtTransferencia);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboMes);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pan);
            this.Controls.Add(this.txtEmpleado);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtAdelantos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtPrestamo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvDescuentos);
            this.Name = "frmAdelantos";
            this.Text = "ADELANTOS";
            this.Load += new System.EventHandler(this.frmAdelantos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDescuentos)).EndInit();
            this.pan.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn PERIODO_NOMBRE;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.ComboBox cboPeriodo;
        private System.Windows.Forms.DataGridView dgvDescuentos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPrestamo;
        private System.Windows.Forms.TextBox txtAdelantos;
        private System.Windows.Forms.Label label2;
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
        private System.Windows.Forms.ComboBox cboMes;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTransferencia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.ToolTip toolTip3;
        private System.Windows.Forms.ToolTip toolTip4;
        private System.Windows.Forms.ToolTip toolTip6;
        private System.Windows.Forms.ToolTip toolTip5;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_MESES;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_AÑOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_EMPLEADOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_DESCUENTOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn FECHA;
        private System.Windows.Forms.DataGridViewTextBoxColumn APELLIDO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE;
        private System.Windows.Forms.DataGridViewTextBoxColumn AÑOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn MES;
        private System.Windows.Forms.DataGridViewTextBoxColumn ADELANTOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn PRESTAMOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn TRANSFERENCIA;
        private System.Windows.Forms.ComboBox cboAños;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblCuotas;
        private System.Windows.Forms.NumericUpDown nudCuotas;
    }
}