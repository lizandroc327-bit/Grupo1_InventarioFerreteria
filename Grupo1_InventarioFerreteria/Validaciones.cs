using System.Text;
using System.Windows.Forms;

namespace Grupo1_InventarioFerreteria
{
    public static class Validaciones
    {
        public static void SoloEnteros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static void SoloDecimales_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar == '.' && txt != null && !txt.Text.Contains("."))
            {
                return;
            }

            e.Handled = true;
        }

        public static void LimpiarEnteros(TextBox txt)
        {
            if (txt == null || string.IsNullOrEmpty(txt.Text)) return;

            StringBuilder sb = new StringBuilder();
            foreach (char c in txt.Text)
            {
                if (char.IsDigit(c))
                    sb.Append(c);
            }

            if (txt.Text != sb.ToString())
            {
                int pos = txt.SelectionStart;
                txt.Text = sb.ToString();
                txt.SelectionStart = pos > txt.Text.Length ? txt.Text.Length : pos;
            }
        }

        public static void LimpiarDecimales(TextBox txt)
        {
            if (txt == null || string.IsNullOrEmpty(txt.Text)) return;

            StringBuilder sb = new StringBuilder();
            bool tienePunto = false;
            foreach (char c in txt.Text)
            {
                if (char.IsDigit(c))
                {
                    sb.Append(c);
                }
                else if (c == '.' && !tienePunto)
                {
                    sb.Append(c);
                    tienePunto = true;
                }
            }

            if (txt.Text != sb.ToString())
            {
                int pos = txt.SelectionStart;
                txt.Text = sb.ToString();
                txt.SelectionStart = pos > txt.Text.Length ? txt.Text.Length : pos;
            }
        }
    }
}
