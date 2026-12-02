namespace Grupo1_InventarioFerreteria
{
    partial class FrmVentas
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.LviVentas = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.TbxUnidadesVendidas = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TbxUnidadesInventario = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.TbxGanancias = new System.Windows.Forms.TextBox();
            this.grpNuevaVenta = new System.Windows.Forms.GroupBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.BtnRegistrarVenta = new System.Windows.Forms.Button();
            this.TbxCantidadVenta = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.CbxProductos = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.grpNuevaVenta.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblTitulo.Location = new System.Drawing.Point(16, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(268, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Registro y Control de Ventas";
            // 
            // LviVentas
            // 
            this.LviVentas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LviVentas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.LviVentas.HideSelection = false;
            this.LviVentas.Location = new System.Drawing.Point(20, 48);
            this.LviVentas.Name = "LviVentas";
            this.LviVentas.Size = new System.Drawing.Size(290, 374);
            this.LviVentas.TabIndex = 1;
            this.LviVentas.UseCompatibleStateImageBehavior = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label1.Location = new System.Drawing.Point(328, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Unidades Vendidas";
            // 
            // TbxUnidadesVendidas
            // 
            this.TbxUnidadesVendidas.BackColor = System.Drawing.Color.White;
            this.TbxUnidadesVendidas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxUnidadesVendidas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TbxUnidadesVendidas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.TbxUnidadesVendidas.Location = new System.Drawing.Point(330, 68);
            this.TbxUnidadesVendidas.Name = "TbxUnidadesVendidas";
            this.TbxUnidadesVendidas.ReadOnly = true;
            this.TbxUnidadesVendidas.Size = new System.Drawing.Size(135, 25);
            this.TbxUnidadesVendidas.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label8.Location = new System.Drawing.Point(478, 48);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(130, 17);
            this.label8.TabIndex = 4;
            this.label8.Text = "Stock en Inventario";
            // 
            // TbxUnidadesInventario
            // 
            this.TbxUnidadesInventario.BackColor = System.Drawing.Color.White;
            this.TbxUnidadesInventario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxUnidadesInventario.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.TbxUnidadesInventario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.TbxUnidadesInventario.Location = new System.Drawing.Point(480, 68);
            this.TbxUnidadesInventario.Name = "TbxUnidadesInventario";
            this.TbxUnidadesInventario.ReadOnly = true;
            this.TbxUnidadesInventario.Size = new System.Drawing.Size(140, 25);
            this.TbxUnidadesInventario.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label2.Location = new System.Drawing.Point(328, 106);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "Ganancias Totales";
            // 
            // TbxGanancias
            // 
            this.TbxGanancias.BackColor = System.Drawing.Color.White;
            this.TbxGanancias.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxGanancias.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.TbxGanancias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.TbxGanancias.Location = new System.Drawing.Point(330, 126);
            this.TbxGanancias.Name = "TbxGanancias";
            this.TbxGanancias.ReadOnly = true;
            this.TbxGanancias.Size = new System.Drawing.Size(290, 27);
            this.TbxGanancias.TabIndex = 7;
            // 
            // grpNuevaVenta
            // 
            this.grpNuevaVenta.BackColor = System.Drawing.Color.White;
            this.grpNuevaVenta.Controls.Add(this.lblSubtotal);
            this.grpNuevaVenta.Controls.Add(this.BtnRegistrarVenta);
            this.grpNuevaVenta.Controls.Add(this.TbxCantidadVenta);
            this.grpNuevaVenta.Controls.Add(this.label4);
            this.grpNuevaVenta.Controls.Add(this.CbxProductos);
            this.grpNuevaVenta.Controls.Add(this.label3);
            this.grpNuevaVenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpNuevaVenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.grpNuevaVenta.Location = new System.Drawing.Point(330, 170);
            this.grpNuevaVenta.Name = "grpNuevaVenta";
            this.grpNuevaVenta.Size = new System.Drawing.Size(290, 252);
            this.grpNuevaVenta.TabIndex = 8;
            this.grpNuevaVenta.TabStop = false;
            this.grpNuevaVenta.Text = "Nueva Venta";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label3.Location = new System.Drawing.Point(16, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "Producto";
            // 
            // CbxProductos
            // 
            this.CbxProductos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbxProductos.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.CbxProductos.FormattingEnabled = true;
            this.CbxProductos.Location = new System.Drawing.Point(18, 50);
            this.CbxProductos.Name = "CbxProductos";
            this.CbxProductos.Size = new System.Drawing.Size(254, 24);
            this.CbxProductos.TabIndex = 1;
            this.CbxProductos.SelectedIndexChanged += new System.EventHandler(this.CbxProductos_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label4.Location = new System.Drawing.Point(16, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "Cantidad a Vender";
            // 
            // TbxCantidadVenta
            // 
            this.TbxCantidadVenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxCantidadVenta.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbxCantidadVenta.Location = new System.Drawing.Point(18, 108);
            this.TbxCantidadVenta.Name = "TbxCantidadVenta";
            this.TbxCantidadVenta.Size = new System.Drawing.Size(254, 24);
            this.TbxCantidadVenta.TabIndex = 3;
            this.TbxCantidadVenta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TbxCantidadVenta_KeyPress);
            this.TbxCantidadVenta.TextChanged += new System.EventHandler(this.TbxCantidadVenta_TextChanged);
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.lblSubtotal.Location = new System.Drawing.Point(16, 148);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(156, 19);
            this.lblSubtotal.TabIndex = 4;
            this.lblSubtotal.Text = "Total estimado: $0.00";
            // 
            // BtnRegistrarVenta
            // 
            this.BtnRegistrarVenta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.BtnRegistrarVenta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRegistrarVenta.FlatAppearance.BorderSize = 0;
            this.BtnRegistrarVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRegistrarVenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnRegistrarVenta.ForeColor = System.Drawing.Color.White;
            this.BtnRegistrarVenta.Location = new System.Drawing.Point(18, 188);
            this.BtnRegistrarVenta.Name = "BtnRegistrarVenta";
            this.BtnRegistrarVenta.Size = new System.Drawing.Size(254, 42);
            this.BtnRegistrarVenta.TabIndex = 5;
            this.BtnRegistrarVenta.Text = "Registrar Venta";
            this.BtnRegistrarVenta.UseVisualStyleBackColor = false;
            this.BtnRegistrarVenta.Click += new System.EventHandler(this.BtnRegistrarVenta_Click);
            // 
            // FrmVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(640, 442);
            this.Controls.Add(this.grpNuevaVenta);
            this.Controls.Add(this.TbxGanancias);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TbxUnidadesInventario);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.TbxUnidadesVendidas);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LviVentas);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmVentas";
            this.Text = "Ventas";
            this.Load += new System.EventHandler(this.FrmVentas_Load);
            this.grpNuevaVenta.ResumeLayout(false);
            this.grpNuevaVenta.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.ListView LviVentas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TbxUnidadesVendidas;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox TbxUnidadesInventario;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TbxGanancias;
        private System.Windows.Forms.GroupBox grpNuevaVenta;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CbxProductos;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TbxCantidadVenta;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Button BtnRegistrarVenta;
    }
}
