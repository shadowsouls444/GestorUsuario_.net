using MySql.Data.MySqlClient;
using RegistroUsuarios.DB;
using RegistroUsuarios.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroUsuarios.Services
{
    internal class UserService
    {
        public bool InsertUser(User user)
        {
            var conexion = ConexionDB.conectar();
            bool result = false;

            try
            {
                string query = @"INSERT INTO users (Nombre, Correo, Contraseña) VALUES (@Nombre, @Correo, @Contraseña)";

                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Nombre", user.Nombre);
                    cmd.Parameters.AddWithValue("@Correo", user.Correo);
                    cmd.Parameters.AddWithValue("@Contraseña", user.Contraseña);

                    result = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al insertar usuario: " + ex.Message);
            }
            finally
            {
                ConexionDB.desconectar(conexion);
            }

            return result;
        }

        public bool VerifyExistUser(string correo)
        {
            var conexion = ConexionDB.conectar();
            bool existe = false;

            try
            {
                string query = "SELECT COUNT(*) FROM users WHERE Correo = @Correo";

                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    var count = Convert.ToInt32(cmd.ExecuteScalar());
                    existe = count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al verificar existencia del usuario: " + ex.Message);
            }
            finally
            {
                ConexionDB.desconectar(conexion);
            }

            return existe;
        }

        public bool UserLogin(string correo, string password)
        {
            var conexion = ConexionDB.conectar();
            bool loginSuccess = false;

            try
            {
                string query = @"SELECT 1 FROM users WHERE Correo = @Correo AND Contraseña = @Contraseña LIMIT 1";

                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@Correo", correo);
                    cmd.Parameters.AddWithValue("@Contraseña", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        loginSuccess = reader.Read(); // Si devuelve al menos una fila, el login es correcto
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al intentar login: " + ex.Message);
            }
            finally
            {
                ConexionDB.desconectar(conexion);
            }

            return loginSuccess;
        }

        public User GetUserByCorreo(string correo)
        {
            var conexion = ConexionDB.conectar();
            User user = null;

            try
            {
                string query = "SELECT * FROM users WHERE Correo = @correo";

                using (var cmd = new MySqlCommand(query, conexion))
                {
                    cmd.Parameters.AddWithValue("@correo", correo);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User(
                                reader["Nombre"].ToString(),
                                reader["Correo"].ToString(),
                                reader["Contraseña"].ToString()
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al buscar usuario: " + ex.Message);
            }
            finally
            {
                ConexionDB.desconectar(conexion);
            }

            return user;
        }
    }
}
