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
    public partial class frmSistemas : Form
    {
        controlSistemas control = new controlSistemas();
        List<sistema> sistemas;

        public frmSistemas()
        {
            InitializeComponent();
        }

        private void frmSistemas_Load(object sender, EventArgs e)
        {
            cargarLista();
        }

        private void cargarLista()
        {
            sistemas = control.listarSistemas();
            lstbxSistemas.DataSource = null;
            lstbxSistemas.DataSource = sistemas;
            lstbxSistemas.DisplayMember = "titulo";
        }
        private void lstbxSistemas_SelectedIndexChanged(object sender, EventArgs e)
        {
            sistema s = (sistema)lstbxSistemas.SelectedItem;
            if (s != null)
            {
                tbxTitulo.Text = s.Titulo;
                tbxDescripcion.Text = s.Descripcion;
                tbxLenguaje.Text = s.Lenguaje;
                tbxTipoBD.Text = s.TipoBd;
                tbxUbicacion.Text = s.Ubicacion;
                ckbxActivo.Checked = s.Activo;
            }
        }

        private void btVolver_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            if (control.agregar(tbxTitulo.Text,tbxDescripcion.Text,tbxTipoBD.Text,tbxLenguaje.Text,tbxUbicacion.Text,ckbxActivo.Checked))
            {
                cargarLista();
                tbxTitulo.Clear();
            }
        }

        private void btEditar_Click(object sender, EventArgs e)
        {
            sistema s = (sistema)lstbxSistemas.SelectedItem;
            if (s != null)
            {
                if (control.editar(s.Id,tbxTitulo.Text, tbxDescripcion.Text, tbxTipoBD.Text, tbxLenguaje.Text, tbxUbicacion.Text, ckbxActivo.Checked))
                {
                    cargarLista();
                    tbxTitulo.Clear();
                }
            }
        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
