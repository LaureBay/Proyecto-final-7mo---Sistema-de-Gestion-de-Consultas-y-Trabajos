namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmTrabajos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTrabajos));
            this.btVolver = new System.Windows.Forms.Button();
            this.btEditar = new System.Windows.Forms.Button();
            this.btAgregar = new System.Windows.Forms.Button();
            this.lblGestionarTrabajos = new System.Windows.Forms.Label();
            this.lstbxTrabajos = new System.Windows.Forms.ListBox();
            this.lblFechaFin = new System.Windows.Forms.Label();
            this.lblFechaInicio = new System.Windows.Forms.Label();
            this.lblFechaLimite = new System.Windows.Forms.Label();
            this.lblPrioridad = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblDNI = new System.Windows.Forms.Label();
            this.tbxDescripcion = new System.Windows.Forms.TextBox();
            this.cbxSistema = new System.Windows.Forms.ComboBox();
            this.cbxPrioridad = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cbxEstado = new System.Windows.Forms.ComboBox();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaLimite = new System.Windows.Forms.DateTimePicker();
            this.dtpFechaFin = new System.Windows.Forms.DateTimePicker();
            this.lblResponsables = new System.Windows.Forms.Label();
            this.cklstbxResponsables = new System.Windows.Forms.CheckedListBox();
            this.SuspendLayout();
            // 
            // btVolver
            // 
            this.btVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btVolver.FlatAppearance.BorderSize = 0;
            this.btVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btVolver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btVolver.Location = new System.Drawing.Point(533, 435);
            this.btVolver.Name = "btVolver";
            this.btVolver.Size = new System.Drawing.Size(255, 50);
            this.btVolver.TabIndex = 44;
            this.btVolver.Text = "Volver";
            this.btVolver.UseVisualStyleBackColor = false;
            this.btVolver.Click += new System.EventHandler(this.btVolver_Click);
            // 
            // btEditar
            // 
            this.btEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btEditar.FlatAppearance.BorderSize = 0;
            this.btEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btEditar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btEditar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btEditar.Location = new System.Drawing.Point(272, 435);
            this.btEditar.Name = "btEditar";
            this.btEditar.Size = new System.Drawing.Size(255, 50);
            this.btEditar.TabIndex = 43;
            this.btEditar.Text = "Editar";
            this.btEditar.UseVisualStyleBackColor = false;
            this.btEditar.Click += new System.EventHandler(this.btEditar_Click);
            // 
            // btAgregar
            // 
            this.btAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btAgregar.FlatAppearance.BorderSize = 0;
            this.btAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btAgregar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btAgregar.Location = new System.Drawing.Point(12, 435);
            this.btAgregar.Name = "btAgregar";
            this.btAgregar.Size = new System.Drawing.Size(254, 50);
            this.btAgregar.TabIndex = 42;
            this.btAgregar.Text = "Agregar";
            this.btAgregar.UseVisualStyleBackColor = false;
            this.btAgregar.Click += new System.EventHandler(this.btAgregar_Click);
            // 
            // lblGestionarTrabajos
            // 
            this.lblGestionarTrabajos.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F);
            this.lblGestionarTrabajos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(26)))), ((int)(((byte)(64)))));
            this.lblGestionarTrabajos.Location = new System.Drawing.Point(203, 9);
            this.lblGestionarTrabajos.Name = "lblGestionarTrabajos";
            this.lblGestionarTrabajos.Size = new System.Drawing.Size(388, 47);
            this.lblGestionarTrabajos.TabIndex = 41;
            this.lblGestionarTrabajos.Text = "Gestionar trabajos";
            this.lblGestionarTrabajos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstbxTrabajos
            // 
            this.lstbxTrabajos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lstbxTrabajos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbxTrabajos.FormattingEnabled = true;
            this.lstbxTrabajos.Location = new System.Drawing.Point(12, 60);
            this.lstbxTrabajos.Name = "lstbxTrabajos";
            this.lstbxTrabajos.Size = new System.Drawing.Size(776, 275);
            this.lstbxTrabajos.TabIndex = 40;
            this.lstbxTrabajos.SelectedIndexChanged += new System.EventHandler(this.lstbxTrabajos_SelectedIndexChanged);
            // 
            // lblFechaFin
            // 
            this.lblFechaFin.AutoSize = true;
            this.lblFechaFin.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblFechaFin.Location = new System.Drawing.Point(594, 387);
            this.lblFechaFin.Name = "lblFechaFin";
            this.lblFechaFin.Size = new System.Drawing.Size(77, 18);
            this.lblFechaFin.TabIndex = 68;
            this.lblFechaFin.Text = "Fecha Fin:";
            // 
            // lblFechaInicio
            // 
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblFechaInicio.Location = new System.Drawing.Point(398, 388);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(91, 18);
            this.lblFechaInicio.TabIndex = 67;
            this.lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // lblFechaLimite
            // 
            this.lblFechaLimite.AutoSize = true;
            this.lblFechaLimite.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblFechaLimite.Location = new System.Drawing.Point(203, 387);
            this.lblFechaLimite.Name = "lblFechaLimite";
            this.lblFechaLimite.Size = new System.Drawing.Size(91, 18);
            this.lblFechaLimite.TabIndex = 66;
            this.lblFechaLimite.Text = "Fecha limite:";
            // 
            // lblPrioridad
            // 
            this.lblPrioridad.AutoSize = true;
            this.lblPrioridad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblPrioridad.Location = new System.Drawing.Point(398, 340);
            this.lblPrioridad.Name = "lblPrioridad";
            this.lblPrioridad.Size = new System.Drawing.Size(71, 18);
            this.lblPrioridad.TabIndex = 65;
            this.lblPrioridad.Text = "Prioridad:";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblDescripcion.Location = new System.Drawing.Point(203, 340);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(91, 18);
            this.lblDescripcion.TabIndex = 64;
            this.lblDescripcion.Text = "Descripcion:";
            // 
            // lblDNI
            // 
            this.lblDNI.AutoSize = true;
            this.lblDNI.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblDNI.Location = new System.Drawing.Point(9, 340);
            this.lblDNI.Name = "lblDNI";
            this.lblDNI.Size = new System.Drawing.Size(66, 18);
            this.lblDNI.TabIndex = 63;
            this.lblDNI.Text = "Sistema:";
            // 
            // tbxDescripcion
            // 
            this.tbxDescripcion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxDescripcion.Location = new System.Drawing.Point(206, 361);
            this.tbxDescripcion.Name = "tbxDescripcion";
            this.tbxDescripcion.Size = new System.Drawing.Size(190, 20);
            this.tbxDescripcion.TabIndex = 59;
            // 
            // cbxSistema
            // 
            this.cbxSistema.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.cbxSistema.FormattingEnabled = true;
            this.cbxSistema.Location = new System.Drawing.Point(12, 361);
            this.cbxSistema.Name = "cbxSistema";
            this.cbxSistema.Size = new System.Drawing.Size(190, 21);
            this.cbxSistema.TabIndex = 71;
            // 
            // cbxPrioridad
            // 
            this.cbxPrioridad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.cbxPrioridad.FormattingEnabled = true;
            this.cbxPrioridad.Location = new System.Drawing.Point(401, 360);
            this.cbxPrioridad.Name = "cbxPrioridad";
            this.cbxPrioridad.Size = new System.Drawing.Size(190, 21);
            this.cbxPrioridad.TabIndex = 72;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblEstado.Location = new System.Drawing.Point(594, 340);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(59, 18);
            this.lblEstado.TabIndex = 73;
            this.lblEstado.Text = "Estado:";
            // 
            // cbxEstado
            // 
            this.cbxEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.cbxEstado.FormattingEnabled = true;
            this.cbxEstado.Location = new System.Drawing.Point(597, 360);
            this.cbxEstado.Name = "cbxEstado";
            this.cbxEstado.Size = new System.Drawing.Size(190, 21);
            this.cbxEstado.TabIndex = 74;
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.dtpFechaInicio.Location = new System.Drawing.Point(401, 409);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.ShowCheckBox = true;
            this.dtpFechaInicio.Size = new System.Drawing.Size(190, 20);
            this.dtpFechaInicio.TabIndex = 75;
            // 
            // dtpFechaLimite
            // 
            this.dtpFechaLimite.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.dtpFechaLimite.Location = new System.Drawing.Point(206, 408);
            this.dtpFechaLimite.Name = "dtpFechaLimite";
            this.dtpFechaLimite.ShowCheckBox = true;
            this.dtpFechaLimite.Size = new System.Drawing.Size(190, 20);
            this.dtpFechaLimite.TabIndex = 75;
            // 
            // dtpFechaFin
            // 
            this.dtpFechaFin.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.dtpFechaFin.Location = new System.Drawing.Point(597, 408);
            this.dtpFechaFin.Name = "dtpFechaFin";
            this.dtpFechaFin.ShowCheckBox = true;
            this.dtpFechaFin.Size = new System.Drawing.Size(190, 20);
            this.dtpFechaFin.TabIndex = 76;
            // 
            // lblResponsables
            // 
            this.lblResponsables.AutoSize = true;
            this.lblResponsables.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblResponsables.Location = new System.Drawing.Point(9, 388);
            this.lblResponsables.Name = "lblResponsables";
            this.lblResponsables.Size = new System.Drawing.Size(107, 18);
            this.lblResponsables.TabIndex = 77;
            this.lblResponsables.Text = "Responsables:";
            // 
            // cklstbxResponsables
            // 
            this.cklstbxResponsables.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.cklstbxResponsables.FormattingEnabled = true;
            this.cklstbxResponsables.Location = new System.Drawing.Point(12, 409);
            this.cklstbxResponsables.Name = "cklstbxResponsables";
            this.cklstbxResponsables.Size = new System.Drawing.Size(190, 19);
            this.cklstbxResponsables.TabIndex = 78;
            // 
            // frmTrabajos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(800, 492);
            this.Controls.Add(this.cklstbxResponsables);
            this.Controls.Add(this.lblResponsables);
            this.Controls.Add(this.dtpFechaFin);
            this.Controls.Add(this.dtpFechaLimite);
            this.Controls.Add(this.dtpFechaInicio);
            this.Controls.Add(this.cbxEstado);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.cbxPrioridad);
            this.Controls.Add(this.cbxSistema);
            this.Controls.Add(this.lblFechaFin);
            this.Controls.Add(this.lblFechaInicio);
            this.Controls.Add(this.lblFechaLimite);
            this.Controls.Add(this.lblPrioridad);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.lblDNI);
            this.Controls.Add(this.tbxDescripcion);
            this.Controls.Add(this.btVolver);
            this.Controls.Add(this.btEditar);
            this.Controls.Add(this.btAgregar);
            this.Controls.Add(this.lblGestionarTrabajos);
            this.Controls.Add(this.lstbxTrabajos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmTrabajos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trabajos";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.Load += new System.EventHandler(this.trabajos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btVolver;
        private System.Windows.Forms.Button btEditar;
        private System.Windows.Forms.Button btAgregar;
        private System.Windows.Forms.Label lblGestionarTrabajos;
        private System.Windows.Forms.ListBox lstbxTrabajos;
        private System.Windows.Forms.Label lblFechaFin;
        private System.Windows.Forms.Label lblFechaInicio;
        private System.Windows.Forms.Label lblFechaLimite;
        private System.Windows.Forms.Label lblPrioridad;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblDNI;
        private System.Windows.Forms.TextBox tbxDescripcion;
        private System.Windows.Forms.ComboBox cbxSistema;
        private System.Windows.Forms.ComboBox cbxPrioridad;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cbxEstado;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.DateTimePicker dtpFechaLimite;
        private System.Windows.Forms.DateTimePicker dtpFechaFin;
        private System.Windows.Forms.Label lblResponsables;
        private System.Windows.Forms.CheckedListBox cklstbxResponsables;
    }
}