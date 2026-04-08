namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmPuestos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPuestos));
            this.btVolver = new System.Windows.Forms.Button();
            this.btEditar = new System.Windows.Forms.Button();
            this.btAgregar = new System.Windows.Forms.Button();
            this.btBaja = new System.Windows.Forms.Button();
            this.lblGestionarPuestos = new System.Windows.Forms.Label();
            this.lstbxPuestos = new System.Windows.Forms.ListBox();
            this.tbxTitulo = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btVolver
            // 
            this.btVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btVolver.FlatAppearance.BorderSize = 0;
            this.btVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btVolver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btVolver.Location = new System.Drawing.Point(599, 390);
            this.btVolver.Name = "btVolver";
            this.btVolver.Size = new System.Drawing.Size(190, 50);
            this.btVolver.TabIndex = 33;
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
            this.btEditar.Location = new System.Drawing.Point(207, 390);
            this.btEditar.Name = "btEditar";
            this.btEditar.Size = new System.Drawing.Size(190, 50);
            this.btEditar.TabIndex = 32;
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
            this.btAgregar.Size = new System.Drawing.Size(190, 50);
            this.btAgregar.TabIndex = 31;
            this.btAgregar.Text = "Agregar";
            this.btAgregar.UseVisualStyleBackColor = false;
            this.btAgregar.Click += new System.EventHandler(this.btAgregar_Click);
            // 
            // btBaja
            // 
            this.btBaja.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btBaja.FlatAppearance.BorderSize = 0;
            this.btBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btBaja.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btBaja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btBaja.Location = new System.Drawing.Point(403, 390);
            this.btBaja.Name = "btBaja";
            this.btBaja.Size = new System.Drawing.Size(190, 50);
            this.btBaja.TabIndex = 30;
            this.btBaja.Text = "Baja";
            this.btBaja.UseVisualStyleBackColor = false;
            this.btBaja.Click += new System.EventHandler(this.btBaja_Click);
            // 
            // lblGestionarPuestos
            // 
            this.lblGestionarPuestos.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F);
            this.lblGestionarPuestos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(26)))), ((int)(((byte)(64)))));
            this.lblGestionarPuestos.Location = new System.Drawing.Point(205, 9);
            this.lblGestionarPuestos.Name = "lblGestionarPuestos";
            this.lblGestionarPuestos.Size = new System.Drawing.Size(388, 47);
            this.lblGestionarPuestos.TabIndex = 29;
            this.lblGestionarPuestos.Text = "Gestionar puestos";
            this.lblGestionarPuestos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstbxPuestos
            // 
            this.lstbxPuestos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lstbxPuestos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstbxPuestos.FormattingEnabled = true;
            this.lstbxPuestos.Location = new System.Drawing.Point(11, 68);
            this.lstbxPuestos.Name = "lstbxPuestos";
            this.lstbxPuestos.Size = new System.Drawing.Size(776, 262);
            this.lstbxPuestos.TabIndex = 28;
            this.lstbxPuestos.SelectedIndexChanged += new System.EventHandler(this.lstbxPuestos_SelectedIndexChanged);
            // 
            // tbxTitulo
            // 
            this.tbxTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxTitulo.Location = new System.Drawing.Point(12, 364);
            this.tbxTitulo.Name = "tbxTitulo";
            this.tbxTitulo.Size = new System.Drawing.Size(106, 20);
            this.tbxTitulo.TabIndex = 47;
            this.tbxTitulo.TextChanged += new System.EventHandler(this.tbxTitulo_TextChanged);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.lblTitulo.Location = new System.Drawing.Point(9, 343);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(48, 18);
            this.lblTitulo.TabIndex = 52;
            this.lblTitulo.Text = "Titulo:";
            // 
            // frmPuestos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.tbxTitulo);
            this.Controls.Add(this.btVolver);
            this.Controls.Add(this.btEditar);
            this.Controls.Add(this.btAgregar);
            this.Controls.Add(this.btBaja);
            this.Controls.Add(this.lblGestionarPuestos);
            this.Controls.Add(this.lstbxPuestos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmPuestos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Puestos";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.Load += new System.EventHandler(this.frmPuestos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btVolver;
        private System.Windows.Forms.Button btEditar;
        private System.Windows.Forms.Button btAgregar;
        private System.Windows.Forms.Button btBaja;
        private System.Windows.Forms.Label lblGestionarPuestos;
        private System.Windows.Forms.ListBox lstbxPuestos;
        private System.Windows.Forms.TextBox tbxTitulo;
        private System.Windows.Forms.Label lblTitulo;
    }
}