using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_Programación.Models
{
    public class EquipoDAO
    {
        Conexion conexion = new Conexion();

        public List<Equipo> Listar()
        {
            List<Equipo> lista = new List<Equipo>();

            SqlCommand cmd = new SqlCommand("sp_ConsultarEquipos", conexion.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            conexion.cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Equipo e = new Equipo();

                e.EquipoID = int.Parse(dr["EquipoID"].ToString());
                e.TipoEquipo = dr["TipoEquipo"].ToString();
                e.Modelo = dr["Modelo"].ToString();
                e.UsuarioID = int.Parse(dr["UsuarioID"].ToString());

                lista.Add(e);
            }

            conexion.cn.Close();

            return lista;
        }

        public Equipo ObtenerPorId(int id)
        {
            Equipo e = new Equipo();

            SqlCommand cmd = new SqlCommand("sp_ConsultarEquipos", conexion.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            conexion.cn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                if (int.Parse(dr["EquipoID"].ToString()) == id)
                {
                    e.EquipoID = int.Parse(dr["EquipoID"].ToString());
                    e.TipoEquipo = dr["TipoEquipo"].ToString();
                    e.Modelo = dr["Modelo"].ToString();
                    e.UsuarioID = int.Parse(dr["UsuarioID"].ToString());
                    break;
                }
            }

            conexion.cn.Close();

            return e;
        }

        public void Insertar(Equipo e)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarEquipo", conexion.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TipoEquipo", e.TipoEquipo);
            cmd.Parameters.AddWithValue("@Modelo", e.Modelo);
            cmd.Parameters.AddWithValue("@UsuarioID", e.UsuarioID);

            conexion.cn.Open();
            cmd.ExecuteNonQuery();
            conexion.cn.Close();
        }

        public void Modificar(Equipo e)
        {
            SqlCommand cmd = new SqlCommand("sp_ModificarEquipo", conexion.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EquipoID", e.EquipoID);
            cmd.Parameters.AddWithValue("@TipoEquipo", e.TipoEquipo);
            cmd.Parameters.AddWithValue("@Modelo", e.Modelo);
            cmd.Parameters.AddWithValue("@UsuarioID", e.UsuarioID);

            conexion.cn.Open();
            cmd.ExecuteNonQuery();
            conexion.cn.Close();
        }

        public void Eliminar(int id)
        {
            SqlCommand cmd = new SqlCommand("sp_EliminarEquipo", conexion.cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EquipoID", id);

            conexion.cn.Open();
            cmd.ExecuteNonQuery();
            conexion.cn.Close();
        }
    }
}