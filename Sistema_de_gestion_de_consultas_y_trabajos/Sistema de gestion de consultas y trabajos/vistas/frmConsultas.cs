using Sistema_de_gestion_de_consultas_y_trabajos.controladores;
using Sistema_de_gestion_de_consultas_y_trabajos.modelos;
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
    public partial class frmConsultas : Form
    {
        controlConsulta control = new controlConsulta();

        private void cargarCombos()
        {
            cbxEmisor.DataSource = new modeloPersona().listarActivos();
            cbxEmisor.DisplayMember = "NombreCompleto";
            cbxEmisor.ValueMember = "Id";

            cbxReceptor.DataSource = new modeloEquipo().listarActivos();
            cbxReceptor.DisplayMember = "NombreCompleto";
            cbxReceptor.ValueMember = "Id";
        }

        private void cargarLista()
        {
            lstbxConsultas.DataSource = null;
            lstbxConsultas.DataSource = control.listar();
        }

        public frmConsultas()
        {
            InitializeComponent();
        }

        private void frmConsultas_Load(object sender, EventArgs e)
        {
            cargarCombos();
            cargarLista();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btVolver_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            consulta c = new consulta();

            c.Emisor = Convert.ToInt32(cbxEmisor.SelectedValue);
            c.Receptor = Convert.ToInt32(cbxReceptor.SelectedValue);
            c.Via = tbxVia.Text;
            c.FechaHora = dtpFechaHora.Value;
            c.Descripcion = tbxDescripcion.Text;

            int idConsulta = control.agregar(c);

            if (idConsulta > 0)
            {
                DialogResult r = MessageBox.Show(
                    "¿Desea crear un trabajo?",
                    "Nuevo trabajo",
                    MessageBoxButtons.YesNo);

                if (r == DialogResult.Yes)
                {
                    frmTrabajos frm = new frmTrabajos(idConsulta);
                    frm.Show();
                    this.Hide();
                }

                cargarLista();
            }
        }

        private void btEditar_Click(object sender, EventArgs e)
        {
            if (lstbxConsultas.SelectedItem == null)
                return;

            consulta c = (consulta)lstbxConsultas.SelectedItem;

            c.Emisor = Convert.ToInt32(cbxEmisor.SelectedValue);
            c.Receptor = Convert.ToInt32(cbxReceptor.SelectedValue);
            c.Via = tbxVia.Text;
            c.FechaHora = dtpFechaHora.Value;
            c.Descripcion = tbxDescripcion.Text;

            if (control.editar(c))
            {
                cargarLista();
            }
        }

        private void lstbxConsultas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbxConsultas.SelectedItem == null)
                return;

            consulta c = (consulta)lstbxConsultas.SelectedItem;

            cbxEmisor.SelectedValue = c.Emisor;
            cbxReceptor.SelectedValue = c.Receptor;
            tbxVia.Text = c.Via;
            dtpFechaHora.Value = c.FechaHora;
            tbxDescripcion.Text = c.Descripcion;
        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
