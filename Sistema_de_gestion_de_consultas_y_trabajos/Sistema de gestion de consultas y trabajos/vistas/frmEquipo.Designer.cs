namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmEquipo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEquipo));
            this.btVolver = new System.Windows.Forms.Button();
            this.btEditar = new System.Windows.Forms.Button();
            this.btAgregar = new System.Windows.Forms.Button();
            this.lblGestionarEquipo = new System.Windows.Forms.Label();
            this.lstbxEquipo = new System.Windows.Forms.ListBox();
            this.ckbxActivo = new System.Windows.Forms.CheckBox();
            this.lblPuesto = new System.Windows.Forms.Label();
            this.lblMail = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblDNI = new System.Windows.Forms.Label();
            this.tbxMail = new System.Windows.Forms.TextBox();
            this.tbxTelefono = new System.Windows.Forms.TextBox();
            this.tbxApellido = new System.Windows.Forms.TextBox();
            this.tbxNombre = new System.Windows.Forms.TextBox();
            this.tbxDNI = new System.Windows.Forms.TextBox();
            this.cbxPuesto = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btVolver
            // 
            this.btVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btVolver.FlatAppearance.BorderSize = 0;
            this.btVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btVolver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btVolver.Location = new System.Drawing.Point(532, 390);
            this.btVolver.Name = "btVolver";
            this.btVolver.Size = new System.Drawing.Size(255, 50);
            this.btVolver.TabIndex = 39;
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
            this.btEditar.Location = new System.Drawing.Point(272, 390);
            this.btEditar.Name = "btEditar";
            this.btEditar.Size = new System.Drawing.Size(255, 50);
            this.btEditar.TabIndex = 38;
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
            this.btAgregar.Location = new System.Drawing.Point(11, 390);
            this.btAgregar.Name = "btAgregar";
            this.btAgregar.Size = new System.Drawing.Size(255, 50);
            this.btAgregar.TabIndex = 37;
            this.btAgregar.Text = "Agregar";
            this.btAgregar.UseVisualStyleBackColor = false;
            this.btAgregar.Click += new System.EventHandler(this.btAgregar_Click);
            // 
            // lblGestionarEquipo
            // 
            this.lblGestionarEquipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F);
            this.lblGestionarEquipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(26)))), ((int)(((byte)(64)))));
            this.lblGestionarEquipo.Location = new System.Drawing.Point(205, 9);
            this.lblGestionarEquipo.Name = "lblGestionarEquipo";
            this.lblGestionarEquipo.Size = new System.Drawing.Size(388, 47);
            this.lblGestionarEquipo.TabIndex = 35;
            this.lblGestionarEquipo.Text = "Gestionar equipo";
            this.lblGestionarEquipo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstbxEquipo
            // 
            this.lstbxEquipo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lstbxEquipo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbxEquipo.FormattingEnabled = true;
            this.lstbxEquipo.Location = new System.Drawing.Point(11, 72);
            this.lstbxEquipo.Name = "lstbxEquipo";
            this.lstbxEquipo.Size = new System.Drawing.Size(776, 262);
            this.lstbxEquipo.TabIndex = 34;
            this.lstbxEquipo.SelectedIndexChanged += new System.EventHandler(this.lstbxEquipo_SelectedIndexChanged);
            // 
            // ckbxActivo
            // 
            this.ckbxActivo.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.ckbxActivo.Checked = true;
            this.ckbxActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbxActivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.ckbxActivo.Location = new System.Drawing.Point(683, 343);
            this.ckbxActivo.Name = "ckbxActivo";
            this.ckbxActivo.Size = new System.Drawing.Size(104, 43);
            this.ckbxActivo.TabIndex = 58;
            this.ckbxActivo.Text = "Activo?:";
            this.ckbxActivo.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.ckbxActivo.UseVisualStyleBackColor = true;
            // 
            // lblPuesto
            // 
            this.lblPuesto.AutoSize = true;
            this.lblPuesto.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblPuesto.Location = new System.Drawing.Point(568, 343);
            this.lblPuesto.Name = "lblPuesto";
            this.lblPuesto.Size = new System.Drawing.Size(59, 18);
            this.lblPuesto.TabIndex = 56;
            this.lblPuesto.Text = "Puesto:";
            // 
            // lblMail
            // 
            this.lblMail.AutoSize = true;
            this.lblMail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblMail.Location = new System.Drawing.Point(456, 343);
            this.lblMail.Name = "lblMail";
            this.lblMail.Size = new System.Drawing.Size(39, 18);
            this.lblMail.TabIndex = 55;
            this.lblMail.Text = "Mail:";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTelefono.Location = new System.Drawing.Point(344, 343);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(70, 18);
            this.lblTelefono.TabIndex = 54;
            this.lblTelefono.Text = "Telefono:";
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblApellido.Location = new System.Drawing.Point(232, 343);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(63, 18);
            this.lblApellido.TabIndex = 53;
            this.lblApellido.Text = "Apellido:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblNombre.Location = new System.Drawing.Point(120, 343);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(66, 18);
            this.lblNombre.TabIndex = 52;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblDNI
            // 
            this.lblDNI.AutoSize = true;
            this.lblDNI.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblDNI.Location = new System.Drawing.Point(8, 343);
            this.lblDNI.Name = "lblDNI";
            this.lblDNI.Size = new System.Drawing.Size(37, 18);
            this.lblDNI.TabIndex = 51;
            this.lblDNI.Text = "DNI:";
            // 
            // tbxMail
            // 
            this.tbxMail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxMail.Location = new System.Drawing.Point(459, 364);
            this.tbxMail.Name = "tbxMail";
            this.tbxMail.Size = new System.Drawing.Size(106, 20);
            this.tbxMail.TabIndex = 50;
            // 
            // tbxTelefono
            // 
            this.tbxTelefono.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxTelefono.Location = new System.Drawing.Point(347, 364);
            this.tbxTelefono.Name = "tbxTelefono";
            this.tbxTelefono.Size = new System.Drawing.Size(106, 20);
            this.tbxTelefono.TabIndex = 49;
            // 
            // tbxApellido
            // 
            this.tbxApellido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxApellido.Location = new System.Drawing.Point(235, 364);
            this.tbxApellido.Name = "tbxApellido";
            this.tbxApellido.Size = new System.Drawing.Size(106, 20);
            this.tbxApellido.TabIndex = 48;
            // 
            // tbxNombre
            // 
            this.tbxNombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxNombre.Location = new System.Drawing.Point(123, 364);
            this.tbxNombre.Name = "tbxNombre";
            this.tbxNombre.Size = new System.Drawing.Size(106, 20);
            this.tbxNombre.TabIndex = 47;
            // 
            // tbxDNI
            // 
            this.tbxDNI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxDNI.Location = new System.Drawing.Point(11, 364);
            this.tbxDNI.Name = "tbxDNI";
            this.tbxDNI.Size = new System.Drawing.Size(106, 20);
            this.tbxDNI.TabIndex = 46;
            // 
            // cbxPuesto
            // 
            this.cbxPuesto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.cbxPuesto.FormattingEnabled = true;
            this.cbxPuesto.Location = new System.Drawing.Point(571, 363);
            this.cbxPuesto.Name = "cbxPuesto";
            this.cbxPuesto.Size = new System.Drawing.Size(106, 21);
            this.cbxPuesto.TabIndex = 74;
            this.cbxPuesto.SelectedIndexChanged += new System.EventHandler(this.cbxPuesto_SelectedIndexChanged);
            // 
            // frmEquipo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cbxPuesto);
            this.Controls.Add(this.ckbxActivo);
            this.Controls.Add(this.lblPuesto);
            this.Controls.Add(this.lblMail);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblDNI);
            this.Controls.Add(this.tbxMail);
            this.Controls.Add(this.tbxTelefono);
            this.Controls.Add(this.tbxApellido);
            this.Controls.Add(this.tbxNombre);
            this.Controls.Add(this.tbxDNI);
            this.Controls.Add(this.btVolver);
            this.Controls.Add(this.btEditar);
            this.Controls.Add(this.btAgregar);
            this.Controls.Add(this.lblGestionarEquipo);
            this.Controls.Add(this.lstbxEquipo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmEquipo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Equipo";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.Load += new System.EventHandler(this.frmEquipo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btVolver;
        private System.Windows.Forms.Button btEditar;
        private System.Windows.Forms.Button btAgregar;
        private System.Windows.Forms.Label lblGestionarEquipo;
        private System.Windows.Forms.ListBox lstbxEquipo;
        private System.Windows.Forms.CheckBox ckbxActivo;
        private System.Windows.Forms.Label lblPuesto;
        private System.Windows.Forms.Label lblMail;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblDNI;
        private System.Windows.Forms.TextBox tbxMail;
        private System.Windows.Forms.TextBox tbxTelefono;
        private System.Windows.Forms.TextBox tbxApellido;
        private System.Windows.Forms.TextBox tbxNombre;
        private System.Windows.Forms.TextBox tbxDNI;
        private System.Windows.Forms.ComboBox cbxPuesto;
    }
}