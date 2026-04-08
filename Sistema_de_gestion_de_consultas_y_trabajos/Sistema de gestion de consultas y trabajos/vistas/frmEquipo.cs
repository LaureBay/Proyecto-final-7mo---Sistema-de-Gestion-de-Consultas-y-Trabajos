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
    public partial class frmEquipo : Form
    {
        public frmEquipo()
        {
            InitializeComponent();
        }

        controlEquipo control = new controlEquipo();

        private void frmEquipo_Load(object sender, EventArgs e)
        {
            cargarPuestos();
            cargarLista();
        }

        private void cargarPuestos()
        {
            modeloPuesto mp = new modeloPuesto();

            cbxPuesto.DataSource = mp.listar();
            cbxPuesto.DisplayMember = "Titulo";
            cbxPuesto.ValueMember = "Id";
        }

        private void cargarLista()
        {
            lstbxEquipo.SelectedIndexChanged -= lstbxEquipo_SelectedIndexChanged;
            lstbxEquipo.DataSource = null;
            lstbxEquipo.DataSource = control.listar();
            lstbxEquipo.SelectedIndexChanged += lstbxEquipo_SelectedIndexChanged;
        }

        private void btVolver_Click(object sender, EventArgs e)
        {
            frmPersonas personas = new frmPersonas();
            personas.Show();
            this.Hide();
        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            equipo eq = new equipo();

            eq.Nombre = tbxNombre.Text;
            eq.Apellido = tbxApellido.Text;
            if (string.IsNullOrWhiteSpace(tbxDNI.Text))
            {
                eq.Dni = null;
            }
            else
            {
                eq.Dni = Convert.ToInt32(tbxDNI.Text);
            }
            eq.Telefono = tbxTelefono.Text;
            eq.Mail = tbxMail.Text;
            eq.IdPuesto = Convert.ToInt32(cbxPuesto.SelectedValue);
            eq.Activo = ckbxActivo.Checked;

            if (control.agregar(eq))
            {
                MessageBox.Show("Equipo agregado correctamente");
                cargarLista();
            }
            else
            {
                MessageBox.Show("Error al agregar");
            }
        }

        private void cbxPuesto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btEditar_Click(object sender, EventArgs e)
        {
            if (lstbxEquipo.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un miembro del equipo primero.");
                return;
            }

            equipo eq = (equipo)lstbxEquipo.SelectedItem;

            eq.Nombre = tbxNombre.Text;
            eq.Apellido = tbxApellido.Text;
            eq.Dni = Convert.ToInt32(tbxDNI.Text);
            eq.Telefono = tbxTelefono.Text;
            eq.Mail = tbxMail.Text;
            eq.IdPuesto = Convert.ToInt32(cbxPuesto.SelectedValue);
            eq.Activo = ckbxActivo.Checked;

            if (control.editar(eq))
            {
                MessageBox.Show("Editado correctamente");
                cargarLista();
            }
            else
            {
                MessageBox.Show("Error al editar");
            }
        }

        private void lstbxEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbxEquipo.SelectedItem == null) return;

            equipo eq = (equipo)lstbxEquipo.SelectedItem;
            tbxNombre.Text = eq.Nombre;
            tbxApellido.Text = eq.Apellido;
            tbxDNI.Text = eq.Dni.ToString() ?? "";
            tbxTelefono.Text = eq.Telefono;
            tbxMail.Text = eq.Mail;
            cbxPuesto.SelectedValue = eq.IdPuesto;
            ckbxActivo.Checked = eq.Activo;
        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
