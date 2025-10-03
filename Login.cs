using RegistroUsuarios.Controllers;
using RegistroUsuarios.Encrypt;
using RegistroUsuarios.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace RegistroUsuarios
{
    public partial class Login : Form
    {

        private UserController userController = new UserController();

        public Login()
        {
            InitializeComponent();
        }

        private void lblNewAccount_Click(object sender, EventArgs e)
        {
            Registro registro = new Registro();
            registro.Show();

            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if ( txtContraseña.Text == "" || txtCorreo.Text == "")
            {
                MessageBox.Show("Porfavor ingrese todos los campos");
                return;
            }

            string ContraseñaEncriptada = PasswordEncrypt.HashSHA256(txtContraseña.Text);

            bool login = userController.LoginUser(txtCorreo.Text, ContraseñaEncriptada);

            if (login == true)
            {
                MessageBox.Show("Login exitoso Bienvenido !!!!");
            } else
            {
                MessageBox.Show("Datos incorrectos");
            }
        }
    }
}
