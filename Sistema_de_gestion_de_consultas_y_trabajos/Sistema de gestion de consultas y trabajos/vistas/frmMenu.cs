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
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void btSistemas_Click(object sender, EventArgs e)
        {
            frmSistemas sistemas = new frmSistemas();
            sistemas.Show();
            this.Hide();
        }

        private void btConsultas_Click(object sender, EventArgs e)
        {
            frmConsultas consultas = new frmConsultas();
            consultas.Show();
            this.Hide();
        }

        private void btTrabajos_Click(object sender, EventArgs e)
        {
            frmTrabajos trabajos = new frmTrabajos();
            trabajos.Show();
            this.Hide();
        }

        private void btPersonas_Click(object sender, EventArgs e)
        {
            frmPersonas personas = new frmPersonas();
            personas.Show();
            this.Hide();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {

        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
