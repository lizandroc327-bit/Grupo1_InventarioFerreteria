using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Grupo1_InventarioFerreteria
{
    public partial class FrmProveedores : Form
    {
        private int idProveedorSeleccionado = 0;

        public FrmProveedores()
        {
            InitializeComponent();
        }

        private void FrmProveedores_Load(object sender, EventArgs e)
        {
            ConfigurarListViews();
            CargarProveedores();
        }

        private void ConfigurarListViews()
        {
            LviProveedores.View = View.Details;
            LviProveedores.FullRowSelect = true;
            LviProveedores.GridLines = true;
            LviProveedores.Columns.Clear();
            LviProveedores.Columns.Add("ID", 45);
            LviProveedores.Columns.Add("Proveedor", 168);

            listView2.View = View.Details;
            listView2.FullRowSelect = true;
            listView2.GridLines = true;
            listView2.Columns.Clear();
            listView2.Columns.Add("Producto", 185);
            listView2.Columns.Add("Precio", 85);
            listView2.Columns.Add("Stock", 75);
        }

        private void CargarProveedores()
        {
            try
            {
                LviProveedores.Items.Clear();
                DataTable dt = ConexionDB.EjecutarConsulta("SELECT IdProveedores, PVNombre FROM Proveedores ORDER BY PVNombre");
                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["IdProveedores"].ToString());
                    item.SubItems.Add(row["PVNombre"].ToString());
                    item.Tag = Convert.ToInt32(row["IdProveedores"]);
                    LviProveedores.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LviProveedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LviProveedores.SelectedItems.Count == 0)
            {
                return;
            }

            ListViewItem item = LviProveedores.SelectedItems[0];
            idProveedorSeleccionado = Convert.ToInt32(item.Tag);
            TbxNombre.Text = item.SubItems[1].Text;
            CargarProductosPorProveedor(idProveedorSeleccionado);
        }

        private void CargarProductosPorProveedor(int idProveedor)
        {
            try
            {
                listView2.Items.Clear();
                string query = "SELECT PDNombre, PDPrecio, PDCntInventario FROM Productos WHERE IdProveedores = @id ORDER BY PDNombre";
                SqlParameter[] parametros = { new SqlParameter("@id", idProveedor) };
                DataTable dt = ConexionDB.EjecutarConsulta(query, parametros);

                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["PDNombre"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(row["PDPrecio"]).ToString("C2"));
                    item.SubItems.Add(row["PDCntInventario"].ToString());
                    listView2.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos del proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ExisteProveedorDuplicado(string nombre, int excluirId)
        {
            string query = "SELECT COUNT(*) FROM Proveedores WHERE LOWER(PVNombre) = LOWER(@nombre) AND IdProveedores <> @id";
            int count = Convert.ToInt32(ConexionDB.EjecutarEscalar(query, new SqlParameter[] {
                new SqlParameter("@nombre", nombre.Trim()),
                new SqlParameter("@id", excluirId)
            }));
            return count > 0;
        }

        private void LimpiarCampos()
        {
            idProveedorSeleccionado = 0;
            LviProveedores.SelectedItems.Clear();
            TbxNombre.Clear();
            listView2.Items.Clear();
            TbxNombre.Focus();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbxNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del nuevo proveedor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TbxNombre.Focus();
                return;
            }

            try
            {
                if (ExisteProveedorDuplicado(TbxNombre.Text, 0))
                {
                    MessageBox.Show("Ya existe un proveedor registrado con ese nombre.", "Proveedor duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "INSERT INTO Proveedores (PVNombre) VALUES (@nombre)";
                ConexionDB.EjecutarComando(query, new SqlParameter[] {
                    new SqlParameter("@nombre", TbxNombre.Text.Trim())
                });

                MessageBox.Show("Proveedor añadido correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al añadir proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (idProveedorSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un proveedor de la lista para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TbxNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del proveedor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TbxNombre.Focus();
                return;
            }

            try
            {
                if (ExisteProveedorDuplicado(TbxNombre.Text, idProveedorSeleccionado))
                {
                    MessageBox.Show("Ya existe otro proveedor con ese nombre.", "Proveedor duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = "UPDATE Proveedores SET PVNombre = @nombre WHERE IdProveedores = @id";
                ConexionDB.EjecutarComando(query, new SqlParameter[] {
                    new SqlParameter("@nombre", TbxNombre.Text.Trim()),
                    new SqlParameter("@id", idProveedorSeleccionado)
                });

                MessageBox.Show("Proveedor actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idProveedorSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un proveedor de la lista para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int productosAsociados = Convert.ToInt32(ConexionDB.EjecutarEscalar(
                    "SELECT COUNT(*) FROM Productos WHERE IdProveedores = @id",
                    new SqlParameter[] { new SqlParameter("@id", idProveedorSeleccionado) }
                ));

                if (productosAsociados > 0)
                {
                    MessageBox.Show("No se puede eliminar este proveedor porque tiene " + productosAsociados + " producto(s) asociado(s).", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("¿Está seguro de eliminar el proveedor seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ConexionDB.EjecutarComando(
                        "DELETE FROM Proveedores WHERE IdProveedores = @id",
                        new SqlParameter[] { new SqlParameter("@id", idProveedorSeleccionado) }
                    );

                    MessageBox.Show("Proveedor eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarProveedores();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar proveedor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
