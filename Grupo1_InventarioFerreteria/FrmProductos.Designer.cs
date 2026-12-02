namespace Grupo1_InventarioFerreteria
{
    partial class FrmProductos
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
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.TbxBuscar = new System.Windows.Forms.TextBox();
            this.TviProductos = new System.Windows.Forms.TreeView();
            this.label1 = new System.Windows.Forms.Label();
            this.TbxNombre = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.CbxCategoria = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.TbxProveedor = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TbxPrecio = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TbxUnidadesInventario = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.TbxUnidadesVendidas = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.RtbDescripcion = new System.Windows.Forms.RichTextBox();
            this.BtnAñadir = new System.Windows.Forms.Button();
            this.BtnActualizar = new System.Windows.Forms.Button();
            this.BtnEliminar = new System.Windows.Forms.Button();
            this.BtnLimpiar = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblTitulo.Location = new System.Drawing.Point(16, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(218, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión de Productos";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblBuscar.Location = new System.Drawing.Point(18, 48);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(113, 15);
            this.lblBuscar.TabIndex = 1;
            this.lblBuscar.Text = "Buscar producto:";
            // 
            // TbxBuscar
            // 
            this.TbxBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxBuscar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbxBuscar.Location = new System.Drawing.Point(20, 66);
            this.TbxBuscar.Name = "TbxBuscar";
            this.TbxBuscar.Size = new System.Drawing.Size(220, 24);
            this.TbxBuscar.TabIndex = 2;
            this.TbxBuscar.TextChanged += new System.EventHandler(this.TbxBuscar_TextChanged);
            // 
            // TviProductos
            // 
            this.TviProductos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TviProductos.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TviProductos.Location = new System.Drawing.Point(20, 96);
            this.TviProductos.Name = "TviProductos";
            this.TviProductos.Size = new System.Drawing.Size(220, 326);
            this.TviProductos.TabIndex = 3;
            this.TviProductos.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TviProductos_AfterSelect);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label1.Location = new System.Drawing.Point(260, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nombre";
            // 
            // TbxNombre
            // 
            this.TbxNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxNombre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbxNombre.Location = new System.Drawing.Point(263, 67);
            this.TbxNombre.Name = "TbxNombre";
            this.TbxNombre.Size = new System.Drawing.Size(185, 24);
            this.TbxNombre.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label3.Location = new System.Drawing.Point(464, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 17);
            this.label3.TabIndex = 6;
            this.label3.Text = "Categoría";
            // 
            // CbxCategoria
            // 
            this.CbxCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbxCategoria.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.CbxCategoria.FormattingEnabled = true;
            this.CbxCategoria.Location = new System.Drawing.Point(467, 67);
            this.CbxCategoria.Name = "CbxCategoria";
            this.CbxCategoria.Size = new System.Drawing.Size(165, 24);
            this.CbxCategoria.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label6.Location = new System.Drawing.Point(260, 106);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 17);
            this.label6.TabIndex = 8;
            this.label6.Text = "Proveedor";
            // 
            // TbxProveedor
            // 
            this.TbxProveedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxProveedor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbxProveedor.Location = new System.Drawing.Point(263, 125);
            this.TbxProveedor.Name = "TbxProveedor";
            this.TbxProveedor.Size = new System.Drawing.Size(185, 24);
            this.TbxProveedor.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label4.Location = new System.Drawing.Point(464, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 17);
            this.label4.TabIndex = 10;
            this.label4.Text = "Precio ($)";
            // 
            // TbxPrecio
            // 
            this.TbxPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxPrecio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbxPrecio.Location = new System.Drawing.Point(467, 125);
            this.TbxPrecio.Name = "TbxPrecio";
            this.TbxPrecio.Size = new System.Drawing.Size(165, 24);
            this.TbxPrecio.TabIndex = 11;
            this.TbxPrecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TbxPrecio_KeyPress);
            this.TbxPrecio.TextChanged += new System.EventHandler(this.TbxPrecio_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label8.Location = new System.Drawing.Point(260, 164);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(154, 17);
            this.label8.TabIndex = 12;
            this.label8.Text = "Cantidad en Inventario";
            // 
            // TbxUnidadesInventario
            // 
            this.TbxUnidadesInventario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxUnidadesInventario.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbxUnidadesInventario.Location = new System.Drawing.Point(263, 183);
            this.TbxUnidadesInventario.Name = "TbxUnidadesInventario";
            this.TbxUnidadesInventario.Size = new System.Drawing.Size(185, 24);
            this.TbxUnidadesInventario.TabIndex = 13;
            this.TbxUnidadesInventario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TbxUnidadesInventario_KeyPress);
            this.TbxUnidadesInventario.TextChanged += new System.EventHandler(this.TbxUnidadesInventario_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label7.Location = new System.Drawing.Point(464, 164);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(103, 17);
            this.label7.TabIndex = 14;
            this.label7.Text = "Total Vendidas";
            // 
            // TbxUnidadesVendidas
            // 
            this.TbxUnidadesVendidas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.TbxUnidadesVendidas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbxUnidadesVendidas.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TbxUnidadesVendidas.Location = new System.Drawing.Point(467, 183);
            this.TbxUnidadesVendidas.Name = "TbxUnidadesVendidas";
            this.TbxUnidadesVendidas.ReadOnly = true;
            this.TbxUnidadesVendidas.Size = new System.Drawing.Size(165, 24);
            this.TbxUnidadesVendidas.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.label2.Location = new System.Drawing.Point(260, 224);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 17);
            this.label2.TabIndex = 16;
            this.label2.Text = "Descripción";
            // 
            // RtbDescripcion
            // 
            this.RtbDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RtbDescripcion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.RtbDescripcion.Location = new System.Drawing.Point(263, 244);
            this.RtbDescripcion.Name = "RtbDescripcion";
            this.RtbDescripcion.Size = new System.Drawing.Size(369, 120);
            this.RtbDescripcion.TabIndex = 17;
            this.RtbDescripcion.Text = "";
            // 
            // BtnAñadir
            // 
            this.BtnAñadir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.BtnAñadir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnAñadir.FlatAppearance.BorderSize = 0;
            this.BtnAñadir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAñadir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.BtnAñadir.ForeColor = System.Drawing.Color.White;
            this.BtnAñadir.Location = new System.Drawing.Point(263, 384);
            this.BtnAñadir.Name = "BtnAñadir";
            this.BtnAñadir.Size = new System.Drawing.Size(86, 38);
            this.BtnAñadir.TabIndex = 18;
            this.BtnAñadir.Text = "Añadir";
            this.BtnAñadir.UseVisualStyleBackColor = false;
            this.BtnAñadir.Click += new System.EventHandler(this.BtnAñadir_Click);
            // 
            // BtnActualizar
            // 
            this.BtnActualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.BtnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnActualizar.FlatAppearance.BorderSize = 0;
            this.BtnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnActualizar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.BtnActualizar.ForeColor = System.Drawing.Color.White;
            this.BtnActualizar.Location = new System.Drawing.Point(357, 384);
            this.BtnActualizar.Name = "BtnActualizar";
            this.BtnActualizar.Size = new System.Drawing.Size(90, 38);
            this.BtnActualizar.TabIndex = 19;
            this.BtnActualizar.Text = "Actualizar";
            this.BtnActualizar.UseVisualStyleBackColor = false;
            this.BtnActualizar.Click += new System.EventHandler(this.BtnActualizar_Click);
            // 
            // BtnEliminar
            // 
            this.BtnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.BtnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEliminar.FlatAppearance.BorderSize = 0;
            this.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEliminar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.BtnEliminar.ForeColor = System.Drawing.Color.White;
            this.BtnEliminar.Location = new System.Drawing.Point(455, 384);
            this.BtnEliminar.Name = "BtnEliminar";
            this.BtnEliminar.Size = new System.Drawing.Size(84, 38);
            this.BtnEliminar.TabIndex = 20;
            this.BtnEliminar.Text = "Eliminar";
            this.BtnEliminar.UseVisualStyleBackColor = false;
            this.BtnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // BtnLimpiar
            // 
            this.BtnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.BtnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLimpiar.FlatAppearance.BorderSize = 0;
            this.BtnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.BtnLimpiar.ForeColor = System.Drawing.Color.White;
            this.BtnLimpiar.Location = new System.Drawing.Point(547, 384);
            this.BtnLimpiar.Name = "BtnLimpiar";
            this.BtnLimpiar.Size = new System.Drawing.Size(85, 38);
            this.BtnLimpiar.TabIndex = 21;
            this.BtnLimpiar.Text = "Limpiar";
            this.BtnLimpiar.UseVisualStyleBackColor = false;
            this.BtnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // FrmProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(654, 442);
            this.Controls.Add(this.BtnLimpiar);
            this.Controls.Add(this.BtnEliminar);
            this.Controls.Add(this.BtnActualizar);
            this.Controls.Add(this.BtnAñadir);
            this.Controls.Add(this.RtbDescripcion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TbxUnidadesVendidas);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.TbxUnidadesInventario);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.TbxPrecio);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TbxProveedor);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.CbxCategoria);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TbxNombre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TviProductos);
            this.Controls.Add(this.TbxBuscar);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmProductos";
            this.Text = "Productos";
            this.Load += new System.EventHandler(this.FrmProductos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox TbxBuscar;
        private System.Windows.Forms.TreeView TviProductos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TbxNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CbxCategoria;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TbxProveedor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TbxPrecio;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox TbxUnidadesInventario;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox TbxUnidadesVendidas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox RtbDescripcion;
        private System.Windows.Forms.Button BtnAñadir;
        private System.Windows.Forms.Button BtnActualizar;
        private System.Windows.Forms.Button BtnEliminar;
        private System.Windows.Forms.Button BtnLimpiar;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
