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
    public partial class frmRegistrarse : Form
    {
        public frmRegistrarse()
        {
            InitializeComponent();
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            frmIndex index = new frmIndex();
            index.Show();
            this.Hide();
        }

        private void btRegistrarse_Click(object sender, EventArgs e)
        {
            try
            {
                string user = tbxNombreUsuario.Text;
                string pass = tbxContraseña.Text;
                string confirmar = tbxConfirmarContraseña.Text;

                usuario u = new usuario(user, pass);
                controlRegistrarse control = new controlRegistrarse();

                bool ok = control.registrar(u, confirmar);

                if (ok)
                {
                    MessageBox.Show("Usuario registrado correctamente");
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Error al registrar usuario");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
