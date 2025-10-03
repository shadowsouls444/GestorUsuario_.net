using MySql.Data.MySqlClient;
using RegistroUsuarios.DB;
using RegistroUsuarios.Models;
using RegistroUsuarios.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroUsuarios.Controllers
{
    internal class UserController
    {
        private readonly UserService userService = new UserService();

        public void InsertUser(User user)
        {
            bool result = userService.InsertUser(user);

            if (result)
            {
                MessageBox.Show("Se registro exitosamente");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[INFO] Usuario insertado con éxito.");
                Console.ResetColor();
            }
            else
            {
                MessageBox.Show("Ocurrio un error al registrarse");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERROR] No se pudo insertar el Usuario.");
                Console.ResetColor();
            }
        }

        public bool VerifyExistUser(string correo)
        {
            bool existe = userService.VerifyExistUser(correo);

            if (existe)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[VALIDACIÓN EMAIL] El email ya esta registrado");
                Console.ResetColor();
                return true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[VALIDACIÓN EMAIL] El email no esta registrado (disponible).");
                Console.ResetColor();
                return false;
            }
        }

        public bool LoginUser(string correo, string password)
        {
            bool loginSuccess = userService.UserLogin(correo, password);

            if (loginSuccess)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[LOGIN ÉXITO] Bienvenido");
                Console.ResetColor();
                return true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[LOGIN ERROR] Email o contraseña incorrectos.");
                Console.ResetColor();
                return false;
            }
        }

        public User GetUserByCorreo(string correo)
        {
            var user = userService.GetUserByCorreo(correo);

            if (user != null)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Usuario encontrado");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"No se encontró el usuario con login");
                Console.ResetColor();
            }

            return user;
        }
    }
}
