namespace Grupo1_InventarioFerreteria
{
    partial class InventarioGestor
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.MitProductos = new System.Windows.Forms.ToolStripMenuItem();
            this.MitPrveedores = new System.Windows.Forms.ToolStripMenuItem();
            this.MitVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblEstadoConexion = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblFechaHora = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerReloj = new System.Windows.Forms.Timer(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MitProductos,
            this.MitPrveedores,
            this.MitVentas,
            this.salirToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(10, 4, 0, 4);
            this.menuStrip.Size = new System.Drawing.Size(960, 31);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // MitProductos
            // 
            this.MitProductos.ForeColor = System.Drawing.Color.White;
            this.MitProductos.Image = global::Grupo1_InventarioFerreteria.Properties.Resources.List;
            this.MitProductos.Name = "MitProductos";
            this.MitProductos.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.MitProductos.Size = new System.Drawing.Size(111, 23);
            this.MitProductos.Text = "&Productos";
            this.MitProductos.Click += new System.EventHandler(this.MitProductos_Click);
            // 
            // MitPrveedores
            // 
            this.MitPrveedores.ForeColor = System.Drawing.Color.White;
            this.MitPrveedores.Image = global::Grupo1_InventarioFerreteria.Properties.Resources.Proverbs;
            this.MitPrveedores.Name = "MitPrveedores";
            this.MitPrveedores.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.MitPrveedores.Size = new System.Drawing.Size(124, 23);
            this.MitPrveedores.Text = "&Proveedores";
            this.MitPrveedores.Click += new System.EventHandler(this.MitPrveedores_Click);
            // 
            // MitVentas
            // 
            this.MitVentas.ForeColor = System.Drawing.Color.White;
            this.MitVentas.Image = global::Grupo1_InventarioFerreteria.Properties.Resources.Venta;
            this.MitVentas.Name = "MitVentas";
            this.MitVentas.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.MitVentas.Size = new System.Drawing.Size(90, 23);
            this.MitVentas.Text = "&Ventas";
            this.MitVentas.Click += new System.EventHandler(this.MitVentas_Click);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.salirToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(190)))), ((int)(((byte)(190)))));
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(58, 23);
            this.salirToolStripMenuItem.Text = "&Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.statusStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblEstadoConexion,
            this.lblFechaHora});
            this.statusStrip.Location = new System.Drawing.Point(0, 588);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(960, 24);
            this.statusStrip.TabIndex = 2;
            // 
            // lblEstadoConexion
            // 
            this.lblEstadoConexion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstadoConexion.Name = "lblEstadoConexion";
            this.lblEstadoConexion.Size = new System.Drawing.Size(800, 19);
            this.lblEstadoConexion.Spring = true;
            this.lblEstadoConexion.Text = "Verificando conexión a SQL Server...";
            this.lblEstadoConexion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFechaHora
            // 
            this.lblFechaHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblFechaHora.Name = "lblFechaHora";
            this.lblFechaHora.Size = new System.Drawing.Size(145, 19);
            this.lblFechaHora.Text = "00/00/0000 00:00:00";
            // 
            // timerReloj
            // 
            this.timerReloj.Enabled = true;
            this.timerReloj.Interval = 1000;
            this.timerReloj.Tick += new System.EventHandler(this.timerReloj_Tick);
            // 
            // InventarioGestor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 612);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "InventarioGestor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestor de Inventario - Ferretería";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.InventarioGestor_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem MitProductos;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MitPrveedores;
        private System.Windows.Forms.ToolStripMenuItem MitVentas;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblEstadoConexion;
        private System.Windows.Forms.ToolStripStatusLabel lblFechaHora;
        private System.Windows.Forms.Timer timerReloj;
    }
}
