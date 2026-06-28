namespace CapaPresentacion
{
    partial class FrmCobroMora_PlanPago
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCobroMora_PlanPago));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.LabelMensaje = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.numcantmeses = new System.Windows.Forms.NumericUpDown();
            this.txtSaldo = new System.Windows.Forms.NumericUpDown();
            this.txtCuotaInicial = new System.Windows.Forms.NumericUpDown();
            this.txtmonto = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.labelPeriodo = new System.Windows.Forms.Label();
            this.cboPeriodo = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.dataPlanPago = new System.Windows.Forms.DataGridView();
            this.Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataCuota = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataInteresPorcentaje = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataInteresBolivianos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataCuotaTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataNumeroRecibo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataFaltas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataDiasMora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataPagoMora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numcantmeses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaldo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCuotaInicial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtmonto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataPlanPago)).BeginInit();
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
            this.btnRegistrar.Location = new System.Drawing.Point(484, 410);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(86, 32);
            this.btnRegistrar.TabIndex = 0;
            this.btnRegistrar.Text = "Agregar";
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
            this.btnCancelar.Location = new System.Drawing.Point(590, 410);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(95, 32);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.button2_Click);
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
            this.panel1.Size = new System.Drawing.Size(696, 30);
            this.panel1.TabIndex = 225;
            // 
            // LabelMensaje
            // 
            this.LabelMensaje.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LabelMensaje.Font = new System.Drawing.Font("Arial Unicode MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelMensaje.ForeColor = System.Drawing.Color.White;
            this.LabelMensaje.Location = new System.Drawing.Point(0, 0);
            this.LabelMensaje.Name = "LabelMensaje";
            this.LabelMensaje.Size = new System.Drawing.Size(696, 30);
            this.LabelMensaje.TabIndex = 224;
            this.LabelMensaje.Text = "PLAN DE PAGO";
            this.LabelMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.numcantmeses);
            this.groupBox4.Controls.Add(this.txtSaldo);
            this.groupBox4.Controls.Add(this.txtCuotaInicial);
            this.groupBox4.Controls.Add(this.txtmonto);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.labelPeriodo);
            this.groupBox4.Controls.Add(this.cboPeriodo);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label18);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Location = new System.Drawing.Point(2, 32);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(691, 85);
            this.groupBox4.TabIndex = 246;
            this.groupBox4.TabStop = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(653, 15);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(31, 18);
            this.label12.TabIndex = 273;
            this.label12.Text = "Bs.";
            // 
            // numcantmeses
            // 
            this.numcantmeses.Enabled = false;
            this.numcantmeses.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.numcantmeses.Location = new System.Drawing.Point(332, 56);
            this.numcantmeses.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numcantmeses.Name = "numcantmeses";
            this.numcantmeses.ReadOnly = true;
            this.numcantmeses.Size = new System.Drawing.Size(71, 25);
            this.numcantmeses.TabIndex = 272;
            // 
            // txtSaldo
            // 
            this.txtSaldo.DecimalPlaces = 2;
            this.txtSaldo.Enabled = false;
            this.txtSaldo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtSaldo.Location = new System.Drawing.Point(551, 11);
            this.txtSaldo.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.txtSaldo.Name = "txtSaldo";
            this.txtSaldo.ReadOnly = true;
            this.txtSaldo.Size = new System.Drawing.Size(99, 25);
            this.txtSaldo.TabIndex = 265;
            this.txtSaldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCuotaInicial
            // 
            this.txtCuotaInicial.Enabled = false;
            this.txtCuotaInicial.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtCuotaInicial.Location = new System.Drawing.Point(333, 13);
            this.txtCuotaInicial.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.txtCuotaInicial.Name = "txtCuotaInicial";
            this.txtCuotaInicial.Size = new System.Drawing.Size(99, 25);
            this.txtCuotaInicial.TabIndex = 264;
            // 
            // txtmonto
            // 
            this.txtmonto.DecimalPlaces = 2;
            this.txtmonto.Enabled = false;
            this.txtmonto.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.txtmonto.Location = new System.Drawing.Point(80, 11);
            this.txtmonto.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.txtmonto.Name = "txtmonto";
            this.txtmonto.ReadOnly = true;
            this.txtmonto.Size = new System.Drawing.Size(99, 25);
            this.txtmonto.TabIndex = 263;
            this.txtmonto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(281, 58);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(51, 18);
            this.label10.TabIndex = 258;
            this.label10.Text = "Plazo:";
            // 
            // labelPeriodo
            // 
            this.labelPeriodo.AutoSize = true;
            this.labelPeriodo.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPeriodo.Location = new System.Drawing.Point(409, 61);
            this.labelPeriodo.Name = "labelPeriodo";
            this.labelPeriodo.Size = new System.Drawing.Size(23, 18);
            this.labelPeriodo.TabIndex = 259;
            this.labelPeriodo.Text = "---";
            // 
            // cboPeriodo
            // 
            this.cboPeriodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriodo.Enabled = false;
            this.cboPeriodo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.cboPeriodo.FormattingEnabled = true;
            this.cboPeriodo.Items.AddRange(new object[] {
            "Semanal",
            "Quincenal",
            "Mensual"});
            this.cboPeriodo.Location = new System.Drawing.Point(78, 54);
            this.cboPeriodo.Name = "cboPeriodo";
            this.cboPeriodo.Size = new System.Drawing.Size(138, 25);
            this.cboPeriodo.TabIndex = 256;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(14, 58);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 18);
            this.label7.TabIndex = 255;
            this.label7.Text = "Periodo:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(500, 15);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(51, 18);
            this.label9.TabIndex = 249;
            this.label9.Text = "Saldo:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(235, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 18);
            this.label2.TabIndex = 246;
            this.label2.Text = "Cuota inicial:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(435, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 18);
            this.label4.TabIndex = 247;
            this.label4.Text = "Bs.";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(26, 13);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(54, 18);
            this.label18.TabIndex = 225;
            this.label18.Text = "Monto:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Arial Unicode MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(178, 13);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(31, 18);
            this.label19.TabIndex = 244;
            this.label19.Text = "Bs.";
            // 
            // dataPlanPago
            // 
            this.dataPlanPago.AllowUserToAddRows = false;
            this.dataPlanPago.AllowUserToDeleteRows = false;
            this.dataPlanPago.AllowUserToResizeColumns = false;
            this.dataPlanPago.AllowUserToResizeRows = false;
            this.dataPlanPago.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataPlanPago.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
            this.dataPlanPago.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataPlanPago.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(59)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(59)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataPlanPago.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataPlanPago.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataPlanPago.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Codigo,
            this.Nro,
            this.DataFecha,
            this.DataCuota,
            this.DataInteresPorcentaje,
            this.DataInteresBolivianos,
            this.DataCuotaTotal,
            this.DataBalance,
            this.DataEstado,
            this.DataNumeroRecibo,
            this.DataFaltas,
            this.DataDiasMora,
            this.DataPagoMora});
            this.dataPlanPago.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.dataPlanPago.EnableHeadersVisualStyles = false;
            this.dataPlanPago.Location = new System.Drawing.Point(7, 142);
            this.dataPlanPago.Margin = new System.Windows.Forms.Padding(2);
            this.dataPlanPago.MultiSelect = false;
            this.dataPlanPago.Name = "dataPlanPago";
            this.dataPlanPago.ReadOnly = true;
            this.dataPlanPago.RowHeadersVisible = false;
            this.dataPlanPago.RowHeadersWidth = 30;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            this.dataPlanPago.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dataPlanPago.RowTemplate.Height = 24;
            this.dataPlanPago.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataPlanPago.Size = new System.Drawing.Size(680, 262);
            this.dataPlanPago.TabIndex = 250;
            this.dataPlanPago.TabStop = false;
            this.dataPlanPago.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataPlanPago_CellDoubleClick);
            // 
            // Codigo
            // 
            this.Codigo.DataPropertyName = "Codigo";
            this.Codigo.HeaderText = "CodigoDetalle";
            this.Codigo.Name = "Codigo";
            this.Codigo.ReadOnly = true;
            this.Codigo.Visible = false;
            // 
            // Nro
            // 
            this.Nro.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Nro.DataPropertyName = "Nro_Cuota";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Nro.DefaultCellStyle = dataGridViewCellStyle2;
            this.Nro.HeaderText = "Nro.";
            this.Nro.Name = "Nro";
            this.Nro.ReadOnly = true;
            this.Nro.Width = 63;
            // 
            // DataFecha
            // 
            this.DataFecha.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataFecha.DataPropertyName = "Fecha_Pago";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.DataFecha.DefaultCellStyle = dataGridViewCellStyle3;
            this.DataFecha.HeaderText = "Fecha";
            this.DataFecha.Name = "DataFecha";
            this.DataFecha.ReadOnly = true;
            this.DataFecha.Width = 150;
            // 
            // DataCuota
            // 
            this.DataCuota.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataCuota.DataPropertyName = "Cuota";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.DataCuota.DefaultCellStyle = dataGridViewCellStyle4;
            this.DataCuota.HeaderText = "Cuota";
            this.DataCuota.Name = "DataCuota";
            this.DataCuota.ReadOnly = true;
            this.DataCuota.Width = 130;
            // 
            // DataInteresPorcentaje
            // 
            this.DataInteresPorcentaje.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.DataInteresPorcentaje.DataPropertyName = "Interes";
            this.DataInteresPorcentaje.HeaderText = "Interes(%)";
            this.DataInteresPorcentaje.Name = "DataInteresPorcentaje";
            this.DataInteresPorcentaje.ReadOnly = true;
            this.DataInteresPorcentaje.Visible = false;
            // 
            // DataInteresBolivianos
            // 
            this.DataInteresBolivianos.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.DataInteresBolivianos.DataPropertyName = "InteresBs";
            this.DataInteresBolivianos.HeaderText = "Interes(Bs.)";
            this.DataInteresBolivianos.Name = "DataInteresBolivianos";
            this.DataInteresBolivianos.ReadOnly = true;
            this.DataInteresBolivianos.Visible = false;
            // 
            // DataCuotaTotal
            // 
            this.DataCuotaTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.DataCuotaTotal.DataPropertyName = "CuotaTotal";
            this.DataCuotaTotal.HeaderText = "Cuota total";
            this.DataCuotaTotal.Name = "DataCuotaTotal";
            this.DataCuotaTotal.ReadOnly = true;
            this.DataCuotaTotal.Visible = false;
            // 
            // DataBalance
            // 
            this.DataBalance.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataBalance.DataPropertyName = "Balance";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.DataBalance.DefaultCellStyle = dataGridViewCellStyle5;
            this.DataBalance.HeaderText = "Balance";
            this.DataBalance.Name = "DataBalance";
            this.DataBalance.ReadOnly = true;
            this.DataBalance.Width = 130;
            // 
            // DataEstado
            // 
            this.DataEstado.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataEstado.DataPropertyName = "Estado";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.DataEstado.DefaultCellStyle = dataGridViewCellStyle6;
            this.DataEstado.HeaderText = "Estado de pago";
            this.DataEstado.Name = "DataEstado";
            this.DataEstado.ReadOnly = true;
            this.DataEstado.Width = 110;
            // 
            // DataNumeroRecibo
            // 
            this.DataNumeroRecibo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DataNumeroRecibo.DataPropertyName = "Nro_Recibo";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.DataNumeroRecibo.DefaultCellStyle = dataGridViewCellStyle7;
            this.DataNumeroRecibo.HeaderText = "Nro. Recibo";
            this.DataNumeroRecibo.Name = "DataNumeroRecibo";
            this.DataNumeroRecibo.ReadOnly = true;
            // 
            // DataFaltas
            // 
            this.DataFaltas.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.DataFaltas.DefaultCellStyle = dataGridViewCellStyle8;
            this.DataFaltas.HeaderText = "Faltas";
            this.DataFaltas.Name = "DataFaltas";
            this.DataFaltas.ReadOnly = true;
            this.DataFaltas.Visible = false;
            this.DataFaltas.Width = 120;
            // 
            // DataDiasMora
            // 
            this.DataDiasMora.DataPropertyName = "DiasMora";
            this.DataDiasMora.HeaderText = "Dias mora";
            this.DataDiasMora.Name = "DataDiasMora";
            this.DataDiasMora.ReadOnly = true;
            this.DataDiasMora.Visible = false;
            // 
            // DataPagoMora
            // 
            this.DataPagoMora.DataPropertyName = "PagoMora";
            this.DataPagoMora.HeaderText = "Pago mora";
            this.DataPagoMora.Name = "DataPagoMora";
            this.DataPagoMora.ReadOnly = true;
            this.DataPagoMora.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Unicode MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(122)))), ((int)(((byte)(183)))));
            this.label1.Location = new System.Drawing.Point(7, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(281, 20);
            this.label1.TabIndex = 274;
            this.label1.Text = "Cuotas con fecha de pago vencidos.";
            // 
            // FrmCobroMora_PlanPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(696, 444);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataPlanPago);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnRegistrar);
            this.MaximizeBox = false;
            this.Name = "FrmCobroMora_PlanPago";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "-";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmRequisitos_Registrar_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numcantmeses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSaldo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCuotaInicial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtmonto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataPlanPago)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label LabelMensaje;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown numcantmeses;
        private System.Windows.Forms.NumericUpDown txtSaldo;
        private System.Windows.Forms.NumericUpDown txtCuotaInicial;
        private System.Windows.Forms.NumericUpDown txtmonto;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label labelPeriodo;
        private System.Windows.Forms.ComboBox cboPeriodo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.DataGridView dataPlanPago;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nro;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataCuota;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataInteresPorcentaje;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataInteresBolivianos;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataCuotaTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataNumeroRecibo;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataFaltas;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataDiasMora;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataPagoMora;
        private System.Windows.Forms.Label label1;
    }
}