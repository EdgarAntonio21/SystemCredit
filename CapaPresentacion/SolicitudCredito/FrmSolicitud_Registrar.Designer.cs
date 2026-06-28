namespace CapaPresentacion
{
    partial class FrmSolicitud_Registrar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSolicitud_Registrar));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.txtCodigoSolicitud = new System.Windows.Forms.TextBox();
            this.txtCodMoto = new System.Windows.Forms.TextBox();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.labelEstado = new System.Windows.Forms.Label();
            this.txtCodCliente = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.LabelMensaje = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.dataDetalle = new System.Windows.Forms.DataGridView();
            this.labelFechaTexto = new System.Windows.Forms.Label();
            this.labelFecha = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnBorrarGarante = new System.Windows.Forms.Button();
            this.btnGarante = new System.Windows.Forms.Button();
            this.dataGarante = new System.Windows.Forms.DataGridView();
            this.DataCodigoGarante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataNombreGarante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataCIGarante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataCelularGarante = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkTipoCredito = new System.Windows.Forms.CheckBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnCliente = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtPrecio = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtChasis = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.btnMoto = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.DataCodigoDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataCodigoRequisito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataNombreRequisito = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataAnexo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataPresentado = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataDetalle)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGarante)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrecio)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(122)))), ((int)(((byte)(183)))));
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(122)))), ((int)(((byte)(183)))));
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(480, 610);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(86, 32);
            this.btnRegistrar.TabIndex = 1;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(584, 610);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(95, 32);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtCodigoSolicitud
            // 
            this.txtCodigoSolicitud.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtCodigoSolicitud.Location = new System.Drawing.Point(306, 608);
            this.txtCodigoSolicitud.MaxLength = 10;
            this.txtCodigoSolicitud.Name = "txtCodigoSolicitud";
            this.txtCodigoSolicitud.Size = new System.Drawing.Size(34, 25);
            this.txtCodigoSolicitud.TabIndex = 220;
            this.txtCodigoSolicitud.Visible = false;
            // 
            // txtCodMoto
            // 
            this.txtCodMoto.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtCodMoto.Location = new System.Drawing.Point(266, 608);
            this.txtCodMoto.MaxLength = 10;
            this.txtCodMoto.Name = "txtCodMoto";
            this.txtCodMoto.Size = new System.Drawing.Size(34, 25);
            this.txtCodMoto.TabIndex = 235;
            this.txtCodMoto.Visible = false;
            // 
            // txtEstado
            // 
            this.txtEstado.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtEstado.Location = new System.Drawing.Point(75, 608);
            this.txtEstado.MaxLength = 20;
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new System.Drawing.Size(148, 25);
            this.txtEstado.TabIndex = 232;
            this.txtEstado.Visible = false;
            // 
            // labelEstado
            // 
            this.labelEstado.AutoSize = true;
            this.labelEstado.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEstado.Location = new System.Drawing.Point(15, 611);
            this.labelEstado.Name = "labelEstado";
            this.labelEstado.Size = new System.Drawing.Size(60, 18);
            this.labelEstado.TabIndex = 233;
            this.labelEstado.Text = "Estado:";
            this.labelEstado.Visible = false;
            // 
            // txtCodCliente
            // 
            this.txtCodCliente.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtCodCliente.Location = new System.Drawing.Point(226, 609);
            this.txtCodCliente.MaxLength = 10;
            this.txtCodCliente.Name = "txtCodCliente";
            this.txtCodCliente.Size = new System.Drawing.Size(34, 25);
            this.txtCodCliente.TabIndex = 234;
            this.txtCodCliente.Visible = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkRate = 0;
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.Icon = ((System.Drawing.Icon)(resources.GetObject("errorProvider1.Icon")));
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(122)))), ((int)(((byte)(183)))));
            this.panel1.Controls.Add(this.LabelMensaje);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(699, 29);
            this.panel1.TabIndex = 225;
            // 
            // LabelMensaje
            // 
            this.LabelMensaje.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LabelMensaje.Font = new System.Drawing.Font("Arial Unicode MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelMensaje.ForeColor = System.Drawing.Color.White;
            this.LabelMensaje.Location = new System.Drawing.Point(0, 0);
            this.LabelMensaje.Name = "LabelMensaje";
            this.LabelMensaje.Size = new System.Drawing.Size(699, 29);
            this.LabelMensaje.TabIndex = 224;
            this.LabelMensaje.Text = "NUEVA SOLICITUD";
            this.LabelMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // dataDetalle
            // 
            this.dataDetalle.AllowUserToAddRows = false;
            this.dataDetalle.AllowUserToDeleteRows = false;
            this.dataDetalle.AllowUserToResizeColumns = false;
            this.dataDetalle.AllowUserToResizeRows = false;
            this.dataDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataDetalle.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
            this.dataDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataDetalle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(59)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(59)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataDetalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DataCodigoDetalle,
            this.DataCodigoRequisito,
            this.DataNombreRequisito,
            this.DataAnexo,
            this.DataPresentado});
            this.dataDetalle.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.dataDetalle.EnableHeadersVisualStyles = false;
            this.dataDetalle.Location = new System.Drawing.Point(13, 418);
            this.dataDetalle.Margin = new System.Windows.Forms.Padding(2);
            this.dataDetalle.MultiSelect = false;
            this.dataDetalle.Name = "dataDetalle";
            this.dataDetalle.ReadOnly = true;
            this.dataDetalle.RowHeadersVisible = false;
            this.dataDetalle.RowHeadersWidth = 30;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.dataDetalle.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataDetalle.RowTemplate.Height = 24;
            this.dataDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataDetalle.Size = new System.Drawing.Size(668, 186);
            this.dataDetalle.TabIndex = 240;
            this.dataDetalle.TabStop = false;
            this.dataDetalle.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataDetalle_CellContentClick);
            // 
            // labelFechaTexto
            // 
            this.labelFechaTexto.AutoSize = true;
            this.labelFechaTexto.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFechaTexto.Location = new System.Drawing.Point(455, 31);
            this.labelFechaTexto.Name = "labelFechaTexto";
            this.labelFechaTexto.Size = new System.Drawing.Size(116, 18);
            this.labelFechaTexto.TabIndex = 241;
            this.labelFechaTexto.Text = "Fecha solicitud:";
            this.labelFechaTexto.Visible = false;
            // 
            // labelFecha
            // 
            this.labelFecha.AutoSize = true;
            this.labelFecha.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFecha.ForeColor = System.Drawing.Color.Green;
            this.labelFecha.Location = new System.Drawing.Point(569, 31);
            this.labelFecha.Name = "labelFecha";
            this.labelFecha.Size = new System.Drawing.Size(38, 18);
            this.labelFecha.TabIndex = 242;
            this.labelFecha.Text = " / / :";
            this.labelFecha.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnBorrarGarante);
            this.groupBox2.Controls.Add(this.btnGarante);
            this.groupBox2.Controls.Add(this.dataGarante);
            this.groupBox2.Enabled = false;
            this.groupBox2.Location = new System.Drawing.Point(5, 111);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(686, 106);
            this.groupBox2.TabIndex = 302;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "GARANTE";
            // 
            // btnBorrarGarante
            // 
            this.btnBorrarGarante.BackColor = System.Drawing.Color.White;
            this.btnBorrarGarante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrarGarante.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnBorrarGarante.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrarGarante.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrarGarante.Image = global::CapaPresentacion.Properties.Resources.broom;
            this.btnBorrarGarante.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrarGarante.Location = new System.Drawing.Point(602, 68);
            this.btnBorrarGarante.Name = "btnBorrarGarante";
            this.btnBorrarGarante.Size = new System.Drawing.Size(79, 25);
            this.btnBorrarGarante.TabIndex = 302;
            this.btnBorrarGarante.Text = "Borrar";
            this.btnBorrarGarante.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBorrarGarante.UseVisualStyleBackColor = false;
            this.btnBorrarGarante.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnGarante
            // 
            this.btnGarante.BackColor = System.Drawing.Color.White;
            this.btnGarante.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGarante.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnGarante.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGarante.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGarante.Image = global::CapaPresentacion.Properties.Resources.search;
            this.btnGarante.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGarante.Location = new System.Drawing.Point(602, 32);
            this.btnGarante.Name = "btnGarante";
            this.btnGarante.Size = new System.Drawing.Size(79, 25);
            this.btnGarante.TabIndex = 301;
            this.btnGarante.Text = "Buscar";
            this.btnGarante.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGarante.UseVisualStyleBackColor = false;
            this.btnGarante.Click += new System.EventHandler(this.btnGarante_Click);
            // 
            // dataGarante
            // 
            this.dataGarante.AllowUserToAddRows = false;
            this.dataGarante.AllowUserToDeleteRows = false;
            this.dataGarante.AllowUserToResizeColumns = false;
            this.dataGarante.AllowUserToResizeRows = false;
            this.dataGarante.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGarante.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
            this.dataGarante.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGarante.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(59)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(59)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGarante.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGarante.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGarante.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DataCodigoGarante,
            this.DataNombreGarante,
            this.DataCIGarante,
            this.DataCelularGarante});
            this.dataGarante.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.dataGarante.EnableHeadersVisualStyles = false;
            this.dataGarante.Location = new System.Drawing.Point(8, 16);
            this.dataGarante.Margin = new System.Windows.Forms.Padding(2);
            this.dataGarante.MultiSelect = false;
            this.dataGarante.Name = "dataGarante";
            this.dataGarante.ReadOnly = true;
            this.dataGarante.RowHeadersVisible = false;
            this.dataGarante.RowHeadersWidth = 30;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dataGarante.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGarante.RowTemplate.Height = 24;
            this.dataGarante.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGarante.Size = new System.Drawing.Size(585, 81);
            this.dataGarante.TabIndex = 300;
            this.dataGarante.TabStop = false;
            // 
            // DataCodigoGarante
            // 
            this.DataCodigoGarante.DataPropertyName = "Codigo";
            this.DataCodigoGarante.HeaderText = "Codigo";
            this.DataCodigoGarante.Name = "DataCodigoGarante";
            this.DataCodigoGarante.ReadOnly = true;
            this.DataCodigoGarante.Visible = false;
            // 
            // DataNombreGarante
            // 
            this.DataNombreGarante.DataPropertyName = "Nombre";
            this.DataNombreGarante.HeaderText = "Nombre y Apellido";
            this.DataNombreGarante.Name = "DataNombreGarante";
            this.DataNombreGarante.ReadOnly = true;
            // 
            // DataCIGarante
            // 
            this.DataCIGarante.DataPropertyName = "Nro_Documento";
            this.DataCIGarante.HeaderText = "Nro. de Docuemento";
            this.DataCIGarante.Name = "DataCIGarante";
            this.DataCIGarante.ReadOnly = true;
            // 
            // DataCelularGarante
            // 
            this.DataCelularGarante.DataPropertyName = "Celular";
            this.DataCelularGarante.HeaderText = "Celular";
            this.DataCelularGarante.Name = "DataCelularGarante";
            this.DataCelularGarante.ReadOnly = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.checkTipoCredito);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.btnCliente);
            this.groupBox1.Controls.Add(this.txtNombre);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(5, 46);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(686, 71);
            this.groupBox1.TabIndex = 301;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CLIENTE";
            // 
            // checkTipoCredito
            // 
            this.checkTipoCredito.AutoSize = true;
            this.checkTipoCredito.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkTipoCredito.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold);
            this.checkTipoCredito.Location = new System.Drawing.Point(567, 36);
            this.checkTipoCredito.Name = "checkTipoCredito";
            this.checkTipoCredito.Size = new System.Drawing.Size(107, 23);
            this.checkTipoCredito.TabIndex = 300;
            this.checkTipoCredito.Text = "Sin garante";
            this.checkTipoCredito.UseVisualStyleBackColor = true;
            this.checkTipoCredito.CheckedChanged += new System.EventHandler(this.checkTipoCredito_CheckedChanged);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.textBox1.Location = new System.Drawing.Point(297, 37);
            this.textBox1.MaxLength = 49;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(126, 25);
            this.textBox1.TabIndex = 298;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(295, 15);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(60, 18);
            this.label7.TabIndex = 299;
            this.label7.Text = "Celular:";
            // 
            // btnCliente
            // 
            this.btnCliente.BackColor = System.Drawing.Color.White;
            this.btnCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCliente.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCliente.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCliente.Image = global::CapaPresentacion.Properties.Resources.search;
            this.btnCliente.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCliente.Location = new System.Drawing.Point(429, 36);
            this.btnCliente.Name = "btnCliente";
            this.btnCliente.Size = new System.Drawing.Size(82, 25);
            this.btnCliente.TabIndex = 297;
            this.btnCliente.Text = "Buscar";
            this.btnCliente.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCliente.UseVisualStyleBackColor = false;
            this.btnCliente.Click += new System.EventHandler(this.btnCliente_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtNombre.Location = new System.Drawing.Point(7, 37);
            this.txtNombre.MaxLength = 49;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.ReadOnly = true;
            this.txtNombre.Size = new System.Drawing.Size(280, 25);
            this.txtNombre.TabIndex = 295;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 18);
            this.label1.TabIndex = 296;
            this.label1.Text = "Nombre y apellido:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 398);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(155, 18);
            this.label4.TabIndex = 303;
            this.label4.Text = "Requisitos del credito";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtDescripcion.Location = new System.Drawing.Point(9, 335);
            this.txtDescripcion.MaxLength = 230;
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescripcion.ShortcutsEnabled = false;
            this.txtDescripcion.Size = new System.Drawing.Size(670, 62);
            this.txtDescripcion.TabIndex = 305;
            this.txtDescripcion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDescripcion_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 317);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 18);
            this.label2.TabIndex = 306;
            this.label2.Text = "Descripcion de la solicitud:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtPrecio);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.txtPlaca);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.txtChasis);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.txtColor);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.txtMarca);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new System.Drawing.Point(5, 223);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(584, 87);
            this.groupBox3.TabIndex = 307;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "MOTO";
            // 
            // txtPrecio
            // 
            this.txtPrecio.DecimalPlaces = 2;
            this.txtPrecio.Enabled = false;
            this.txtPrecio.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtPrecio.Location = new System.Drawing.Point(469, 12);
            this.txtPrecio.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(72, 25);
            this.txtPrecio.TabIndex = 244;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(413, 15);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(56, 18);
            this.label16.TabIndex = 233;
            this.label16.Text = "Precio:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(550, 16);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(31, 18);
            this.label17.TabIndex = 243;
            this.label17.Text = "Bs.";
            // 
            // txtPlaca
            // 
            this.txtPlaca.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtPlaca.Location = new System.Drawing.Point(264, 55);
            this.txtPlaca.MaxLength = 49;
            this.txtPlaca.Name = "txtPlaca";
            this.txtPlaca.ReadOnly = true;
            this.txtPlaca.Size = new System.Drawing.Size(144, 25);
            this.txtPlaca.TabIndex = 230;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(214, 58);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 18);
            this.label12.TabIndex = 231;
            this.label12.Text = "Placa:";
            // 
            // txtChasis
            // 
            this.txtChasis.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtChasis.Location = new System.Drawing.Point(264, 12);
            this.txtChasis.MaxLength = 49;
            this.txtChasis.Name = "txtChasis";
            this.txtChasis.ReadOnly = true;
            this.txtChasis.Size = new System.Drawing.Size(144, 25);
            this.txtChasis.TabIndex = 228;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(207, 15);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(59, 18);
            this.label13.TabIndex = 229;
            this.label13.Text = "Chasis:";
            // 
            // txtColor
            // 
            this.txtColor.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtColor.Location = new System.Drawing.Point(71, 57);
            this.txtColor.MaxLength = 49;
            this.txtColor.Name = "txtColor";
            this.txtColor.ReadOnly = true;
            this.txtColor.Size = new System.Drawing.Size(128, 25);
            this.txtColor.TabIndex = 226;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(4, 61);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(48, 18);
            this.label14.TabIndex = 227;
            this.label14.Text = "Color:";
            // 
            // txtMarca
            // 
            this.txtMarca.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtMarca.Location = new System.Drawing.Point(72, 12);
            this.txtMarca.MaxLength = 49;
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.ReadOnly = true;
            this.txtMarca.Size = new System.Drawing.Size(127, 25);
            this.txtMarca.TabIndex = 224;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(4, 16);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(54, 18);
            this.label15.TabIndex = 225;
            this.label15.Text = "Marca:";
            // 
            // btnMoto
            // 
            this.btnMoto.BackColor = System.Drawing.Color.White;
            this.btnMoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoto.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnMoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoto.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMoto.Image = global::CapaPresentacion.Properties.Resources.search;
            this.btnMoto.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMoto.Location = new System.Drawing.Point(594, 233);
            this.btnMoto.Name = "btnMoto";
            this.btnMoto.Size = new System.Drawing.Size(79, 25);
            this.btnMoto.TabIndex = 308;
            this.btnMoto.Text = "Buscar";
            this.btnMoto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMoto.UseVisualStyleBackColor = false;
            this.btnMoto.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.White;
            this.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Tai Le", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.Image = global::CapaPresentacion.Properties.Resources.print_20px;
            this.btnImprimir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImprimir.Location = new System.Drawing.Point(361, 610);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(101, 32);
            this.btnImprimir.TabIndex = 312;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Visible = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // DataCodigoDetalle
            // 
            this.DataCodigoDetalle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataCodigoDetalle.DataPropertyName = "CodigoDetalle";
            this.DataCodigoDetalle.HeaderText = "CodigoDetalle";
            this.DataCodigoDetalle.Name = "DataCodigoDetalle";
            this.DataCodigoDetalle.ReadOnly = true;
            this.DataCodigoDetalle.Visible = false;
            this.DataCodigoDetalle.Width = 70;
            // 
            // DataCodigoRequisito
            // 
            this.DataCodigoRequisito.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataCodigoRequisito.DataPropertyName = "Codigo";
            this.DataCodigoRequisito.HeaderText = "Codigo";
            this.DataCodigoRequisito.Name = "DataCodigoRequisito";
            this.DataCodigoRequisito.ReadOnly = true;
            this.DataCodigoRequisito.Visible = false;
            this.DataCodigoRequisito.Width = 70;
            // 
            // DataNombreRequisito
            // 
            this.DataNombreRequisito.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataNombreRequisito.DataPropertyName = "Nombre";
            this.DataNombreRequisito.HeaderText = "Nombre";
            this.DataNombreRequisito.Name = "DataNombreRequisito";
            this.DataNombreRequisito.ReadOnly = true;
            this.DataNombreRequisito.Width = 480;
            // 
            // DataAnexo
            // 
            this.DataAnexo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataAnexo.DataPropertyName = "Anexo";
            this.DataAnexo.HeaderText = "Anexo";
            this.DataAnexo.Name = "DataAnexo";
            this.DataAnexo.ReadOnly = true;
            this.DataAnexo.Width = 80;
            // 
            // DataPresentado
            // 
            this.DataPresentado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataPresentado.DataPropertyName = "Entrega";
            this.DataPresentado.FalseValue = "No";
            this.DataPresentado.HeaderText = "Presentado";
            this.DataPresentado.Name = "DataPresentado";
            this.DataPresentado.ReadOnly = true;
            this.DataPresentado.TrueValue = "Si";
            // 
            // FrmSolicitud_Registrar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(699, 645);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.btnMoto);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelFechaTexto);
            this.Controls.Add(this.labelFecha);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataDetalle);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.txtEstado);
            this.Controls.Add(this.labelEstado);
            this.Controls.Add(this.txtCodMoto);
            this.Controls.Add(this.txtCodigoSolicitud);
            this.Controls.Add(this.txtCodCliente);
            this.MaximizeBox = false;
            this.Name = "FrmSolicitud_Registrar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "-";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmRequisitos_Registrar_FormClosed);
            this.Load += new System.EventHandler(this.FrmRequisitos_Registrar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataDetalle)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGarante)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrecio)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.TextBox txtCodigoSolicitud;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label LabelMensaje;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label labelEstado;
        private System.Windows.Forms.TextBox txtCodMoto;
        private System.Windows.Forms.TextBox txtCodCliente;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.DataGridView dataDetalle;
        private System.Windows.Forms.Label labelFechaTexto;
        private System.Windows.Forms.Label labelFecha;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnBorrarGarante;
        private System.Windows.Forms.Button btnGarante;
        private System.Windows.Forms.DataGridView dataGarante;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkTipoCredito;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnCliente;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnMoto;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.NumericUpDown txtPrecio;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtChasis;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataCodigoGarante;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataNombreGarante;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataCIGarante;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataCelularGarante;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataCodigoDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataCodigoRequisito;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataNombreRequisito;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataAnexo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn DataPresentado;
    }
}