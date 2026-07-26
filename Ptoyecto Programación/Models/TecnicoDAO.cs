using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_Programación.Models
{
    public class TecnicoDAO
    {
        Conexion conexion = new Conexion();

        public List<Tecnico> Listar()
        {
            List<Tecnico> lista = new List<Tecnico>();

            SqlCommand cmd = new SqlCommand(
                "sp_ConsultarTecnicos",
                conexion.cn
            );

            cmd.CommandType = CommandType.StoredProcedure;

            conexion.cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Tecnico tecnico = new Tecnico();

                tecnico.TecnicoID =
                    int.Parse(dr["TecnicoID"].ToString());

                tecnico.Nombre =
                    dr["Nombre"].ToString();

                tecnico.Especialidad =
                    dr["Especialidad"].ToString();

                lista.Add(tecnico);
            }

            conexion.cn.Close();

            return lista;
        }

        public Tecnico ObtenerPorId(int id)
        {
            Tecnico tecnico = new Tecnico();

            SqlCommand cmd = new SqlCommand(
                "sp_ConsultarTecnicos",
                conexion.cn
            );

            cmd.CommandType = CommandType.StoredProcedure;

            conexion.cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                int tecnicoID =
                    int.Parse(dr["TecnicoID"].ToString());

                if (tecnicoID == id)
                {
                    tecnico.TecnicoID = tecnicoID;
                    tecnico.Nombre = dr["Nombre"].ToString();
                    tecnico.Especialidad =
                        dr["Especialidad"].ToString();

                    break;
                }
            }

            conexion.cn.Close();

            return tecnico;
        }

        public void Insertar(Tecnico tecnico)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_InsertarTecnico",
                conexion.cn
            );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Nombre",
                tecnico.Nombre
            );

            cmd.Parameters.AddWithValue(
                "@Especialidad",
                tecnico.Especialidad
            );

            conexion.cn.Open();
            cmd.ExecuteNonQuery();
            conexion.cn.Close();
        }

        public void Modificar(Tecnico tecnico)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_ModificarTecnico",
                conexion.cn
            );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TecnicoID",
                tecnico.TecnicoID
            );

            cmd.Parameters.AddWithValue(
                "@Nombre",
                tecnico.Nombre
            );

            cmd.Parameters.AddWithValue(
                "@Especialidad",
                tecnico.Especialidad
            );

            conexion.cn.Open();
            cmd.ExecuteNonQuery();
            conexion.cn.Close();
        }

        public void Eliminar(int id)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_EliminarTecnico",
                conexion.cn
            );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@TecnicoID",
                id
            );

            conexion.cn.Open();
            cmd.ExecuteNonQuery();
            conexion.cn.Close();
        }
    }
}