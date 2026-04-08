namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmConsultas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConsultas));
            this.btVolver = new System.Windows.Forms.Button();
            this.btEditar = new System.Windows.Forms.Button();
            this.btAgregar = new System.Windows.Forms.Button();
            this.lblGestionarConsultas = new System.Windows.Forms.Label();
            this.lstbxConsultas = new System.Windows.Forms.ListBox();
            this.lblEmisor = new System.Windows.Forms.Label();
            this.tbxVia = new System.Windows.Forms.TextBox();
            this.tbxDescripcion = new System.Windows.Forms.TextBox();
            this.lblReceptor = new System.Windows.Forms.Label();
            this.lblVia = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblFechaHora = new System.Windows.Forms.Label();
            this.dtpFechaHora = new System.Windows.Forms.DateTimePicker();
            this.cbxEmisor = new System.Windows.Forms.ComboBox();
            this.cbxReceptor = new System.Windows.Forms.ComboBox();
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
            this.btEditar.Location = new System.Drawing.Point(271, 390);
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
            this.btAgregar.Location = new System.Drawing.Point(12, 388);
            this.btAgregar.Name = "btAgregar";
            this.btAgregar.Size = new System.Drawing.Size(254, 50);
            this.btAgregar.TabIndex = 37;
            this.btAgregar.Text = "Agregar";
            this.btAgregar.UseVisualStyleBackColor = false;
            this.btAgregar.Click += new System.EventHandler(this.btAgregar_Click);
            // 
            // lblGestionarConsultas
            // 
            this.lblGestionarConsultas.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F);
            this.lblGestionarConsultas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(26)))), ((int)(((byte)(64)))));
            this.lblGestionarConsultas.Location = new System.Drawing.Point(205, 9);
            this.lblGestionarConsultas.Name = "lblGestionarConsultas";
            this.lblGestionarConsultas.Size = new System.Drawing.Size(388, 47);
            this.lblGestionarConsultas.TabIndex = 35;
            this.lblGestionarConsultas.Text = "Gestionar consultas";
            this.lblGestionarConsultas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstbxConsultas
            // 
            this.lstbxConsultas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lstbxConsultas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbxConsultas.FormattingEnabled = true;
            this.lstbxConsultas.Location = new System.Drawing.Point(11, 68);
            this.lstbxConsultas.Name = "lstbxConsultas";
            this.lstbxConsultas.Size = new System.Drawing.Size(776, 262);
            this.lstbxConsultas.TabIndex = 34;
            this.lstbxConsultas.SelectedIndexChanged += new System.EventHandler(this.lstbxConsultas_SelectedIndexChanged);
            // 
            // lblEmisor
            // 
            this.lblEmisor.AutoSize = true;
            this.lblEmisor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblEmisor.Location = new System.Drawing.Point(9, 343);
            this.lblEmisor.Name = "lblEmisor";
            this.lblEmisor.Size = new System.Drawing.Size(60, 18);
            this.lblEmisor.TabIndex = 53;
            this.lblEmisor.Text = "Emisor:";
            // 
            // tbxVia
            // 
            this.tbxVia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxVia.Location = new System.Drawing.Point(324, 364);
            this.tbxVia.Name = "tbxVia";
            this.tbxVia.Size = new System.Drawing.Size(150, 20);
            this.tbxVia.TabIndex = 55;
            // 
            // tbxDescripcion
            // 
            this.tbxDescripcion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxDescripcion.Location = new System.Drawing.Point(480, 364);
            this.tbxDescripcion.Name = "tbxDescripcion";
            this.tbxDescripcion.Size = new System.Drawing.Size(150, 20);
            this.tbxDescripcion.TabIndex = 56;
            // 
            // lblReceptor
            // 
            this.lblReceptor.AutoSize = true;
            this.lblReceptor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblReceptor.Location = new System.Drawing.Point(165, 343);
            this.lblReceptor.Name = "lblReceptor";
            this.lblReceptor.Size = new System.Drawing.Size(73, 18);
            this.lblReceptor.TabIndex = 58;
            this.lblReceptor.Text = "Receptor:";
            // 
            // lblVia
            // 
            this.lblVia.AutoSize = true;
            this.lblVia.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblVia.Location = new System.Drawing.Point(321, 343);
            this.lblVia.Name = "lblVia";
            this.lblVia.Size = new System.Drawing.Size(32, 18);
            this.lblVia.TabIndex = 59;
            this.lblVia.Text = "Via:";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblDescripcion.Location = new System.Drawing.Point(477, 343);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(91, 18);
            this.lblDescripcion.TabIndex = 60;
            this.lblDescripcion.Text = "Descripcion:";
            // 
            // lblFechaHora
            // 
            this.lblFechaHora.AutoSize = true;
            this.lblFechaHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblFechaHora.Location = new System.Drawing.Point(633, 343);
            this.lblFechaHora.Name = "lblFechaHora";
            this.lblFechaHora.Size = new System.Drawing.Size(98, 18);
            this.lblFechaHora.TabIndex = 61;
            this.lblFechaHora.Text = "Fecha y hora:";
            // 
            // dtpFechaHora
            // 
            this.dtpFechaHora.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.dtpFechaHora.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFechaHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFechaHora.Location = new System.Drawing.Point(636, 364);
            this.dtpFechaHora.Name = "dtpFechaHora";
            this.dtpFechaHora.Size = new System.Drawing.Size(152, 20);
            this.dtpFechaHora.TabIndex = 62;
            // 
            // cbxEmisor
            // 
            this.cbxEmisor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.cbxEmisor.FormattingEnabled = true;
            this.cbxEmisor.Location = new System.Drawing.Point(12, 363);
            this.cbxEmisor.Name = "cbxEmisor";
            this.cbxEmisor.Size = new System.Drawing.Size(150, 21);
            this.cbxEmisor.TabIndex = 73;
            // 
            // cbxReceptor
            // 
            this.cbxReceptor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.cbxReceptor.FormattingEnabled = true;
            this.cbxReceptor.Location = new System.Drawing.Point(168, 363);
            this.cbxReceptor.Name = "cbxReceptor";
            this.cbxReceptor.Size = new System.Drawing.Size(150, 21);
            this.cbxReceptor.TabIndex = 74;
            // 
            // frmConsultas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cbxReceptor);
            this.Controls.Add(this.cbxEmisor);
            this.Controls.Add(this.dtpFechaHora);
            this.Controls.Add(this.lblFechaHora);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.lblVia);
            this.Controls.Add(this.lblReceptor);
            this.Controls.Add(this.tbxDescripcion);
            this.Controls.Add(this.tbxVia);
            this.Controls.Add(this.lblEmisor);
            this.Controls.Add(this.btVolver);
            this.Controls.Add(this.btEditar);
            this.Controls.Add(this.btAgregar);
            this.Controls.Add(this.lblGestionarConsultas);
            this.Controls.Add(this.lstbxConsultas);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmConsultas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consultas";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.Load += new System.EventHandler(this.frmConsultas_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btVolver;
        private System.Windows.Forms.Button btEditar;
        private System.Windows.Forms.Button btAgregar;
        private System.Windows.Forms.Label lblGestionarConsultas;
        private System.Windows.Forms.ListBox lstbxConsultas;
        private System.Windows.Forms.Label lblEmisor;
        private System.Windows.Forms.TextBox tbxVia;
        private System.Windows.Forms.TextBox tbxDescripcion;
        private System.Windows.Forms.Label lblReceptor;
        private System.Windows.Forms.Label lblVia;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblFechaHora;
        private System.Windows.Forms.DateTimePicker dtpFechaHora;
        private System.Windows.Forms.ComboBox cbxEmisor;
        private System.Windows.Forms.ComboBox cbxReceptor;
    }
}