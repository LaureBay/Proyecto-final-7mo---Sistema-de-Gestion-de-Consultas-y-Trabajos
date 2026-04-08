namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmIndex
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIndex));
            this.lblSistemadeGestiondeConsultasyTrabajos = new System.Windows.Forms.Label();
            this.btIniciarSesion = new System.Windows.Forms.Button();
            this.btRegistrarse = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSistemadeGestiondeConsultasyTrabajos
            // 
            this.lblSistemadeGestiondeConsultasyTrabajos.BackColor = System.Drawing.Color.Transparent;
            this.lblSistemadeGestiondeConsultasyTrabajos.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSistemadeGestiondeConsultasyTrabajos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(26)))), ((int)(((byte)(64)))));
            this.lblSistemadeGestiondeConsultasyTrabajos.Location = new System.Drawing.Point(12, 9);
            this.lblSistemadeGestiondeConsultasyTrabajos.Name = "lblSistemadeGestiondeConsultasyTrabajos";
            this.lblSistemadeGestiondeConsultasyTrabajos.Size = new System.Drawing.Size(233, 57);
            this.lblSistemadeGestiondeConsultasyTrabajos.TabIndex = 2;
            this.lblSistemadeGestiondeConsultasyTrabajos.Text = "Sistema de Gestion de Consultas y Trabajos";
            this.lblSistemadeGestiondeConsultasyTrabajos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btIniciarSesion
            // 
            this.btIniciarSesion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btIniciarSesion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btIniciarSesion.FlatAppearance.BorderSize = 0;
            this.btIniciarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btIniciarSesion.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btIniciarSesion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btIniciarSesion.Location = new System.Drawing.Point(16, 69);
            this.btIniciarSesion.Name = "btIniciarSesion";
            this.btIniciarSesion.Size = new System.Drawing.Size(108, 44);
            this.btIniciarSesion.TabIndex = 3;
            this.btIniciarSesion.Text = "Iniciar Sesion";
            this.btIniciarSesion.UseVisualStyleBackColor = false;
            this.btIniciarSesion.Click += new System.EventHandler(this.btIniciarSesion_Click);
            // 
            // btRegistrarse
            // 
            this.btRegistrarse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btRegistrarse.FlatAppearance.BorderSize = 0;
            this.btRegistrarse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btRegistrarse.Font = new System.Drawing.Font("Arial Rounded MT Bold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRegistrarse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btRegistrarse.Location = new System.Drawing.Point(130, 69);
            this.btRegistrarse.Name = "btRegistrarse";
            this.btRegistrarse.Size = new System.Drawing.Size(108, 44);
            this.btRegistrarse.TabIndex = 4;
            this.btRegistrarse.Text = "Registrarse";
            this.btRegistrarse.UseVisualStyleBackColor = false;
            this.btRegistrarse.Click += new System.EventHandler(this.btRegistrarse_Click);
            // 
            // frmIndex
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(254, 124);
            this.Controls.Add(this.btRegistrarse);
            this.Controls.Add(this.btIniciarSesion);
            this.Controls.Add(this.lblSistemadeGestiondeConsultasyTrabajos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmIndex";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SGCT";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblSistemadeGestiondeConsultasyTrabajos;
        private System.Windows.Forms.Button btIniciarSesion;
        private System.Windows.Forms.Button btRegistrarse;
    }
}