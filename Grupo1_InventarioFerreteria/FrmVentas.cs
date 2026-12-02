using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Grupo1_InventarioFerreteria
{
    public partial class FrmVentas : Form
    {
        private DataTable dtProductosDisponibles;

        public FrmVentas()
        {
            InitializeComponent();
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            ConfigurarListView();
            ActualizarTodo();
        }

        private void ConfigurarListView()
        {
            LviVentas.View = View.Details;
            LviVentas.FullRowSelect = true;
            LviVentas.GridLines = true;
            LviVentas.Columns.Clear();
            LviVentas.Columns.Add("Producto", 125);
            LviVentas.Columns.Add("Cant.", 45);
            LviVentas.Columns.Add("Total", 70);
            LviVentas.Columns.Add("Fecha", 90);
        }

        private void ActualizarTodo()
        {
            CargarVentas();
            CargarResumen();
            CargarProductosCombo();
            ActualizarSubtotal();
        }

        private void CargarVentas()
        {
            try
            {
                LviVentas.Items.Clear();
                string query = @"SELECT P.PDNombre, V.VTCantidad, V.VTGanancia, V.VTFecha
                                 FROM Ventas V
                                 INNER JOIN Productos P ON V.IdProductos = P.IdProductos
                                 ORDER BY V.VTFecha DESC";
                DataTable dt = ConexionDB.EjecutarConsulta(query);

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["PDNombre"].ToString());
                    item.SubItems.Add(row["VTCantidad"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(row["VTGanancia"]).ToString("C2"));
                    item.SubItems.Add(Convert.ToDateTime(row["VTFecha"]).ToString("dd/MM/yyyy"));
                    LviVentas.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial de ventas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarResumen()
        {
            try
            {
                string query = @"SELECT 
                                    ISNULL((SELECT SUM(VTCantidad) FROM Ventas), 0) AS TotalVendidas,
                                    ISNULL((SELECT SUM(PDCntInventario) FROM Productos), 0) AS TotalInventario,
                                    ISNULL((SELECT SUM(VTGanancia) FROM Ventas), 0) AS TotalGanancias";
                DataTable dt = ConexionDB.EjecutarConsulta(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    TbxUnidadesVendidas.Text = row["TotalVendidas"].ToString() + " uds.";
                    TbxUnidadesInventario.Text = row["TotalInventario"].ToString() + " uds.";
                    TbxGanancias.Text = Convert.ToDecimal(row["TotalGanancias"]).ToString("C2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular resumen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProductosCombo()
        {
            try
            {
                string query = @"SELECT IdProductos, PDNombre, PDPrecio, PDCntInventario,
                                        PDNombre + ' ($' + CAST(PDPrecio AS VARCHAR) + ' | Stock: ' + CAST(PDCntInventario AS VARCHAR) + ')' AS Display
                                 FROM Productos
                                 WHERE PDCntInventario > 0
                                 ORDER BY PDNombre";
                dtProductosDisponibles = ConexionDB.EjecutarConsulta(query);
                CbxProductos.DataSource = dtProductosDisponibles;
                CbxProductos.DisplayMember = "Display";
                CbxProductos.ValueMember = "IdProductos";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TbxCantidadVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validaciones.SoloEnteros_KeyPress(sender, e);
        }

        private void TbxCantidadVenta_TextChanged(object sender, EventArgs e)
        {
            Validaciones.LimpiarEnteros(TbxCantidadVenta);
            ActualizarSubtotal();
        }

        private void CbxProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarSubtotal();
        }

        private void ActualizarSubtotal()
        {
            if (CbxProductos.SelectedItem is DataRowView drv &&
                int.TryParse(TbxCantidadVenta.Text, out int cant) && cant > 0)
            {
                decimal precio = Convert.ToDecimal(drv["PDPrecio"]);
                decimal total = precio * cant;
                lblSubtotal.Text = "Total estimado: " + total.ToString("C2");
            }
            else
            {
                lblSubtotal.Text = "Total estimado: $0.00";
            }
        }

        private void BtnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (CbxProductos.SelectedValue == null)
            {
                MessageBox.Show("No hay productos con stock disponible seleccionados.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(TbxCantidadVenta.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad numérica válida mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TbxCantidadVenta.Focus();
                return;
            }

            try
            {
                int idProducto = Convert.ToInt32(CbxProductos.SelectedValue);

                object stockObj = ConexionDB.EjecutarEscalar(
                    "SELECT PDCntInventario FROM Productos WHERE IdProductos = @id",
                    new SqlParameter[] { new SqlParameter("@id", idProducto) }
                );

                int stockActual = stockObj != null ? Convert.ToInt32(stockObj) : 0;
                if (cantidad > stockActual)
                {
                    MessageBox.Show("Stock insuficiente. Solo quedan " + stockActual + " unidad(es) disponibles de este producto.", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "INSERT INTO Ventas (IdProductos, VTCantidad) VALUES (@idProd, @cant)";
                SqlParameter[] parametros = {
                    new SqlParameter("@idProd", idProducto),
                    new SqlParameter("@cant", cantidad)
                };

                ConexionDB.EjecutarComando(query, parametros);
                TbxCantidadVenta.Clear();
                ActualizarTodo();
                MessageBox.Show("Venta registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la venta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
