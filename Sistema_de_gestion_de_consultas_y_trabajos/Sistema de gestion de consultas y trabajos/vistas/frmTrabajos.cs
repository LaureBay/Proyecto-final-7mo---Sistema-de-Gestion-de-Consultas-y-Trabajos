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
    public partial class frmTrabajos : Form
    {
        controlTrabajo control = new controlTrabajo();
        private int? idConsultaRecibida = null;

        public frmTrabajos()
        {
            InitializeComponent();
        }

        public frmTrabajos(int idConsulta)
        {
            InitializeComponent();
            idConsultaRecibida = idConsulta;
        }

        private void cargarLista()
        {
            lstbxTrabajos.DataSource = null;
            lstbxTrabajos.DataSource = control.listar();
        }

        private void cargarSistemas()
        {
            controlSistemas cs = new controlSistemas();
            List<sistema> lista = cs.listarSistemas();

            lista.Insert(0, new sistema { Id = 0, Titulo = "Sin sistema" });

            cbxSistema.DataSource = lista;
            cbxSistema.DisplayMember = "Titulo";
            cbxSistema.ValueMember = "Id";
            cbxSistema.SelectedIndex = 0;
        }

        private void cargarResponsables()
        {
            modeloEquipo me = new modeloEquipo();
            List<equipo> lista = me.listarActivos();
            cklstbxResponsables.Items.Clear();

            foreach (var eq in lista)
                cklstbxResponsables.Items.Add(eq);
        }

        private void cargarCombosFijos()
        {
            cbxPrioridad.Items.Clear();
            cbxPrioridad.Items.AddRange(new string[] { "Alto", "Medio", "Bajo" });
            cbxPrioridad.SelectedIndex = 1;

            cbxEstado.Items.Clear();
            cbxEstado.Items.AddRange(new string[] { "Pendiente", "En proceso", "Resuelto" });
            cbxEstado.SelectedIndex = 0;
        }

        private void trabajos_Load(object sender, EventArgs e)
        {
            cargarLista();
            cargarSistemas();
            cargarResponsables();
            cargarCombosFijos();

            dtpFechaInicio.ShowCheckBox = true;
            dtpFechaLimite.ShowCheckBox = true;
            dtpFechaFin.ShowCheckBox = true;
        }

        private void btVolver_Click(object sender, EventArgs e)
        {
            frmMenu menu = new frmMenu();
            menu.Show();
            this.Hide();
        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            trabajo t = new trabajo();

            t.Descripcion = tbxDescripcion.Text;
            t.Prioridad = cbxPrioridad.Text;
            t.Estado = cbxEstado.Text;

            if (idConsultaRecibida.HasValue)
            {
                t.Consulta = idConsultaRecibida.Value;
            }

            if (cbxSistema.SelectedValue != null &&
                Convert.ToInt32(cbxSistema.SelectedValue) != 0)
            {
                t.Sistema = Convert.ToInt32(cbxSistema.SelectedValue);
            }
            else
            {
                t.Sistema = null;
            }

            if (dtpFechaInicio.Checked)
                t.FechaInicio = dtpFechaInicio.Value;
            else
                t.FechaInicio = null;

            if (dtpFechaLimite.Checked)
                t.FechaLimite = dtpFechaLimite.Value;
            else
                t.FechaLimite = null;

            if (dtpFechaFin.Checked)
                t.FechaFin = dtpFechaFin.Value;
            else
                t.FechaFin = null;

            List<int> responsables = new List<int>();

            foreach (var item in cklstbxResponsables.CheckedItems)
            {
                equipo eq = (equipo)item;
                responsables.Add(eq.Id);
            }

            control.agregar(t, responsables);

            cargarLista();
        }

        private void btEditar_Click(object sender, EventArgs e)
        {
            if (lstbxTrabajos.SelectedItem == null) return;

            trabajo t = (trabajo)lstbxTrabajos.SelectedItem;

            t.Descripcion = tbxDescripcion.Text;
            t.Prioridad = cbxPrioridad.Text;
            t.Estado = cbxEstado.Text;

            if (cbxSistema.SelectedValue != null &&
                Convert.ToInt32(cbxSistema.SelectedValue) != 0)
            {
                t.Sistema = Convert.ToInt32(cbxSistema.SelectedValue);
            }
            else
            {
                t.Sistema = null;
            }

            if (dtpFechaInicio.Checked)
                t.FechaInicio = dtpFechaInicio.Value;
            else
                t.FechaInicio = null;

            if (dtpFechaLimite.Checked)
                t.FechaLimite = dtpFechaLimite.Value;
            else
                t.FechaLimite = null;

            if (dtpFechaFin.Checked)
                t.FechaFin = dtpFechaFin.Value;
            else
                t.FechaFin = null;

            List<int> responsables = new List<int>();

            foreach (var item in cklstbxResponsables.CheckedItems)
            {
                equipo eq = (equipo)item;
                responsables.Add(eq.Id);
            }

            control.editar(t, responsables);

            cargarLista();
        }

        private void lstbxTrabajos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstbxTrabajos.SelectedItem == null) return;

            trabajo t = (trabajo)lstbxTrabajos.SelectedItem;

            tbxDescripcion.Text = t.Descripcion;
            cbxPrioridad.Text = t.Prioridad;
            cbxEstado.Text = t.Estado;

            cbxSistema.SelectedValue = t.Sistema ?? 0;

            dtpFechaInicio.Value = t.FechaInicio ?? DateTime.Now;
            dtpFechaInicio.Checked = t.FechaInicio.HasValue;

            dtpFechaLimite.Value = t.FechaLimite ?? DateTime.Now;
            dtpFechaLimite.Checked = t.FechaLimite.HasValue;

            dtpFechaFin.Value = t.FechaFin ?? DateTime.Now;
            dtpFechaFin.Checked = t.FechaFin.HasValue;

            List<int> responsables = control.listarResponsables(t.Id);
            for (int i = 0; i < cklstbxResponsables.Items.Count; i++)
            {
                equipo eq = (equipo)cklstbxResponsables.Items[i];
                cklstbxResponsables.SetItemChecked(i, responsables.Contains(eq.Id));
            }
        }
        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
