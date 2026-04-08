using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Shown(object sender, EventArgs e)
        {
            tbxNombreUsuario.Focus();
        }

        private void tbxContraseña_TextChanged(object sender, EventArgs e)
        {

        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            frmIndex salir = new frmIndex();
            salir.Show();
            this.Hide();
        }

        private void btEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                string user = tbxNombreUsuario.Text;
                string pass = tbxContraseña.Text;

                usuario u = new usuario(user, pass);
                controlLogin control = new controlLogin();

                bool ok = control.validacion(u);

                if (ok)
                {
                    frmMenu menu = new frmMenu();
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (tbxNombreUsuario.Text == "")
                        tbxNombreUsuario.Focus();
                    else
                        tbxContraseña.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void lblNombreUsuario_Click(object sender, EventArgs e)
        {

        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
