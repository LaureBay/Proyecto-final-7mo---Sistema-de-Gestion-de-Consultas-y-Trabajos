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
    public partial class frmContactos : Form
    {
        controlContacto control = new controlContacto();
        public frmContactos()
        {
            InitializeComponent();
        }

        private void frmContacto_Load(object sender, EventArgs e)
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
            lstbxContactos.SelectedIndexChanged -= lstbxContactos_SelectedIndexChanged;

            lstbxContactos.DataSource = null;
            lstbxContactos.DataSource = control.listar();

            lstbxContactos.SelectedIndexChanged += lstbxContactos_SelectedIndexChanged;
        }

        private void btVolver_Click(object sender, EventArgs e)
        {
            frmPersonas personas = new frmPersonas();
            personas.Show();
            this.Hide();
        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            contacto ct = new contacto();

            ct.Nombre = tbxNombre.Text;
            ct.Apellido = tbxApellido.Text;

            ct.Dni = string.IsNullOrWhiteSpace(tbxDNI.Text) ? (int?)null : Convert.ToInt32(tbxDNI.Text);

            ct.Telefono = tbxTelefono.Text;
            ct.Mail = tbxMail.Text;
            ct.IdPuesto = Convert.ToInt32(cbxPuesto.SelectedValue);
            ct.Activo = ckbxActivo.Checked;

            if (control.agregar(ct))
            {
                MessageBox.Show("Contacto agregado correctamente");
                cargarLista();
            }
            else
            {
                MessageBox.Show("Error al agregar");
            }
        }

        private void btEditar_Click(object sender, EventArgs e)
        {
            if (lstbxContactos.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un contacto primero.");
                return;
            }

            contacto ct = (contacto) lstbxContactos.SelectedItem;

            ct.Nombre = tbxNombre.Text;
            ct.Apellido = tbxApellido.Text;
            ct.Dni = string.IsNullOrWhiteSpace(tbxDNI.Text) ? (int?)null : Convert.ToInt32(tbxDNI.Text);

            ct.Telefono = tbxTelefono.Text;
            ct.Mail = tbxMail.Text;
            ct.IdPuesto = Convert.ToInt32(cbxPuesto.SelectedValue);
            ct.Activo = ckbxActivo.Checked;

            if (control.editar(ct))
            {
                MessageBox.Show("Contacto editado correctamente");
                cargarLista();
            }
            else
            {
                MessageBox.Show("Error al editar");
            }
        }

        private void lstbxContactos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbxContactos.SelectedItem == null) return;

            contacto ct = (contacto)lstbxContactos.SelectedItem;

            tbxNombre.Text = ct.Nombre;
            tbxApellido.Text = ct.Apellido;
            tbxDNI.Text = ct.Dni?.ToString() ?? "";
            tbxTelefono.Text = ct.Telefono;
            tbxMail.Text = ct.Mail;
            cbxPuesto.SelectedValue = ct.IdPuesto;
            ckbxActivo.Checked = ct.Activo;
        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
