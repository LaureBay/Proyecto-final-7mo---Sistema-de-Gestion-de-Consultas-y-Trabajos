namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmRegistrarse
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarse));
            this.btSalir = new System.Windows.Forms.Button();
            this.btRegistrarse = new System.Windows.Forms.Button();
            this.lblSGCT = new System.Windows.Forms.Label();
            this.tbxContraseña = new System.Windows.Forms.TextBox();
            this.tbxNombreUsuario = new System.Windows.Forms.TextBox();
            this.lblContraseña = new System.Windows.Forms.Label();
            this.lblNombreUsuario = new System.Windows.Forms.Label();
            this.tbxConfirmarContraseña = new System.Windows.Forms.TextBox();
            this.lblConfirmarContraseña = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btSalir
            // 
            this.btSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btSalir.FlatAppearance.BorderSize = 0;
            this.btSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btSalir.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btSalir.Location = new System.Drawing.Point(146, 175);
            this.btSalir.Name = "btSalir";
            this.btSalir.Size = new System.Drawing.Size(75, 43);
            this.btSalir.TabIndex = 0;
            this.btSalir.Text = "Salir";
            this.btSalir.UseVisualStyleBackColor = false;
            this.btSalir.Click += new System.EventHandler(this.btSalir_Click);
            // 
            // btRegistrarse
            // 
            this.btRegistrarse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btRegistrarse.FlatAppearance.BorderSize = 0;
            this.btRegistrarse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btRegistrarse.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegistrarse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btRegistrarse.Location = new System.Drawing.Point(15, 175);
            this.btRegistrarse.Name = "btRegistrarse";
            this.btRegistrarse.Size = new System.Drawing.Size(125, 43);
            this.btRegistrarse.TabIndex = 1;
            this.btRegistrarse.Text = "Registrarse";
            this.btRegistrarse.UseVisualStyleBackColor = false;
            this.btRegistrarse.Click += new System.EventHandler(this.btRegistrarse_Click);
            // 
            // lblSGCT
            // 
            this.lblSGCT.BackColor = System.Drawing.Color.Transparent;
            this.lblSGCT.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSGCT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(26)))), ((int)(((byte)(64)))));
            this.lblSGCT.Location = new System.Drawing.Point(73, 9);
            this.lblSGCT.Name = "lblSGCT";
            this.lblSGCT.Size = new System.Drawing.Size(96, 34);
            this.lblSGCT.TabIndex = 8;
            this.lblSGCT.Text = "SGCT";
            this.lblSGCT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxContraseña
            // 
            this.tbxContraseña.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxContraseña.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxContraseña.Location = new System.Drawing.Point(15, 106);
            this.tbxContraseña.Name = "tbxContraseña";
            this.tbxContraseña.PasswordChar = '*';
            this.tbxContraseña.Size = new System.Drawing.Size(206, 20);
            this.tbxContraseña.TabIndex = 12;
            // 
            // tbxNombreUsuario
            // 
            this.tbxNombreUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxNombreUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxNombreUsuario.Location = new System.Drawing.Point(15, 63);
            this.tbxNombreUsuario.Name = "tbxNombreUsuario";
            this.tbxNombreUsuario.Size = new System.Drawing.Size(206, 20);
            this.tbxNombreUsuario.TabIndex = 11;
            // 
            // lblContraseña
            // 
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("Arial", 10F);
            this.lblContraseña.Location = new System.Drawing.Point(12, 86);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(85, 16);
            this.lblContraseña.TabIndex = 10;
            this.lblContraseña.Text = "Contraseña:";
            // 
            // lblNombreUsuario
            // 
            this.lblNombreUsuario.AutoSize = true;
            this.lblNombreUsuario.Font = new System.Drawing.Font("Arial", 10F);
            this.lblNombreUsuario.Location = new System.Drawing.Point(12, 43);
            this.lblNombreUsuario.Name = "lblNombreUsuario";
            this.lblNombreUsuario.Size = new System.Drawing.Size(131, 16);
            this.lblNombreUsuario.TabIndex = 9;
            this.lblNombreUsuario.Text = "Nombre de usuario:";
            // 
            // tbxConfirmarContraseña
            // 
            this.tbxConfirmarContraseña.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.tbxConfirmarContraseña.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxConfirmarContraseña.Location = new System.Drawing.Point(15, 149);
            this.tbxConfirmarContraseña.Name = "tbxConfirmarContraseña";
            this.tbxConfirmarContraseña.PasswordChar = '*';
            this.tbxConfirmarContraseña.Size = new System.Drawing.Size(206, 20);
            this.tbxConfirmarContraseña.TabIndex = 14;
            // 
            // lblConfirmarContraseña
            // 
            this.lblConfirmarContraseña.AutoSize = true;
            this.lblConfirmarContraseña.Font = new System.Drawing.Font("Arial", 10F);
            this.lblConfirmarContraseña.Location = new System.Drawing.Point(12, 129);
            this.lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            this.lblConfirmarContraseña.Size = new System.Drawing.Size(148, 16);
            this.lblConfirmarContraseña.TabIndex = 13;
            this.lblConfirmarContraseña.Text = "Confirmar contraseña:";
            // 
            // frmRegistrarse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(236, 231);
            this.Controls.Add(this.tbxConfirmarContraseña);
            this.Controls.Add(this.lblConfirmarContraseña);
            this.Controls.Add(this.tbxContraseña);
            this.Controls.Add(this.tbxNombreUsuario);
            this.Controls.Add(this.lblContraseña);
            this.Controls.Add(this.lblNombreUsuario);
            this.Controls.Add(this.lblSGCT);
            this.Controls.Add(this.btRegistrarse);
            this.Controls.Add(this.btSalir);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmRegistrarse";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registrarse";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btSalir;
        private System.Windows.Forms.Button btRegistrarse;
        private System.Windows.Forms.Label lblSGCT;
        private System.Windows.Forms.TextBox tbxContraseña;
        private System.Windows.Forms.TextBox tbxNombreUsuario;
        private System.Windows.Forms.Label lblContraseña;
        private System.Windows.Forms.Label lblNombreUsuario;
        private System.Windows.Forms.TextBox tbxConfirmarContraseña;
        private System.Windows.Forms.Label lblConfirmarContraseña;
    }
}