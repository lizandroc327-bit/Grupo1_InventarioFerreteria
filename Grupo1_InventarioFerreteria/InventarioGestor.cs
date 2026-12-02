using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Grupo1_InventarioFerreteria
{
    public partial class InventarioGestor : Form
    {
        public InventarioGestor()
        {
            InitializeComponent();
        }

        private void InventarioGestor_Load(object sender, EventArgs e)
        {
            lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            VerificarConexion();
        }

        private void VerificarConexion()
        {
            if (ConexionDB.ProbarConexion(out string error))
            {
                lblEstadoConexion.Text = "● Conectado a SQL Server (FerreteriaDB)";
                lblEstadoConexion.ForeColor = Color.FromArgb(25, 135, 84);
            }
            else
            {
                lblEstadoConexion.Text = "● Sin conexión a la base de datos";
                lblEstadoConexion.ForeColor = Color.FromArgb(220, 53, 69);
                MessageBox.Show("No se pudo conectar a SQL Server:\n" + error, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void timerReloj_Tick(object sender, EventArgs e)
        {
            lblFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void AbrirFormularioUnico<T>() where T : Form, new()
        {
            Form formularioAbierto = this.MdiChildren.FirstOrDefault(f => f is T);
            if (formularioAbierto != null)
            {
                if (formularioAbierto.WindowState == FormWindowState.Minimized)
                    formularioAbierto.WindowState = FormWindowState.Normal;
                formularioAbierto.BringToFront();
                formularioAbierto.Focus();
            }
            else
            {
                T nuevoForm = new T();
                nuevoForm.MdiParent = this;
                nuevoForm.StartPosition = FormStartPosition.CenterScreen;
                nuevoForm.Show();
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir del sistema?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void MitProductos_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmProductos>();
        }

        private void MitPrveedores_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmProveedores>();
        }

        private void MitVentas_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmVentas>();
        }
    }
}
