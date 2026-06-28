namespace CapaPresentacion
{
    partial class FrmReporteGerencial_Buscar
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cREDITOSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadoDeCreditosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarMarcasMasVendidosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cAJASToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listaDeCobrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarCuotasConPagoDelDiaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(122)))), ((int)(((byte)(183)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(468, 40);
            this.panel1.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(88, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(277, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "REPORTE GERENCIAL";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.menuStrip1.Font = new System.Drawing.Font("Arial Unicode MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cREDITOSToolStripMenuItem,
            this.cAJASToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 40);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(468, 29);
            this.menuStrip1.TabIndex = 15;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // cREDITOSToolStripMenuItem
            // 
            this.cREDITOSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listadoDeCreditosToolStripMenuItem,
            this.listarMarcasMasVendidosToolStripMenuItem});
            this.cREDITOSToolStripMenuItem.Image = global::CapaPresentacion.Properties.Resources.report_card;
            this.cREDITOSToolStripMenuItem.Name = "cREDITOSToolStripMenuItem";
            this.cREDITOSToolStripMenuItem.Size = new System.Drawing.Size(131, 25);
            this.cREDITOSToolStripMenuItem.Text = "CREDITOS";
            // 
            // listadoDeCreditosToolStripMenuItem
            // 
            this.listadoDeCreditosToolStripMenuItem.Font = new System.Drawing.Font("Arial Unicode MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listadoDeCreditosToolStripMenuItem.Name = "listadoDeCreditosToolStripMenuItem";
            this.listadoDeCreditosToolStripMenuItem.Size = new System.Drawing.Size(299, 26);
            this.listadoDeCreditosToolStripMenuItem.Text = "Reporte de creditos mensual";
            this.listadoDeCreditosToolStripMenuItem.Click += new System.EventHandler(this.listadoDeCreditosToolStripMenuItem_Click);
            // 
            // listarMarcasMasVendidosToolStripMenuItem
            // 
            this.listarMarcasMasVendidosToolStripMenuItem.Font = new System.Drawing.Font("Arial Unicode MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listarMarcasMasVendidosToolStripMenuItem.Name = "listarMarcasMasVendidosToolStripMenuItem";
            this.listarMarcasMasVendidosToolStripMenuItem.Size = new System.Drawing.Size(299, 26);
            this.listarMarcasMasVendidosToolStripMenuItem.Text = "Reporte de las mejores marcas";
            this.listarMarcasMasVendidosToolStripMenuItem.Click += new System.EventHandler(this.listarMarcasMasVendidosToolStripMenuItem_Click);
            // 
            // cAJASToolStripMenuItem
            // 
            this.cAJASToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listaDeCobrosToolStripMenuItem,
            this.listarCuotasConPagoDelDiaToolStripMenuItem});
            this.cAJASToolStripMenuItem.Image = global::CapaPresentacion.Properties.Resources.report_card;
            this.cAJASToolStripMenuItem.Name = "cAJASToolStripMenuItem";
            this.cAJASToolStripMenuItem.Size = new System.Drawing.Size(84, 25);
            this.cAJASToolStripMenuItem.Text = "CAJA";
            // 
            // listaDeCobrosToolStripMenuItem
            // 
            this.listaDeCobrosToolStripMenuItem.Font = new System.Drawing.Font("Arial Unicode MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listaDeCobrosToolStripMenuItem.Name = "listaDeCobrosToolStripMenuItem";
            this.listaDeCobrosToolStripMenuItem.Size = new System.Drawing.Size(353, 26);
            this.listaDeCobrosToolStripMenuItem.Text = "Reporte de cobros de cuotas mensual";
            this.listaDeCobrosToolStripMenuItem.Click += new System.EventHandler(this.listaDeCobrosToolStripMenuItem_Click);
            // 
            // listarCuotasConPagoDelDiaToolStripMenuItem
            // 
            this.listarCuotasConPagoDelDiaToolStripMenuItem.Font = new System.Drawing.Font("Arial Unicode MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listarCuotasConPagoDelDiaToolStripMenuItem.Name = "listarCuotasConPagoDelDiaToolStripMenuItem";
            this.listarCuotasConPagoDelDiaToolStripMenuItem.Size = new System.Drawing.Size(353, 26);
            this.listarCuotasConPagoDelDiaToolStripMenuItem.Text = "Reporte de deudas de cuotas mensual";
            this.listarCuotasConPagoDelDiaToolStripMenuItem.Click += new System.EventHandler(this.listarCuotasConPagoDelDiaToolStripMenuItem_Click);
            // 
            // FrmReporteGerencial_Buscar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(468, 244);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panel1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmReporteGerencial_Buscar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "-";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmRequisitos_Buscar_FormClosed);
            this.Load += new System.EventHandler(this.FrmRequisitos_Buscar_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cREDITOSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadoDeCreditosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cAJASToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listaDeCobrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarCuotasConPagoDelDiaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarMarcasMasVendidosToolStripMenuItem;
    }
}