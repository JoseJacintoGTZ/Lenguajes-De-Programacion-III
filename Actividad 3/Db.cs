using System.Data;
using System.Data.SqlClient;

namespace Actividad_3_CRUD
{
    public static class Db
    {
        private static readonly string cadena =
            @"Server=localhost\SQLEXPRESS;Database=Zapateria;Trusted_Connection=True;TrustServerCertificate=True;";

        public static DataTable Consultar(string sql, params SqlParameter[] p)
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(p);
                var tabla = new DataTable();
                new SqlDataAdapter(cmd).Fill(tabla);
                return tabla;
            }
        }

        public static int Ejecutar(string sql, params SqlParameter[] p)
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(p);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}