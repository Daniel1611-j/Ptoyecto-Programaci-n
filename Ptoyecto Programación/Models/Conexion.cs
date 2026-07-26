using System.Configuration;
using System.Data.SqlClient;

namespace Proyecto_Programación.Models
{
    public class Conexion
    {
        public SqlConnection cn;

        public Conexion()
        {
            cn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString);
        }
    }
}