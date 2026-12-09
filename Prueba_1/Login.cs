using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Prueba_1.Interfaces.Clases;

namespace Prueba_1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void txtuser_Enter(object sender, EventArgs e)
        {
            if (txtuser.Text == "Usuario")
            {
                txtuser.Text = "";
                txtuser.ForeColor = Color.DimGray;
            }
        }

        private void txtuser_Leave(object sender, EventArgs e)
        {
            if (txtuser.Text == "")
            {
                txtuser.Text = "Usuario";
                txtuser.ForeColor = Color.Gray;
            }
        }

        private void txtpass_Enter(object sender, EventArgs e)
        {
            if (txtpass.Text == "Contraseña")
            {
                txtpass.Text = "";
                txtpass.ForeColor = Color.DimGray;
                txtpass.UseSystemPasswordChar = true;
            }
        }

        private void txtpass_Leave(object sender, EventArgs e)
        {
            if (txtpass.Text =="")
            {
                txtpass.Text = "Contraseña";
                txtpass.ForeColor = Color.Gray;
                txtpass.UseSystemPasswordChar = false;
            }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtuser.Text) && txtuser.Text != "Usuario") 
            {
                if (!string.IsNullOrWhiteSpace(txtpass.Text) && txtpass.Text != "Contraseña")
                {
                    try
                    {
                        UserDao userDao = new UserDao();
                        bool validLogin = userDao.Login(txtuser.Text.Trim(), txtpass.Text);

                        if (validLogin)
                        {
                            // Cambia 'MenuPrincipal' por el nombre de tu formulario principal
                            Form1 mainMenu = new Form1();
                            mainMenu.Show();
                            mainMenu.FormClosed += Logout;
                            this.Hide();
                        }
                        else
                        {
                            msgError("Usuario o contraseña incorrectos.\n Inténtalo de nuevo.");
                            txtpass.Text = "Contraseña";
                            txtuser.Focus();
                        }
                    }
                    catch (Exception ex)
                    {
                        msgError("Error al conectar con la base de datos:\n" + ex.Message);
                    }
                }
                else
                {
                    msgError("Ingrese su contraseña");
                    return;
                }
            }
            else
            {
                msgError("Ingrese su usuario");
                return;
            }
        }

        private void msgError(string msg)
        {
            lblError.Text = "      " + msg;
            lblError.Visible = true;
        }

        private void Logout(object sender, FormClosedEventArgs e)
        {
            txtpass.Text = "Contraseña";
            txtpass.UseSystemPasswordChar = false;
            txtuser.Text = "Usuario";
            lblError.Visible = false;
            this.Show();
            //txtuser.Focus();
        }

    }
}