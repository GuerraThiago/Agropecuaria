namespace Agropecuaria
{
    partial class frmRegistroHoras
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
            this.cboBusquedaAño = new System.Windows.Forms.ComboBox();
            this.lblBusquedaAño = new System.Windows.Forms.Label();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvRegistroHoras = new System.Windows.Forms.DataGridView();
            this.COD_REGISTRO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_AÑOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_EMPLEADOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_CAMPO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_MESES = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FECHA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.APELLIDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAMPO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AÑO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MES = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PRIMER_QUINCENA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.JORNADA_COMPLETA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.HORAS_EXTRAS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtHorasExtra = new System.Windows.Forms.TextBox();
            this.cboMes = new System.Windows.Forms.ComboBox();
            this.cboCampo = new System.Windows.Forms.ComboBox();
            this.rdbPrimera = new System.Windows.Forms.RadioButton();
            this.rdbSegunda = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.rdbMedia = new System.Windows.Forms.RadioButton();
            this.rdbCompleta = new System.Windows.Forms.RadioButton();
            this.gpbJornada = new System.Windows.Forms.GroupBox();
            this.gpbQuincena = new System.Windows.Forms.GroupBox();
            this.pan = new System.Windows.Forms.Panel();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.txtEmpleado = new System.Windows.Forms.TextBox();
            this.lbl = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip3 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip4 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip5 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip6 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip7 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip8 = new System.Windows.Forms.ToolTip(this.components);
            this.cboAños = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gpbBusqueda = new System.Windows.Forms.GroupBox();
            this.cboBusquedaMes = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.toolTip9 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistroHoras)).BeginInit();
            this.gpbJornada.SuspendLayout();
            this.gpbQuincena.SuspendLayout();
            this.pan.SuspendLayout();
            this.gpbBusqueda.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvRegistroHoras
            // 
            this.dgvRegistroHoras.AllowUserToAddRows = false;
            this.dgvRegistroHoras.AllowUserToDeleteRows = false;
            this.dgvRegistroHoras.AllowUserToResizeColumns = false;
            this.dgvRegistroHoras.AllowUserToResizeRows = false;
            this.dgvRegistroHoras.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvRegistroHoras.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvRegistroHoras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegistroHoras.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COD_REGISTRO,
            this.COD_AÑOS,
            this.COD_EMPLEADOS,
            this.COD_CAMPO,
            this.COD_MESES,
            this.FECHA,
            this.NOMBRE,
            this.APELLIDO,
            this.CAMPO,
            this.AÑO,
            this.MES,
            this.PRIMER_QUINCENA,
            this.JORNADA_COMPLETA,
            this.HORAS_EXTRAS});
            this.dgvRegistroHoras.Location = new System.Drawing.Point(27, 12);
            this.dgvRegistroHoras.Name = "dgvRegistroHoras";
            this.dgvRegistroHoras.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRegistroHoras.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRegistroHoras.RowHeadersVisible = false;
            this.dgvRegistroHoras.Size = new System.Drawing.Size(783, 264);
            this.dgvRegistroHoras.TabIndex = 0;
            this.dgvRegistroHoras.SelectionChanged += new System.EventHandler(this.dgvRegistroHoras_SelectionChanged);
            // 
            // COD_REGISTRO
            // 
            this.COD_REGISTRO.DataPropertyName = "COD_REGISTRO";
            this.COD_REGISTRO.HeaderText = "COD_REGISTRO";
            this.COD_REGISTRO.Name = "COD_REGISTRO";
            this.COD_REGISTRO.ReadOnly = true;
            this.COD_REGISTRO.Visible = false;
            this.COD_REGISTRO.Width = 98;
            // 
            // COD_AÑOS
            // 
            this.COD_AÑOS.DataPropertyName = "COD_AÑOS";
            this.COD_AÑOS.HeaderText = "COD_AÑOS";
            this.COD_AÑOS.Name = "COD_AÑOS";
            this.COD_AÑOS.ReadOnly = true;
            this.COD_AÑOS.Visible = false;
            this.COD_AÑOS.Width = 72;
            // 
            // COD_EMPLEADOS
            // 
            this.COD_EMPLEADOS.DataPropertyName = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.HeaderText = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.Name = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.ReadOnly = true;
            this.COD_EMPLEADOS.Visible = false;
            this.COD_EMPLEADOS.Width = 108;
            // 
            // COD_CAMPO
            // 
            this.COD_CAMPO.DataPropertyName = "COD_CAMPO";
            this.COD_CAMPO.HeaderText = "COD_CAMPO";
            this.COD_CAMPO.Name = "COD_CAMPO";
            this.COD_CAMPO.ReadOnly = true;
            this.COD_CAMPO.Visible = false;
            this.COD_CAMPO.Width = 80;
            // 
            // COD_MESES
            // 
            this.COD_MESES.DataPropertyName = "COD_MESES";
            this.COD_MESES.HeaderText = "COD_MESES";
            this.COD_MESES.Name = "COD_MESES";
            this.COD_MESES.ReadOnly = true;
            this.COD_MESES.Visible = false;
            this.COD_MESES.Width = 79;
            // 
            // FECHA
            // 
            this.FECHA.DataPropertyName = "FECHA";
            this.FECHA.HeaderText = "FECHA";
            this.FECHA.Name = "FECHA";
            this.FECHA.ReadOnly = true;
            this.FECHA.Width = 67;
            // 
            // NOMBRE
            // 
            this.NOMBRE.DataPropertyName = "NOMBRE";
            this.NOMBRE.HeaderText = "NOMBRE";
            this.NOMBRE.Name = "NOMBRE";
            this.NOMBRE.ReadOnly = true;
            this.NOMBRE.Width = 79;
            // 
            // APELLIDO
            // 
            this.APELLIDO.DataPropertyName = "APELLIDO";
            this.APELLIDO.HeaderText = "APELLIDO";
            this.APELLIDO.Name = "APELLIDO";
            this.APELLIDO.ReadOnly = true;
            this.APELLIDO.Width = 84;
            // 
            // CAMPO
            // 
            this.CAMPO.DataPropertyName = "NOMBRE_CAMPO";
            this.CAMPO.HeaderText = "CAMPO";
            this.CAMPO.Name = "CAMPO";
            this.CAMPO.ReadOnly = true;
            this.CAMPO.Width = 70;
            // 
            // AÑO
            // 
            this.AÑO.DataPropertyName = "AÑOS";
            this.AÑO.HeaderText = "AÑOS";
            this.AÑO.Name = "AÑO";
            this.AÑO.ReadOnly = true;
            this.AÑO.Width = 62;
            // 
            // MES
            // 
            this.MES.DataPropertyName = "MES";
            this.MES.HeaderText = "MES";
            this.MES.Name = "MES";
            this.MES.ReadOnly = true;
            this.MES.Width = 55;
            // 
            // PRIMER_QUINCENA
            // 
            this.PRIMER_QUINCENA.DataPropertyName = "PRIMER_QUINCENA";
            this.PRIMER_QUINCENA.HeaderText = "PRIMER QUINCENA";
            this.PRIMER_QUINCENA.Name = "PRIMER_QUINCENA";
            this.PRIMER_QUINCENA.ReadOnly = true;
            this.PRIMER_QUINCENA.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.PRIMER_QUINCENA.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.PRIMER_QUINCENA.Width = 122;
            // 
            // JORNADA_COMPLETA
            // 
            this.JORNADA_COMPLETA.DataPropertyName = "JORNADA_COMPLETA";
            this.JORNADA_COMPLETA.HeaderText = "JORNADA COMPLETA";
            this.JORNADA_COMPLETA.Name = "JORNADA_COMPLETA";
            this.JORNADA_COMPLETA.ReadOnly = true;
            this.JORNADA_COMPLETA.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.JORNADA_COMPLETA.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.JORNADA_COMPLETA.Width = 132;
            // 
            // HORAS_EXTRAS
            // 
            this.HORAS_EXTRAS.DataPropertyName = "HORAS_EXTRAS";
            this.HORAS_EXTRAS.HeaderText = "HORAS EXTRAS";
            this.HORAS_EXTRAS.Name = "HORAS_EXTRAS";
            this.HORAS_EXTRAS.ReadOnly = true;
            this.HORAS_EXTRAS.Width = 106;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(865, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "CAMPO";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(867, 260);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "HORAS EXTRA";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(862, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "FECHA";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(867, 121);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "MES";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(21, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "QUINCENA";
            // 
            // txtHorasExtra
            // 
            this.txtHorasExtra.Location = new System.Drawing.Point(970, 257);
            this.txtHorasExtra.Name = "txtHorasExtra";
            this.txtHorasExtra.Size = new System.Drawing.Size(121, 20);
            this.txtHorasExtra.TabIndex = 6;
            // 
            // cboMes
            // 
            this.cboMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMes.FormattingEnabled = true;
            this.cboMes.Location = new System.Drawing.Point(970, 121);
            this.cboMes.Name = "cboMes";
            this.cboMes.Size = new System.Drawing.Size(121, 21);
            this.cboMes.TabIndex = 3;
            // 
            // cboCampo
            // 
            this.cboCampo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCampo.FormattingEnabled = true;
            this.cboCampo.Location = new System.Drawing.Point(968, 66);
            this.cboCampo.Name = "cboCampo";
            this.cboCampo.Size = new System.Drawing.Size(121, 21);
            this.cboCampo.TabIndex = 2;
            // 
            // rdbPrimera
            // 
            this.rdbPrimera.AutoSize = true;
            this.rdbPrimera.Location = new System.Drawing.Point(143, 17);
            this.rdbPrimera.Name = "rdbPrimera";
            this.rdbPrimera.Size = new System.Drawing.Size(60, 17);
            this.rdbPrimera.TabIndex = 0;
            this.rdbPrimera.TabStop = true;
            this.rdbPrimera.Text = "Primera";
            this.rdbPrimera.UseVisualStyleBackColor = true;
            // 
            // rdbSegunda
            // 
            this.rdbSegunda.AutoSize = true;
            this.rdbSegunda.Location = new System.Drawing.Point(238, 17);
            this.rdbSegunda.Name = "rdbSegunda";
            this.rdbSegunda.Size = new System.Drawing.Size(68, 17);
            this.rdbSegunda.TabIndex = 1;
            this.rdbSegunda.TabStop = true;
            this.rdbSegunda.Text = "Segunda";
            this.rdbSegunda.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "JORNADA COMPLETA";
            // 
            // rdbMedia
            // 
            this.rdbMedia.AutoSize = true;
            this.rdbMedia.Location = new System.Drawing.Point(238, 16);
            this.rdbMedia.Name = "rdbMedia";
            this.rdbMedia.Size = new System.Drawing.Size(53, 17);
            this.rdbMedia.TabIndex = 1;
            this.rdbMedia.TabStop = true;
            this.rdbMedia.Text = "media";
            this.rdbMedia.UseVisualStyleBackColor = true;
            // 
            // rdbCompleta
            // 
            this.rdbCompleta.AutoSize = true;
            this.rdbCompleta.Location = new System.Drawing.Point(143, 18);
            this.rdbCompleta.Name = "rdbCompleta";
            this.rdbCompleta.Size = new System.Drawing.Size(69, 17);
            this.rdbCompleta.TabIndex = 0;
            this.rdbCompleta.TabStop = true;
            this.rdbCompleta.Text = "Completa";
            this.rdbCompleta.UseVisualStyleBackColor = true;
            // 
            // gpbJornada
            // 
            this.gpbJornada.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.gpbJornada.Controls.Add(this.label7);
            this.gpbJornada.Controls.Add(this.rdbMedia);
            this.gpbJornada.Controls.Add(this.rdbCompleta);
            this.gpbJornada.Location = new System.Drawing.Point(855, 203);
            this.gpbJornada.Name = "gpbJornada";
            this.gpbJornada.Size = new System.Drawing.Size(321, 41);
            this.gpbJornada.TabIndex = 5;
            this.gpbJornada.TabStop = false;
            // 
            // gpbQuincena
            // 
            this.gpbQuincena.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.gpbQuincena.Controls.Add(this.label6);
            this.gpbQuincena.Controls.Add(this.rdbPrimera);
            this.gpbQuincena.Controls.Add(this.rdbSegunda);
            this.gpbQuincena.Location = new System.Drawing.Point(855, 148);
            this.gpbQuincena.Name = "gpbQuincena";
            this.gpbQuincena.Size = new System.Drawing.Size(321, 40);
            this.gpbQuincena.TabIndex = 4;
            this.gpbQuincena.TabStop = false;
            // 
            // pan
            // 
            this.pan.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pan.Controls.Add(this.btnBuscar);
            this.pan.Controls.Add(this.btnAgregar);
            this.pan.Controls.Add(this.btnSalir);
            this.pan.Controls.Add(this.btnCancelar);
            this.pan.Controls.Add(this.btnAceptar);
            this.pan.Controls.Add(this.btnImprimir);
            this.pan.Controls.Add(this.btnBorrar);
            this.pan.Controls.Add(this.btnModificar);
            this.pan.Controls.Add(this.btnNuevo);
            this.pan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pan.Location = new System.Drawing.Point(0, 295);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(1188, 83);
            this.pan.TabIndex = 7;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Image = global::Agropecuaria.Properties.Resources.find1;
            this.btnBuscar.Location = new System.Drawing.Point(367, 17);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(68, 54);
            this.btnBuscar.TabIndex = 8;
            this.toolTip9.SetToolTip(this.btnBuscar, "Buscar registro");
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click_1);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Image = global::Agropecuaria.Properties.Resources.application_form_add;
            this.btnAgregar.Location = new System.Drawing.Point(110, 17);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(68, 54);
            this.btnAgregar.TabIndex = 7;
            this.btnAgregar.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.toolTip8.SetToolTip(this.btnAgregar, "Agregar Registro");
            this.toolTip1.SetToolTip(this.btnAgregar, "Nuevo Registro");
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Image = global::Agropecuaria.Properties.Resources.Salir1;
            this.btnSalir.Location = new System.Drawing.Point(1043, 17);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(68, 54);
            this.btnSalir.TabIndex = 6;
            this.toolTip7.SetToolTip(this.btnSalir, "Salir");
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::Agropecuaria.Properties.Resources.cancel;
            this.btnCancelar.Location = new System.Drawing.Point(734, 17);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(68, 54);
            this.btnCancelar.TabIndex = 5;
            this.toolTip6.SetToolTip(this.btnCancelar, "Borrar");
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Image = global::Agropecuaria.Properties.Resources.Aceptar;
            this.btnAceptar.Location = new System.Drawing.Point(660, 17);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(68, 54);
            this.btnAceptar.TabIndex = 4;
            this.toolTip5.SetToolTip(this.btnAceptar, "Aceptar");
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.Image = global::Agropecuaria.Properties.Resources.printer;
            this.btnImprimir.Location = new System.Drawing.Point(453, 17);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            this.btnImprimir.Size = new System.Drawing.Size(68, 54);
            this.btnImprimir.TabIndex = 3;
            this.toolTip3.SetToolTip(this.btnImprimir, "Imprimir registro");
            this.btnImprimir.UseVisualStyleBackColor = true;
            // 
            // btnBorrar
            // 
            this.btnBorrar.Image = global::Agropecuaria.Properties.Resources.Borrar;
            this.btnBorrar.Location = new System.Drawing.Point(280, 17);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(68, 54);
            this.btnBorrar.TabIndex = 2;
            this.toolTip4.SetToolTip(this.btnBorrar, "Borrar Registro");
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Image = global::Agropecuaria.Properties.Resources.Editar;
            this.btnModificar.Location = new System.Drawing.Point(195, 17);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(68, 54);
            this.btnModificar.TabIndex = 1;
            this.toolTip2.SetToolTip(this.btnModificar, "Modificar registro");
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Image = global::Agropecuaria.Properties.Resources.Agregar;
            this.btnNuevo.Location = new System.Drawing.Point(27, 17);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(68, 54);
            this.btnNuevo.TabIndex = 0;
            this.btnNuevo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.toolTip1.SetToolTip(this.btnNuevo, "Nuevo Registro");
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(968, 13);
            this.dtpFecha.MaxDate = new System.DateTime(3000, 12, 31, 0, 0, 0, 0);
            this.dtpFecha.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);
            this.dtpFecha.Size = new System.Drawing.Size(121, 20);
            this.dtpFecha.TabIndex = 0;
            // 
            // txtEmpleado
            // 
            this.txtEmpleado.Enabled = false;
            this.txtEmpleado.Location = new System.Drawing.Point(968, 39);
            this.txtEmpleado.Name = "txtEmpleado";
            this.txtEmpleado.ReadOnly = true;
            this.txtEmpleado.Size = new System.Drawing.Size(121, 20);
            this.txtEmpleado.TabIndex = 1;
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(862, 43);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(66, 13);
            this.lbl.TabIndex = 24;
            this.lbl.Text = "EMPLEADO";
            // 
            // cboAños
            // 
            this.cboAños.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAños.FormattingEnabled = true;
            this.cboAños.Location = new System.Drawing.Point(970, 93);
            this.cboAños.Name = "cboAños";
            this.cboAños.Size = new System.Drawing.Size(121, 21);
            this.cboAños.TabIndex = 25;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(867, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 26;
            this.label1.Text = "AÑO";
            // 
            // gpbBusqueda
            // 
            this.gpbBusqueda.Controls.Add(this.cboBusquedaAño);
            this.gpbBusqueda.Controls.Add(this.lblBusquedaAño);
            this.gpbBusqueda.Controls.Add(this.cboBusquedaMes);
            this.gpbBusqueda.Controls.Add(this.label8);
            this.gpbBusqueda.Location = new System.Drawing.Point(133, 233);
            this.gpbBusqueda.Name = "gpbBusqueda";
            this.gpbBusqueda.Size = new System.Drawing.Size(430, 56);
            this.gpbBusqueda.TabIndex = 27;
            this.gpbBusqueda.TabStop = false;
            this.gpbBusqueda.Text = "BUSQUEDA";
            // 
            // cboBusquedaMes
            // 
            this.cboBusquedaMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBusquedaMes.FormattingEnabled = true;
            this.cboBusquedaMes.Location = new System.Drawing.Point(101, 22);
            this.cboBusquedaMes.Name = "cboBusquedaMes";
            this.cboBusquedaMes.Size = new System.Drawing.Size(121, 21);
            this.cboBusquedaMes.TabIndex = 28;
            this.cboBusquedaMes.SelectedValueChanged += new System.EventHandler(this.cboBusquedaMes_SelectedValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(31, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 13);
            this.label8.TabIndex = 29;
            this.label8.Text = "MES";
            // 
            // lblBusquedaAño
            // 
            this.lblBusquedaAño.Location = new System.Drawing.Point(240, 25);
            this.lblBusquedaAño.Name = "lblBusquedaAño";
            this.lblBusquedaAño.AutoSize = true;
            this.lblBusquedaAño.Text = "AÑO";
            // 
            // cboBusquedaAño
            // 
            this.cboBusquedaAño.Location = new System.Drawing.Point(285, 22);
            this.cboBusquedaAño.Name = "cboBusquedaAño";
            this.cboBusquedaAño.Size = new System.Drawing.Size(121, 21);
            this.cboBusquedaAño.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBusquedaAño.FormattingEnabled = true;
            this.cboBusquedaAño.SelectedValueChanged += new System.EventHandler(this.cboBusquedaMes_SelectedValueChanged);
            // 
            // frmRegistroHoras
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1188, 378);
            this.Controls.Add(this.gpbBusqueda);
            this.Controls.Add(this.cboAños);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEmpleado);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.pan);
            this.Controls.Add(this.gpbQuincena);
            this.Controls.Add(this.gpbJornada);
            this.Controls.Add(this.cboCampo);
            this.Controls.Add(this.cboMes);
            this.Controls.Add(this.txtHorasExtra);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvRegistroHoras);
            this.Name = "frmRegistroHoras";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "REGISTRO HORA";
            this.Load += new System.EventHandler(this.frmRegistroHoras_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistroHoras)).EndInit();
            this.gpbJornada.ResumeLayout(false);
            this.gpbJornada.PerformLayout();
            this.gpbQuincena.ResumeLayout(false);
            this.gpbQuincena.PerformLayout();
            this.pan.ResumeLayout(false);
            this.gpbBusqueda.ResumeLayout(false);
            this.gpbBusqueda.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvRegistroHoras;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtHorasExtra;
        private System.Windows.Forms.ComboBox cboMes;
        private System.Windows.Forms.ComboBox cboCampo;
        private System.Windows.Forms.RadioButton rdbPrimera;
        private System.Windows.Forms.RadioButton rdbSegunda;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton rdbMedia;
        private System.Windows.Forms.RadioButton rdbCompleta;
        private System.Windows.Forms.GroupBox gpbJornada;
        private System.Windows.Forms.GroupBox gpbQuincena;
        private System.Windows.Forms.Panel pan;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.TextBox txtEmpleado;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.ToolTip toolTip3;
        private System.Windows.Forms.ToolTip toolTip4;
        private System.Windows.Forms.ToolTip toolTip5;
        private System.Windows.Forms.ToolTip toolTip6;
        private System.Windows.Forms.ToolTip toolTip7;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ToolTip toolTip8;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_REGISTRO;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_AÑOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_EMPLEADOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_CAMPO;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_MESES;
        private System.Windows.Forms.DataGridViewTextBoxColumn FECHA;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE;
        private System.Windows.Forms.DataGridViewTextBoxColumn APELLIDO;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAMPO;
        private System.Windows.Forms.DataGridViewTextBoxColumn AÑO;
        private System.Windows.Forms.DataGridViewTextBoxColumn MES;
        private System.Windows.Forms.DataGridViewCheckBoxColumn PRIMER_QUINCENA;
        private System.Windows.Forms.DataGridViewCheckBoxColumn JORNADA_COMPLETA;
        private System.Windows.Forms.DataGridViewTextBoxColumn HORAS_EXTRAS;
        private System.Windows.Forms.ComboBox cboAños;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.GroupBox gpbBusqueda;
        private System.Windows.Forms.ComboBox cboBusquedaMes;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ToolTip toolTip9;
        private System.Windows.Forms.Label lblBusquedaAño;
        private System.Windows.Forms.ComboBox cboBusquedaAño;
    }
}