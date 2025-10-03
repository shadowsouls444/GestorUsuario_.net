using RegistroUsuarios.Controllers;
using RegistroUsuarios.Models;
using RegistroUsuarios.Encrypt;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RegistroUsuarios
{
    public partial class Registro : Form
    {

        private UserController userController = new UserController();

        public Registro()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtContraseña.Text == "" || txtCorreo.Text == "")
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return;
            }

            if (!chkPolitica.Checked)
            {
                MessageBox.Show("Debe aceptar la politica de tratamiento de datos");
                return;
            }

            bool verifyExistUser = userController.VerifyExistUser(txtCorreo.Text);

            if (verifyExistUser == true)
            {
                MessageBox.Show("Lo siento el usuario ya esta registrado");
                return;
            }

            string ContraseñaEncriptada = PasswordEncrypt.HashSHA256(txtContraseña.Text);

            User nuevoUsuario = new User
            {
                Nombre = txtNombre.Text,
                Correo = txtCorreo.Text,
                Contraseña = ContraseñaEncriptada
            };

            userController.InsertUser(nuevoUsuario);

            Login login = new Login();
            login.Show();

            this.Hide();
        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();

            this.Hide();
        }
    }
}
