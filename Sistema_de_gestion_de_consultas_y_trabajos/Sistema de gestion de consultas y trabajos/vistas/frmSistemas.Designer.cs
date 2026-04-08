namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmSistemas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSistemas));
            this.btVolver = new System.Windows.Forms.Button();
            this.btEditar = new System.Windows.Forms.Button();
            this.btAgregar = new System.Windows.Forms.Button();
            this.lblGestionarSistemas = new System.Windows.Forms.Label();
            this.lstbxSistemas = new System.Windows.Forms.ListBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.tbxDescripcion = new System.Windows.Forms.TextBox();
            this.tbxTitulo = new System.Windows.Forms.TextBox();
            this.tbxTipoBD = new System.Windows.Forms.TextBox();
            this.tbxLenguaje = new System.Windows.Forms.TextBox();
            this.tbxUbicacion = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTipoBD = new System.Windows.Forms.Label();
            this.lblLenguaje = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.ckbxActivo = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btVolver
            // 
            this.btVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btVolver.FlatAppearance.BorderSize = 0;
            this.btVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btVolver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btVolver.Location = new System.Drawing.Point(533, 391);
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
            this.btEditar.Location = new System.Drawing.Point(272, 391);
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
            this.btAgregar.Location = new System.Drawing.Point(12, 391);
            this.btAgregar.Name = "btAgregar";
            this.btAgregar.Size = new System.Drawing.Size(254, 50);
            this.btAgregar.TabIndex = 42;
            this.btAgregar.Text = "Agregar";
            this.btAgregar.UseVisualStyleBackColor = false;
            this.btAgregar.Click += new System.EventHandler(this.btAgregar_Click);
            // 
            // lblGestionarSistemas
            // 
            this.lblGestionarSistemas.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F);
            this.lblGestionarSistemas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(26)))), ((int)(((byte)(64)))));
            this.lblGestionarSistemas.Location = new System.Drawing.Point(206, 10);
            this.lblGestionarSistemas.Name = "lblGestionarSistemas";
            this.lblGestionarSistemas.Size = new System.Drawing.Size(388, 47);
            this.lblGestionarSistemas.TabIndex = 41;
            this.lblGestionarSistemas.Text = "Gestionar sistemas";
            this.lblGestionarSistemas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstbxSistemas
            // 
            this.lstbxSistemas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lstbxSistemas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbxSistemas.FormattingEnabled = true;
            this.lstbxSistemas.Location = new System.Drawing.Point(12, 69);
            this.lstbxSistemas.Name = "lstbxSistemas";
            this.lstbxSistemas.Size = new System.Drawing.Size(776, 262);
            this.lstbxSistemas.TabIndex = 40;
            this.lstbxSistemas.SelectedIndexChanged += new System.EventHandler(this.lstbxSistemas_SelectedIndexChanged);
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblDescripcion.Location = new System.Drawing.Point(139, 344);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(91, 18);
            this.lblDescripcion.TabIndex = 66;
            this.lblDescripcion.Text = "Descripcion:";
            // 
            // tbxDescripcion
            // 
            this.tbxDescripcion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxDescripcion.Location = new System.Drawing.Point(142, 365);
            this.tbxDescripcion.Name = "tbxDescripcion";
            this.tbxDescripcion.Size = new System.Drawing.Size(124, 20);
            this.tbxDescripcion.TabIndex = 65;
            // 
            // tbxTitulo
            // 
            this.tbxTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxTitulo.Location = new System.Drawing.Point(12, 365);
            this.tbxTitulo.Name = "tbxTitulo";
            this.tbxTitulo.Size = new System.Drawing.Size(124, 20);
            this.tbxTitulo.TabIndex = 67;
            // 
            // tbxTipoBD
            // 
            this.tbxTipoBD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxTipoBD.Location = new System.Drawing.Point(272, 365);
            this.tbxTipoBD.Name = "tbxTipoBD";
            this.tbxTipoBD.Size = new System.Drawing.Size(124, 20);
            this.tbxTipoBD.TabIndex = 68;
            // 
            // tbxLenguaje
            // 
            this.tbxLenguaje.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxLenguaje.Location = new System.Drawing.Point(402, 365);
            this.tbxLenguaje.Name = "tbxLenguaje";
            this.tbxLenguaje.Size = new System.Drawing.Size(124, 20);
            this.tbxLenguaje.TabIndex = 69;
            // 
            // tbxUbicacion
            // 
            this.tbxUbicacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxUbicacion.Location = new System.Drawing.Point(532, 365);
            this.tbxUbicacion.Name = "tbxUbicacion";
            this.tbxUbicacion.Size = new System.Drawing.Size(124, 20);
            this.tbxUbicacion.TabIndex = 70;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTitulo.Location = new System.Drawing.Point(12, 344);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(48, 18);
            this.lblTitulo.TabIndex = 72;
            this.lblTitulo.Text = "Titulo:";
            // 
            // lblTipoBD
            // 
            this.lblTipoBD.AutoSize = true;
            this.lblTipoBD.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTipoBD.Location = new System.Drawing.Point(269, 344);
            this.lblTipoBD.Name = "lblTipoBD";
            this.lblTipoBD.Size = new System.Drawing.Size(61, 18);
            this.lblTipoBD.TabIndex = 73;
            this.lblTipoBD.Text = "Tipo bd:";
            // 
            // lblLenguaje
            // 
            this.lblLenguaje.AutoSize = true;
            this.lblLenguaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblLenguaje.Location = new System.Drawing.Point(399, 344);
            this.lblLenguaje.Name = "lblLenguaje";
            this.lblLenguaje.Size = new System.Drawing.Size(71, 18);
            this.lblLenguaje.TabIndex = 74;
            this.lblLenguaje.Text = "Lenguaje:";
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblUbicacion.Location = new System.Drawing.Point(529, 344);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(78, 18);
            this.lblUbicacion.TabIndex = 75;
            this.lblUbicacion.Text = "Ubicacion:";
            // 
            // ckbxActivo
            // 
            this.ckbxActivo.CheckAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.ckbxActivo.Checked = true;
            this.ckbxActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbxActivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.ckbxActivo.Location = new System.Drawing.Point(662, 344);
            this.ckbxActivo.Name = "ckbxActivo";
            this.ckbxActivo.Size = new System.Drawing.Size(126, 43);
            this.ckbxActivo.TabIndex = 76;
            this.ckbxActivo.Text = "Activo?:";
            this.ckbxActivo.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.ckbxActivo.UseVisualStyleBackColor = true;
            // 
            // frmSistemas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ckbxActivo);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.lblLenguaje);
            this.Controls.Add(this.lblTipoBD);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.tbxUbicacion);
            this.Controls.Add(this.tbxLenguaje);
            this.Controls.Add(this.tbxTipoBD);
            this.Controls.Add(this.tbxTitulo);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.tbxDescripcion);
            this.Controls.Add(this.btVolver);
            this.Controls.Add(this.btEditar);
            this.Controls.Add(this.btAgregar);
            this.Controls.Add(this.lblGestionarSistemas);
            this.Controls.Add(this.lstbxSistemas);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmSistemas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistemas";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.Load += new System.EventHandler(this.frmSistemas_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btVolver;
        private System.Windows.Forms.Button btEditar;
        private System.Windows.Forms.Button btAgregar;
        private System.Windows.Forms.Label lblGestionarSistemas;
        private System.Windows.Forms.ListBox lstbxSistemas;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox tbxDescripcion;
        private System.Windows.Forms.TextBox tbxTitulo;
        private System.Windows.Forms.TextBox tbxTipoBD;
        private System.Windows.Forms.TextBox tbxLenguaje;
        private System.Windows.Forms.TextBox tbxUbicacion;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTipoBD;
        private System.Windows.Forms.Label lblLenguaje;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.CheckBox ckbxActivo;
    }
}