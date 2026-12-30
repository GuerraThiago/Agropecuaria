namespace Agropecuaria
{
    partial class frmEmpleados
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.chkInactivos = new System.Windows.Forms.CheckBox();
            this.dtpBaja = new System.Windows.Forms.DateTimePicker();
            this.lblBaja = new System.Windows.Forms.Label();
            this.dtpIngreso = new System.Windows.Forms.DateTimePicker();
            this.lblIngreso = new System.Windows.Forms.Label();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.pan = new System.Windows.Forms.Panel();
            this.btnAdelantos = new System.Windows.Forms.Button();
            this.btnAusencias = new System.Windows.Forms.Button();
            this.btnExtras = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblPuesto = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.gpbBusqueda = new System.Windows.Forms.GroupBox();
            this.lblApellido_Busqueda = new System.Windows.Forms.Label();
            this.txtApellido_Busqueda = new System.Windows.Forms.TextBox();
            this.cboPuesto = new System.Windows.Forms.ComboBox();
            this.txtLegajo = new System.Windows.Forms.TextBox();
            this.lblLegajo = new System.Windows.Forms.Label();
            this.lblDni = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblCampo = new System.Windows.Forms.Label();
            this.cboCampo = new System.Windows.Forms.ComboBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip3 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip4 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip5 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip7 = new System.Windows.Forms.ToolTip(this.components);
            this.toolTip8 = new System.Windows.Forms.ToolTip(this.components);
            this.COD_EMPLEADOS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_PUESTO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_INTERMEDIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COD_CAMPO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.APELLIDO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TELEFONO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DNI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LEGAJO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DIRECCION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UBICACION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE_CAMPO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FORMA_COBRO_NOMBRE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOMBRE_PUESTO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            this.pan.SuspendLayout();
            this.gpbBusqueda.SuspendLayout();
            this.lblFormaCobro = new System.Windows.Forms.Label();
            this.cboFormaCobro = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // dgvEmpleados
            // 
            this.dgvEmpleados.AllowUserToAddRows = false;
            this.dgvEmpleados.AllowUserToDeleteRows = false;
            this.dgvEmpleados.AllowUserToResizeColumns = false;
            this.dgvEmpleados.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvEmpleados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEmpleados.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.dgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpleados.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COD_EMPLEADOS,
            this.COD_PUESTO,
            this.COD_INTERMEDIO,
            this.COD_CAMPO,
            this.NOMBRE,
            this.APELLIDO,
            this.TELEFONO,
            this.DNI,
            this.LEGAJO,
            this.DIRECCION,
            this.UBICACION,
            this.NOMBRE_CAMPO,
            this.FORMA_COBRO_NOMBRE,
            this.NOMBRE_PUESTO});
            this.dgvEmpleados.GridColor = System.Drawing.Color.LemonChiffon;
            this.dgvEmpleados.Location = new System.Drawing.Point(12, 24);
            this.dgvEmpleados.Name = "dgvEmpleados";
            this.dgvEmpleados.ReadOnly = true;
            this.dgvEmpleados.RowHeadersVisible = false;
            this.dgvEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpleados.Size = new System.Drawing.Size(795, 223);
            this.dgvEmpleados.TabIndex = 0;
            this.dgvEmpleados.SelectionChanged += new System.EventHandler(this.dgvEmpleados_SelectionChanged);
            // 
            // pan
            // 
            this.pan.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.pan.Controls.Add(this.btnAdelantos);
            this.pan.Controls.Add(this.btnAusencias);
            this.pan.Controls.Add(this.btnExtras);
            this.pan.Controls.Add(this.btnSalir);
            this.pan.Controls.Add(this.btnCancelar);
            this.pan.Controls.Add(this.btnAceptar);
            this.pan.Controls.Add(this.btnRegistrar);
            this.pan.Controls.Add(this.btnBuscar);
            this.pan.Controls.Add(this.btnBorrar);
            this.pan.Controls.Add(this.btnModificar);
            this.pan.Controls.Add(this.btnNuevo);
            this.pan.Location = new System.Drawing.Point(0, 416);
            this.pan.Name = "pan";
            this.pan.Size = new System.Drawing.Size(1202, 66);
            this.pan.TabIndex = 0;
            // 
            // btnAdelantos
            // 
            this.btnAdelantos.Location = new System.Drawing.Point(512, 15);
            this.btnAdelantos.Name = "btnAdelantos";
            this.btnAdelantos.Size = new System.Drawing.Size(82, 41);
            this.btnAdelantos.TabIndex = 9;
            this.btnAdelantos.Text = "ADELANTO";
            this.toolTip4.SetToolTip(this.btnAdelantos, "Adelantos");
            this.btnAdelantos.UseVisualStyleBackColor = true;
            this.btnAdelantos.Click += new System.EventHandler(this.btnAdelantos_Click);
            // 
            // btnAusencias
            // 
            this.btnAusencias.Location = new System.Drawing.Point(600, 15);
            this.btnAusencias.Name = "btnAusencias";
            this.btnAusencias.Size = new System.Drawing.Size(82, 41);
            this.btnAusencias.TabIndex = 10;
            this.btnAusencias.Text = "FALTAS";
            this.toolTip4.SetToolTip(this.btnAusencias, "Faltas");
            this.btnAusencias.UseVisualStyleBackColor = true;
            this.btnAusencias.Click += new System.EventHandler(this.btnAusencias_Click);
            // 
            // btnExtras
            // 
            this.btnExtras.Location = new System.Drawing.Point(424, 14);
            this.btnExtras.Name = "btnExtras";
            this.btnExtras.Size = new System.Drawing.Size(82, 41);
            this.btnExtras.TabIndex = 8;
            this.btnExtras.Text = "EXTRAS";
            this.btnExtras.UseVisualStyleBackColor = true;
            this.btnExtras.Click += new System.EventHandler(this.btnExtras_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Image = global::Agropecuaria.Properties.Resources.Salir;
            this.btnSalir.Location = new System.Drawing.Point(1092, 16);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 39);
            this.btnSalir.TabIndex = 7;
            this.toolTip1.SetToolTip(this.btnSalir, "Salir");
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::Agropecuaria.Properties.Resources.cancel;
            this.btnCancelar.Location = new System.Drawing.Point(813, 15);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 40);
            this.btnCancelar.TabIndex = 6;
            this.toolTip2.SetToolTip(this.btnCancelar, "Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Image = global::Agropecuaria.Properties.Resources.Aceptar;
            this.btnAceptar.Location = new System.Drawing.Point(732, 15);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(75, 40);
            this.btnAceptar.TabIndex = 5;
            this.toolTip3.SetToolTip(this.btnAceptar, "Aceptar");
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(336, 14);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(82, 41);
            this.btnRegistrar.TabIndex = 4;
            this.btnRegistrar.Text = "REGISTRAR";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Image = global::Agropecuaria.Properties.Resources.find;
            this.btnBuscar.Location = new System.Drawing.Point(255, 14);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 41);
            this.btnBuscar.TabIndex = 3;
            this.toolTip8.SetToolTip(this.btnBuscar, "Busacar");
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnBorrar
            // 
            this.btnBorrar.Image = global::Agropecuaria.Properties.Resources.Borrar;
            this.btnBorrar.Location = new System.Drawing.Point(174, 14);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(75, 41);
            this.btnBorrar.TabIndex = 2;
            this.toolTip7.SetToolTip(this.btnBorrar, "Borrar");
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Image = global::Agropecuaria.Properties.Resources.Editar;
            this.btnModificar.Location = new System.Drawing.Point(93, 14);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(75, 41);
            this.btnModificar.TabIndex = 1;
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Image = global::Agropecuaria.Properties.Resources.Agregar;
            this.btnNuevo.Location = new System.Drawing.Point(12, 14);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(75, 41);
            this.btnNuevo.TabIndex = 0;
            this.toolTip5.SetToolTip(this.btnNuevo, "Nuevo");
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(949, 61);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(54, 13);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "NOMBRE";
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new System.Drawing.Point(944, 87);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(59, 13);
            this.lblApellido.TabIndex = 3;
            this.lblApellido.Text = "APELLIDO";
            // 
            // lblPuesto
            // 
            this.lblPuesto.AutoSize = true;
            this.lblPuesto.Location = new System.Drawing.Point(952, 217);
            this.lblPuesto.Name = "lblPuesto";
            this.lblPuesto.Size = new System.Drawing.Size(51, 13);
            this.lblPuesto.TabIndex = 4;
            this.lblPuesto.Text = "PUESTO";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(1016, 58);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(121, 20);
            this.txtNombre.TabIndex = 1;
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(1016, 84);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(121, 20);
            this.txtApellido.TabIndex = 2;
            // 
            // gpbBusqueda
            // 
            this.gpbBusqueda.BackColor = System.Drawing.SystemColors.ControlDark;
            this.gpbBusqueda.Controls.Add(this.lblApellido_Busqueda);
            this.gpbBusqueda.Controls.Add(this.txtApellido_Busqueda);
            this.gpbBusqueda.Location = new System.Drawing.Point(12, 283);
            this.gpbBusqueda.Name = "gpbBusqueda";
            this.gpbBusqueda.Size = new System.Drawing.Size(457, 114);
            this.gpbBusqueda.TabIndex = 10;
            this.gpbBusqueda.TabStop = false;
            this.gpbBusqueda.Text = "BUSQUEDA";
            // 
            // lblApellido_Busqueda
            // 
            this.lblApellido_Busqueda.AutoSize = true;
            this.lblApellido_Busqueda.Location = new System.Drawing.Point(47, 54);
            this.lblApellido_Busqueda.Name = "lblApellido_Busqueda";
            this.lblApellido_Busqueda.Size = new System.Drawing.Size(59, 13);
            this.lblApellido_Busqueda.TabIndex = 1;
            this.lblApellido_Busqueda.Text = "APELLIDO";
            // 
            // txtApellido_Busqueda
            // 
            this.txtApellido_Busqueda.Location = new System.Drawing.Point(112, 51);
            this.txtApellido_Busqueda.Name = "txtApellido_Busqueda";
            this.txtApellido_Busqueda.Size = new System.Drawing.Size(100, 20);
            this.txtApellido_Busqueda.TabIndex = 0;
            this.txtApellido_Busqueda.TextChanged += new System.EventHandler(this.txtApellido_busqueda_TextChanged);
            // 
            // cboPuesto
            // 
            this.cboPuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPuesto.FormattingEnabled = true;
            this.cboPuesto.Location = new System.Drawing.Point(1016, 214);
            this.cboPuesto.Name = "cboPuesto";
            this.cboPuesto.Size = new System.Drawing.Size(121, 21);
            this.cboPuesto.TabIndex = 7;
            // 
            // txtLegajo
            // 
            this.txtLegajo.Location = new System.Drawing.Point(1016, 162);
            this.txtLegajo.Name = "txtLegajo";
            this.txtLegajo.Size = new System.Drawing.Size(121, 20);
            this.txtLegajo.TabIndex = 5;
            // 
            // lblLegajo
            // 
            this.lblLegajo.AutoSize = true;
            this.lblLegajo.Location = new System.Drawing.Point(955, 165);
            this.lblLegajo.Name = "lblLegajo";
            this.lblLegajo.Size = new System.Drawing.Size(48, 13);
            this.lblLegajo.TabIndex = 14;
            this.lblLegajo.Text = "LEGAJO";
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Location = new System.Drawing.Point(968, 139);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(32, 13);
            this.lblDni.TabIndex = 15;
            this.lblDni.Text = "D.N.I";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(939, 113);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(64, 13);
            this.lblTelefono.TabIndex = 16;
            this.lblTelefono.Text = "TELEFONO";
            this.lblTelefono.Click += new System.EventHandler(this.lblTelefono_Click);
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location = new System.Drawing.Point(937, 191);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(66, 13);
            this.lblDireccion.TabIndex = 17;
            this.lblDireccion.Text = "DIRECCION";
            // 
            // txtDni
            // 
            this.txtDni.Location = new System.Drawing.Point(1016, 136);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(121, 20);
            this.txtDni.TabIndex = 4;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(1016, 110);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(121, 20);
            this.txtTelefono.TabIndex = 3;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(1016, 188);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(121, 20);
            this.txtDireccion.TabIndex = 6;
            // 
            // lblCampo
            // 
            this.lblCampo.AutoSize = true;
            this.lblCampo.Location = new System.Drawing.Point(955, 243);
            this.lblCampo.Name = "lblCampo";
            this.lblCampo.Size = new System.Drawing.Size(45, 13);
            this.lblCampo.TabIndex = 21;
            this.lblCampo.Text = "CAMPO";
            // 
            // cboCampo
            // 
            this.cboCampo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCampo.FormattingEnabled = true;
            this.cboCampo.Location = new System.Drawing.Point(1016, 240);
            this.cboCampo.Name = "cboCampo";
            this.cboCampo.Size = new System.Drawing.Size(121, 21);
            this.cboCampo.TabIndex = 8;
            // 
            // COD_EMPLEADOS
            // 
            this.COD_EMPLEADOS.DataPropertyName = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.HeaderText = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.Name = "COD_EMPLEADOS";
            this.COD_EMPLEADOS.ReadOnly = true;
            this.COD_EMPLEADOS.Visible = false;
            // 
            // 
            // 
            // COD_PUESTO
            // 
            this.COD_PUESTO.DataPropertyName = "COD_PUESTO";
            this.COD_PUESTO.HeaderText = "COD_PUESTO";
            this.COD_PUESTO.Name = "COD_PUESTO";
            this.COD_PUESTO.ReadOnly = true;
            this.COD_PUESTO.Visible = false;
            // 
            // COD_INTERMEDIO
            // 
            this.COD_INTERMEDIO.DataPropertyName = "COD_INTERMEDIO";
            this.COD_INTERMEDIO.HeaderText = "COD_INTERMEDIO";
            this.COD_INTERMEDIO.Name = "COD_INTERMEDIO";
            this.COD_INTERMEDIO.ReadOnly = true;
            this.COD_INTERMEDIO.Visible = false;
            // 
            // COD_CAMPO
            // 
            this.COD_CAMPO.DataPropertyName = "COD_CAMPO";
            this.COD_CAMPO.HeaderText = "COD_CAMPO";
            this.COD_CAMPO.Name = "COD_CAMPO";
            this.COD_CAMPO.ReadOnly = true;
            this.COD_CAMPO.Visible = false;
            // 
            // NOMBRE
            // 
            this.NOMBRE.DataPropertyName = "NOMBRE";
            this.NOMBRE.HeaderText = "NOMBRE";
            this.NOMBRE.Name = "NOMBRE";
            this.NOMBRE.ReadOnly = true;
            // 
            // APELLIDO
            // 
            this.APELLIDO.DataPropertyName = "APELLIDO";
            this.APELLIDO.HeaderText = "APELLIDO";
            this.APELLIDO.Name = "APELLIDO";
            this.APELLIDO.ReadOnly = true;
            // 
            // TELEFONO
            // 
            this.TELEFONO.DataPropertyName = "TELEFONO";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.TELEFONO.DefaultCellStyle = dataGridViewCellStyle2;
            this.TELEFONO.HeaderText = "TELEFONO";
            this.TELEFONO.Name = "TELEFONO";
            this.TELEFONO.ReadOnly = true;
            // 
            // DNI
            // 
            this.DNI.DataPropertyName = "DNI";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.DNI.DefaultCellStyle = dataGridViewCellStyle3;
            this.DNI.HeaderText = "DNI";
            this.DNI.Name = "DNI";
            this.DNI.ReadOnly = true;
            // 
            // LEGAJO
            // 
            this.LEGAJO.DataPropertyName = "LEGAJO";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.LEGAJO.DefaultCellStyle = dataGridViewCellStyle4;
            this.LEGAJO.HeaderText = "LEGAJO";
            this.LEGAJO.Name = "LEGAJO";
            this.LEGAJO.ReadOnly = true;
            // 
            // DIRECCION
            // 
            this.DIRECCION.DataPropertyName = "DIRECCION";
            this.DIRECCION.HeaderText = "DIRECCION";
            this.DIRECCION.Name = "DIRECCION";
            this.DIRECCION.ReadOnly = true;
            // 
            // UBICACION
            // 
            this.UBICACION.DataPropertyName = "UBICACION";
            this.UBICACION.HeaderText = "UBICACION";
            this.UBICACION.Name = "UBICACION";
            this.UBICACION.ReadOnly = true;
            this.UBICACION.Visible = false;
            // 
            // NOMBRE_CAMPO
            // 
            this.NOMBRE_CAMPO.DataPropertyName = "NOMBRE_CAMPO";
            this.NOMBRE_CAMPO.HeaderText = "CAMPO";
            this.NOMBRE_CAMPO.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.NOMBRE_CAMPO.Name = "NOMBRE_CAMPO";
            this.NOMBRE_CAMPO.ReadOnly = true;
            // 
            // FORMA_COBRO_NOMBRE
            // 
            this.FORMA_COBRO_NOMBRE.DataPropertyName = "FORMA_COBRO_NOMBRE";
            this.FORMA_COBRO_NOMBRE.HeaderText = "COBRO";
            this.FORMA_COBRO_NOMBRE.Name = "FORMA_COBRO_NOMBRE";
            this.FORMA_COBRO_NOMBRE.ReadOnly = true;
            // 
            // NOMBRE_PUESTO
            // 
            this.NOMBRE_PUESTO.DataPropertyName = "NOMBRE_PUESTO";
            this.NOMBRE_PUESTO.HeaderText = "PUESTO";
            this.NOMBRE_PUESTO.Name = "NOMBRE_PUESTO";
            this.NOMBRE_PUESTO.ReadOnly = true;
            // 
            // lblFormaCobro
            // 
            this.lblFormaCobro.AutoSize = true;
            this.lblFormaCobro.Location = new System.Drawing.Point(955, 269);
            this.lblFormaCobro.Name = "lblFormaCobro";
            this.lblFormaCobro.Text = "COBRO";
            // 
            // cboFormaCobro
            // 
            this.cboFormaCobro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFormaCobro.Location = new System.Drawing.Point(1016, 266);
            this.cboFormaCobro.Name = "cboFormaCobro";
            this.cboFormaCobro.Size = new System.Drawing.Size(121, 21);
            // 
            // lblIngreso
            // 
            this.lblIngreso.Location = new System.Drawing.Point(950, 295);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.AutoSize = true;
            this.lblIngreso.Text = "INGRESO";
            // 
            // dtpIngreso
            // 
            this.dtpIngreso.Location = new System.Drawing.Point(1016, 292);
            this.dtpIngreso.Name = "dtpIngreso";
            this.dtpIngreso.Size = new System.Drawing.Size(121, 20);
            this.dtpIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // lblBaja
            // 
            this.lblBaja.Location = new System.Drawing.Point(967, 321);
            this.lblBaja.Name = "lblBaja";
            this.lblBaja.AutoSize = true;
            this.lblBaja.Text = "BAJA";
            // 
            // dtpBaja
            // 
            this.dtpBaja.Location = new System.Drawing.Point(1016, 318);
            this.dtpBaja.Name = "dtpBaja";
            this.dtpBaja.Size = new System.Drawing.Size(121, 20);
            this.dtpBaja.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaja.ShowCheckBox = true;
            this.dtpBaja.Checked = false;
            // 
            // chkInactivos
            // 
            this.chkInactivos.Location = new System.Drawing.Point(1016, 350);
            this.chkInactivos.Name = "chkInactivos";
            this.chkInactivos.AutoSize = true;
            this.chkInactivos.Text = "Ver dados de baja";
            this.chkInactivos.UseVisualStyleBackColor = true;
            this.chkInactivos.CheckedChanged += new System.EventHandler(this.chkInactivos_CheckedChanged);
            // 
            // frmEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1201, 481);
            this.Controls.Add(this.chkInactivos);
            this.Controls.Add(this.dtpBaja);
            this.Controls.Add(this.lblBaja);
            this.Controls.Add(this.dtpIngreso);
            this.Controls.Add(this.lblIngreso);
            this.Controls.Add(this.lblFormaCobro);
            this.Controls.Add(this.cboFormaCobro);
            this.Controls.Add(this.cboCampo);
            this.Controls.Add(this.lblCampo);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtDni);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblDni);
            this.Controls.Add(this.lblLegajo);
            this.Controls.Add(this.txtLegajo);
            this.Controls.Add(this.cboPuesto);
            this.Controls.Add(this.gpbBusqueda);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblPuesto);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.pan);
            this.Controls.Add(this.dgvEmpleados);
            this.Name = "frmEmpleados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EMPLEADOS";
            this.toolTip3.SetToolTip(this, "Aceptar");
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            this.pan.ResumeLayout(false);
            this.gpbBusqueda.ResumeLayout(false);
            this.gpbBusqueda.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridViewTextBoxColumn FORMA_COBRO_NOMBRE;
        private System.Windows.Forms.Label lblFormaCobro;
        private System.Windows.Forms.ComboBox cboFormaCobro;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.Panel pan;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblPuesto;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.GroupBox gpbBusqueda;
        private System.Windows.Forms.Label lblApellido_Busqueda;
        private System.Windows.Forms.TextBox txtApellido_Busqueda;
        private System.Windows.Forms.ComboBox cboPuesto;
        private System.Windows.Forms.TextBox txtLegajo;
        private System.Windows.Forms.Label lblLegajo;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblCampo;
        private System.Windows.Forms.ComboBox cboCampo;
        private System.Windows.Forms.Button btnExtras;
        private System.Windows.Forms.Button btnAdelantos;
        private System.Windows.Forms.Button btnAusencias;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolTip toolTip2;
        private System.Windows.Forms.ToolTip toolTip3;
        private System.Windows.Forms.ToolTip toolTip4;
        private System.Windows.Forms.ToolTip toolTip8;
        private System.Windows.Forms.ToolTip toolTip7;
        private System.Windows.Forms.ToolTip toolTip5;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_EMPLEADOS;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_PUESTO;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_INTERMEDIO;
        private System.Windows.Forms.DataGridViewTextBoxColumn COD_CAMPO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE;
        private System.Windows.Forms.DataGridViewTextBoxColumn APELLIDO;
        private System.Windows.Forms.DataGridViewTextBoxColumn TELEFONO;
        private System.Windows.Forms.DataGridViewTextBoxColumn DNI;
        private System.Windows.Forms.DataGridViewTextBoxColumn LEGAJO;
        private System.Windows.Forms.DataGridViewTextBoxColumn DIRECCION;
        private System.Windows.Forms.DataGridViewTextBoxColumn UBICACION;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE_CAMPO;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOMBRE_PUESTO;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.DateTimePicker dtpIngreso;
        private System.Windows.Forms.Label lblBaja;
        private System.Windows.Forms.DateTimePicker dtpBaja;
        private System.Windows.Forms.CheckBox chkInactivos;
    }
}

