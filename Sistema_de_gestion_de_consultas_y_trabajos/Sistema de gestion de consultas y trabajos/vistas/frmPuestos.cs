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
    public partial class frmPuestos : Form
    {
        controlPuesto control = new controlPuesto();
        List<puesto> puestos;

        public frmPuestos()
        {
            InitializeComponent();
        }

        private void frmPuestos_Load(object sender, EventArgs e)
        {
            cargarLista();
        }

        private void cargarLista()
        {
            puestos = control.listarPuestos();
            lstbxPuestos.DataSource=null;
            lstbxPuestos.DataSource = puestos;
            lstbxPuestos.DisplayMember = "titulo";
        }

        private void lstbxPuestos_SelectedIndexChanged(object sender, EventArgs e)
        {
            puesto p = (puesto)lstbxPuestos.SelectedItem;
            if (p != null)
            {
                tbxTitulo.Text = p.Titulo;
            }
        }

        private void btVolver_Click(object sender, EventArgs e)
        {
            frmPersonas personas = new frmPersonas();
            personas.Show();
            this.Hide();
        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            if (control.agregar(tbxTitulo.Text))
            {
                cargarLista();
                tbxTitulo.Clear();
                tbxTitulo.Clear();
            }
        }

        private void btEditar_Click(object sender, EventArgs e)
        {
            puesto p = (puesto)lstbxPuestos.SelectedItem;
            if (p != null)
            {
                control.editar(p.Id, tbxTitulo.Text);
                cargarLista();
                tbxTitulo.Clear();
            }
        }

        private void btBaja_Click(object sender, EventArgs e)
        {
            puesto p = (puesto)lstbxPuestos.SelectedItem;
            if (p != null)
            {
                control.eliminar(p.Id);
                cargarLista();
                tbxTitulo.Clear();
            }
        }

        private void tbxTitulo_TextChanged(object sender, EventArgs e)
        {

        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
