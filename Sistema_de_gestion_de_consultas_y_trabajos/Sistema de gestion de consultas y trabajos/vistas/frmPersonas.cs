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
    public partial class frmPersonas : Form
    {
        public frmPersonas()
        {
            InitializeComponent();
        }

        private void btVolver_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void btEquipo_Click(object sender, EventArgs e)
        {
            frmEquipo equipo = new frmEquipo();
            equipo.Show();
            this.Hide();
        }

        private void btPuestos_Click(object sender, EventArgs e)
        {
            frmPuestos puestos = new frmPuestos();
            puestos.Show();
            this.Hide();
        }

        private void btContactos_Click(object sender, EventArgs e)
        {
            frmContactos contactos = new frmContactos();
            contactos.Show();
            this.Hide();
        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
