using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Proyecto_Programación.Models
{
    public class UsuarioDAO
    {
        private readonly string conexion =
            System.Configuration.ConfigurationManager
            .ConnectionStrings["ConexionBD"]
            .ConnectionString;

        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_ConsultarUsuarios", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Usuario usuario = new Usuario
                        {
                            UsuarioID = Convert.ToInt32(dr["UsuarioID"]),
                            Nombre = dr["Nombre"].ToString(),
                            CorreoElectronico = dr["CorreoElectronico"].ToString(),
                            Telefono = dr["Telefono"].ToString()
                        };

                        lista.Add(usuario);
                    }
                }
            }

            return lista;
        }

        public Usuario ObtenerPorId(int id)
        {
            Usuario usuario = null;

            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_ConsultarUsuarios", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int usuarioID = Convert.ToInt32(dr["UsuarioID"]);

                        if (usuarioID == id)
                        {
                            usuario = new Usuario
                            {
                                UsuarioID = usuarioID,
                                Nombre = dr["Nombre"].ToString(),
                                CorreoElectronico = dr["CorreoElectronico"].ToString(),
                                Telefono = dr["Telefono"].ToString()
                            };

                            break;
                        }
                    }
                }
            }

            return usuario;
        }

        public bool Insertar(Usuario usuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_InsertarUsuario", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                    .Value = usuario.Nombre;

                cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100)
                    .Value = usuario.CorreoElectronico ?? "";

                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20)
                    .Value = usuario.Telefono ?? "";

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Modificar(Usuario usuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_ModificarUsuario", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@UsuarioID", SqlDbType.Int)
                    .Value = usuario.UsuarioID;

                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100)
                    .Value = usuario.Nombre;

                cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100)
                    .Value = usuario.CorreoElectronico ?? "";

                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20)
                    .Value = usuario.Telefono ?? "";

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@UsuarioID", SqlDbType.Int)
                    .Value = id;

                cn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}