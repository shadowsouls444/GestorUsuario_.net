using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroUsuarios.Models
{
    internal class User
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }

        public User() { }

        public User(string Nombre, string Correo, string Contraseña) { 
            this.Nombre = Nombre;
            this.Correo = Correo;
            this.Contraseña = Contraseña;
        }
    }
}
