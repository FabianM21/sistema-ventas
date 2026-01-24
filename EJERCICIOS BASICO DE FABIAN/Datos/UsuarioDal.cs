using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EjercicioObj.Entidades;

namespace Datos
{
    public class UsuarioDal
    {
        private string cadenaConexion =
            "Server=citara.testaviatur.local;Database=FABIAN;User Id=prueba_net;Password=pruebas;";

        // Crear usuario
        public void CrearUsuario(Usuario u)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open(); // Abrir conexión primero

                string sql = @"INSERT INTO Usuario
                               (Nombre, Apellido, Ciudad, Correo, Telefono, FechaNacimiento, Estado)
                               VALUES (@Nombre, @Apellido, @Ciudad, @Correo, @Telefono, @FechaNacimiento, @Estado)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", u.Apellido);
                    cmd.Parameters.AddWithValue("@Ciudad", u.Ciudad);
                    cmd.Parameters.AddWithValue("@Correo", u.Correo);
                    cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", u.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Estado", true);

                    cmd.ExecuteNonQuery(); // Ejecutar correctamente
                }
            }
        }

        // Listar usuarios
        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                string query = "SELECT * FROM Usuario"; // mismo nombre de tabla

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            Id = (int)dr["Id"],
                            Nombre = dr["Nombre"].ToString(),
                            Apellido = dr["Apellido"].ToString(),
                            Ciudad = dr["Ciudad"].ToString(),
                            Correo = dr["Correo"].ToString(),
                            Telefono = dr["Telefono"].ToString(),
                            FechaNacimiento = (DateTime)dr["FechaNacimiento"],
                            Estado = (bool)dr["Estado"]
                        });
                    }
                }
            }

            return lista;
        }

        // Actualizar usuario
        public void ActualizarUsuario(Usuario u)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                string query = @"UPDATE Usuario SET
                                    Nombre=@Nombre,
                                    Apellido=@Apellido,
                                    Ciudad=@Ciudad,
                                    Telefono=@Telefono,
                                    Correo=@Correo,
                                    FechaNacimiento=@FechaNacimiento,
                                    Estado=@Estado
                                 WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", u.Id);
                    cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", u.Apellido);
                    cmd.Parameters.AddWithValue("@Ciudad", u.Ciudad);
                    cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                    cmd.Parameters.AddWithValue("@Correo", u.Correo);
                    cmd.Parameters.AddWithValue("@FechaNacimiento", u.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Estado", u.Estado);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Eliminar usuario
        public void EliminarUsuario(int id)
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                string query = "DELETE FROM Usuario WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

