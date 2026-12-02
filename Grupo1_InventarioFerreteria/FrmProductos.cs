using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Grupo1_InventarioFerreteria
{
    public partial class FrmProductos : Form
    {
        private int idProductoSeleccionado = 0;

        public FrmProductos()
        {
            InitializeComponent();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            ConfigurarTooltips();
            CargarCategorias();
            CargarArbolProductos();
        }

        private void ConfigurarTooltips()
        {
            toolTip1.SetToolTip(BtnAñadir, "Registrar un nuevo producto en el inventario");
            toolTip1.SetToolTip(BtnActualizar, "Guardar cambios del producto seleccionado");
            toolTip1.SetToolTip(BtnEliminar, "Eliminar el producto seleccionado");
            toolTip1.SetToolTip(BtnLimpiar, "Limpiar campos para ingresar un producto nuevo");
            toolTip1.SetToolTip(TbxBuscar, "Escriba el nombre o categoría del producto para filtrar");
        }

        private void CargarCategorias()
        {
            CbxCategoria.Items.Clear();
            CbxCategoria.Items.AddRange(new object[] {
                "Herramientas",
                "Eléctricas",
                "Plomería",
                "Construcción",
                "Pinturas",
                "Medición",
                "Tornillería",
                "Seguridad"
            });
            if (CbxCategoria.Items.Count > 0)
                CbxCategoria.SelectedIndex = 0;
        }

        private void CargarArbolProductos(string filtro = "")
        {
            try
            {
                TviProductos.Nodes.Clear();
                string query = @"SELECT P.IdProductos, P.PDNombre, P.PDCategoria 
                                 FROM Productos P 
                                 WHERE P.PDNombre LIKE @filtro OR P.PDCategoria LIKE @filtro
                                 ORDER BY P.PDCategoria, P.PDNombre";

                SqlParameter[] parametros = {
                    new SqlParameter("@filtro", "%" + filtro.Trim() + "%")
                };

                DataTable dt = ConexionDB.EjecutarConsulta(query, parametros);

                foreach (DataRow row in dt.Rows)
                {
                    string categoria = row["PDCategoria"].ToString();
                    TreeNode nodoCat = null;

                    foreach (TreeNode n in TviProductos.Nodes)
                    {
                        if (n.Text.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                        {
                            nodoCat = n;
                            break;
                        }
                    }

                    if (nodoCat == null)
                    {
                        nodoCat = new TreeNode(categoria);
                        TviProductos.Nodes.Add(nodoCat);
                    }

                    TreeNode nodoProd = new TreeNode(row["PDNombre"].ToString());
                    nodoProd.Tag = Convert.ToInt32(row["IdProductos"]);
                    nodoCat.Nodes.Add(nodoProd);
                }

                TviProductos.ExpandAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TbxBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarArbolProductos(TbxBuscar.Text);
        }

        private void TviProductos_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null || e.Node.Tag == null)
            {
                return;
            }

            idProductoSeleccionado = Convert.ToInt32(e.Node.Tag);
            CargarDetalleProducto(idProductoSeleccionado);
        }

        private void CargarDetalleProducto(int idProducto)
        {
            try
            {
                string query = @"SELECT P.PDNombre, P.PDCategoria, P.PDPrecio, P.PDCntInventario, 
                                        ISNULL(P.PDDescripcion, '') AS PDDescripcion,
                                        PR.PVNombre,
                                        ISNULL((SELECT SUM(VTCantidad) FROM Ventas WHERE IdProductos = P.IdProductos), 0) AS TotalVendidas
                                 FROM Productos P
                                 INNER JOIN Proveedores PR ON P.IdProveedores = PR.IdProveedores
                                 WHERE P.IdProductos = @id";

                SqlParameter[] parametros = { new SqlParameter("@id", idProducto) };
                DataTable dt = ConexionDB.EjecutarConsulta(query, parametros);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    TbxNombre.Text = row["PDNombre"].ToString();

                    string cat = row["PDCategoria"].ToString();
                    if (!CbxCategoria.Items.Contains(cat))
                        CbxCategoria.Items.Add(cat);
                    CbxCategoria.SelectedItem = cat;

                    TbxProveedor.Text = row["PVNombre"].ToString();
                    TbxPrecio.Text = Convert.ToDecimal(row["PDPrecio"]).ToString("0.00", CultureInfo.InvariantCulture);
                    TbxUnidadesInventario.Text = row["PDCntInventario"].ToString();
                    TbxUnidadesVendidas.Text = row["TotalVendidas"].ToString();
                    RtbDescripcion.Text = row["PDDescripcion"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TbxPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validaciones.SoloDecimales_KeyPress(sender, e);
        }

        private void TbxPrecio_TextChanged(object sender, EventArgs e)
        {
            Validaciones.LimpiarDecimales(TbxPrecio);
        }

        private void TbxUnidadesInventario_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validaciones.SoloEnteros_KeyPress(sender, e);
        }

        private void TbxUnidadesInventario_TextChanged(object sender, EventArgs e)
        {
            Validaciones.LimpiarEnteros(TbxUnidadesInventario);
        }

        private int ObtenerOCrearProveedor(string nombreProveedor)
        {
            string queryBuscar = "SELECT IdProveedores FROM Proveedores WHERE LOWER(PVNombre) = LOWER(@nombre)";
            DataTable dt = ConexionDB.EjecutarConsulta(queryBuscar, new SqlParameter[] {
                new SqlParameter("@nombre", nombreProveedor.Trim())
            });

            if (dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0]["IdProveedores"]);

            string queryInsertar = "INSERT INTO Proveedores (PVNombre) VALUES (@nombre)";
            ConexionDB.EjecutarComando(queryInsertar, new SqlParameter[] {
                new SqlParameter("@nombre", nombreProveedor.Trim())
            });

            DataTable dtNuevo = ConexionDB.EjecutarConsulta(queryBuscar, new SqlParameter[] {
                new SqlParameter("@nombre", nombreProveedor.Trim())
            });
            return Convert.ToInt32(dtNuevo.Rows[0]["IdProveedores"]);
        }

        private bool ExisteProductoDuplicado(string nombre, int idProveedor, int excluirIdProducto)
        {
            string query = @"SELECT COUNT(*) FROM Productos 
                             WHERE LOWER(PDNombre) = LOWER(@nombre) 
                               AND IdProveedores = @idProv 
                               AND IdProductos <> @excluirId";
            SqlParameter[] parametros = {
                new SqlParameter("@nombre", nombre.Trim()),
                new SqlParameter("@idProv", idProveedor),
                new SqlParameter("@excluirId", excluirIdProducto)
            };
            int count = Convert.ToInt32(ConexionDB.EjecutarEscalar(query, parametros));
            return count > 0;
        }

        private bool ValidarCampos(out decimal precio, out int inventario)
        {
            precio = 0;
            inventario = 0;

            if (string.IsNullOrWhiteSpace(TbxNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TbxNombre.Focus();
                return false;
            }

            if (CbxCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione una categoría válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CbxCategoria.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(TbxProveedor.Text))
            {
                MessageBox.Show("Ingrese el nombre del proveedor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TbxProveedor.Focus();
                return false;
            }

            if (!decimal.TryParse(TbxPrecio.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio numérico válido mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TbxPrecio.Focus();
                return false;
            }

            if (!int.TryParse(TbxUnidadesInventario.Text, out inventario) || inventario < 0)
            {
                MessageBox.Show("Ingrese una cantidad en inventario válida (0 o mayor).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TbxUnidadesInventario.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            idProductoSeleccionado = 0;
            TviProductos.SelectedNode = null;
            TbxNombre.Clear();
            TbxProveedor.Clear();
            if (CbxCategoria.Items.Count > 0)
                CbxCategoria.SelectedIndex = 0;
            TbxPrecio.Clear();
            TbxUnidadesInventario.Clear();
            TbxUnidadesVendidas.Clear();
            RtbDescripcion.Clear();
            TbxNombre.Focus();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnAñadir_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out decimal precio, out int inventario))
                return;

            try
            {
                int idProv = ObtenerOCrearProveedor(TbxProveedor.Text);

                if (ExisteProductoDuplicado(TbxNombre.Text, idProv, 0))
                {
                    MessageBox.Show("Ya existe un producto con ese nombre para el mismo proveedor.", "Producto duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = @"INSERT INTO Productos (IdProveedores, PDNombre, PDCategoria, PDPrecio, PDCntInventario, PDDescripcion)
                                 VALUES (@idProv, @nombre, @cat, @precio, @inv, @desc)";

                SqlParameter[] parametros = {
                    new SqlParameter("@idProv", idProv),
                    new SqlParameter("@nombre", TbxNombre.Text.Trim()),
                    new SqlParameter("@cat", CbxCategoria.SelectedItem.ToString()),
                    new SqlParameter("@precio", precio),
                    new SqlParameter("@inv", inventario),
                    new SqlParameter("@desc", RtbDescripcion.Text.Trim())
                };

                ConexionDB.EjecutarComando(query, parametros);
                MessageBox.Show("Producto añadido correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarArbolProductos(TbxBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al añadir producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la lista izquierda para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(out decimal precio, out int inventario))
                return;

            try
            {
                int idProv = ObtenerOCrearProveedor(TbxProveedor.Text);

                if (ExisteProductoDuplicado(TbxNombre.Text, idProv, idProductoSeleccionado))
                {
                    MessageBox.Show("Ya existe otro producto con ese mismo nombre y proveedor.", "Producto duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = @"UPDATE Productos 
                                 SET IdProveedores = @idProv, PDNombre = @nombre, PDCategoria = @cat, 
                                     PDPrecio = @precio, PDCntInventario = @inv, PDDescripcion = @desc
                                 WHERE IdProductos = @id";

                SqlParameter[] parametros = {
                    new SqlParameter("@idProv", idProv),
                    new SqlParameter("@nombre", TbxNombre.Text.Trim()),
                    new SqlParameter("@cat", CbxCategoria.SelectedItem.ToString()),
                    new SqlParameter("@precio", precio),
                    new SqlParameter("@inv", inventario),
                    new SqlParameter("@desc", RtbDescripcion.Text.Trim()),
                    new SqlParameter("@id", idProductoSeleccionado)
                };

                ConexionDB.EjecutarComando(query, parametros);
                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarArbolProductos(TbxBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la lista izquierda para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int ventasAsociadas = Convert.ToInt32(ConexionDB.EjecutarEscalar(
                    "SELECT COUNT(*) FROM Ventas WHERE IdProductos = @id",
                    new SqlParameter[] { new SqlParameter("@id", idProductoSeleccionado) }
                ));

                if (ventasAsociadas > 0)
                {
                    MessageBox.Show("No se puede eliminar este producto porque ya tiene " + ventasAsociadas + " venta(s) registrada(s) en el historial.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("¿Está seguro de eliminar el producto seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ConexionDB.EjecutarComando(
                        "DELETE FROM Productos WHERE IdProductos = @id",
                        new SqlParameter[] { new SqlParameter("@id", idProductoSeleccionado) }
                    );
                    MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarArbolProductos(TbxBuscar.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
