using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Grupo1_InventarioFerreteria
{
    public partial class FrmLogin : Form
    {
        public string NombreUsuario { get; private set; }
        public string RolUsuario { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Campos requeridos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            try
            {
                string query = @"SELECT NombreCompleto, Rol 
                                 FROM Usuarios 
                                 WHERE Usuario = @usuario AND Contrasena = @contrasena";

                SqlParameter[] parametros = {
                    new SqlParameter("@usuario", usuario),
                    new SqlParameter("@contrasena", contrasena)
                };

                DataTable dt = ConexionDB.EjecutarConsulta(query, parametros);

                if (dt.Rows.Count > 0)
                {
                    NombreUsuario = dt.Rows[0]["NombreCompleto"].ToString();
                    RolUsuario = dt.Rows[0]["Rol"].ToString();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos:\n" + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}