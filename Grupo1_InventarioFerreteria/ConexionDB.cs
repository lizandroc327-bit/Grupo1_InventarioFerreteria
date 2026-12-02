using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Grupo1_InventarioFerreteria
{
    public class ConexionDB
    {
        private static readonly string cadena = ConfigurationManager.ConnectionStrings["ConexionFerreteria"].ConnectionString;

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }

        public static bool ProbarConexion(out string mensajeError)
        {
            mensajeError = string.Empty;
            try
            {
                using (SqlConnection con = ObtenerConexion())
                {
                    con.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }

        public static DataTable EjecutarConsulta(string query, SqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int EjecutarComando(string query, SqlParameter[] parametros = null)
        {
            using (SqlConnection con = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object EjecutarEscalar(string query, SqlParameter[] parametros = null)
        {
            using (SqlConnection con = ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);

                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
