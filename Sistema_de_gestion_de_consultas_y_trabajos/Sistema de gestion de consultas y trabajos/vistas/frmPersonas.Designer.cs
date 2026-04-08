namespace Sistema_de_gestion_de_consultas_y_trabajos
{
    partial class frmPersonas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPersonas));
            this.btContactos = new System.Windows.Forms.Button();
            this.btVolver = new System.Windows.Forms.Button();
            this.btEquipo = new System.Windows.Forms.Button();
            this.btPuestos = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btContactos
            // 
            this.btContactos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btContactos.FlatAppearance.BorderSize = 0;
            this.btContactos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btContactos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btContactos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btContactos.Location = new System.Drawing.Point(12, 12);
            this.btContactos.Name = "btContactos";
            this.btContactos.Size = new System.Drawing.Size(194, 74);
            this.btContactos.TabIndex = 17;
            this.btContactos.Text = "Contactos";
            this.btContactos.UseVisualStyleBackColor = false;
            this.btContactos.Click += new System.EventHandler(this.btContactos_Click);
            // 
            // btVolver
            // 
            this.btVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btVolver.FlatAppearance.BorderSize = 0;
            this.btVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btVolver.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btVolver.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btVolver.Location = new System.Drawing.Point(212, 92);
            this.btVolver.Name = "btVolver";
            this.btVolver.Size = new System.Drawing.Size(194, 74);
            this.btVolver.TabIndex = 16;
            this.btVolver.Text = "Volver";
            this.btVolver.UseVisualStyleBackColor = false;
            this.btVolver.Click += new System.EventHandler(this.btVolver_Click);
            // 
            // btEquipo
            // 
            this.btEquipo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btEquipo.FlatAppearance.BorderSize = 0;
            this.btEquipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btEquipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btEquipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btEquipo.Location = new System.Drawing.Point(12, 92);
            this.btEquipo.Name = "btEquipo";
            this.btEquipo.Size = new System.Drawing.Size(194, 74);
            this.btEquipo.TabIndex = 14;
            this.btEquipo.Text = "Equipo";
            this.btEquipo.UseVisualStyleBackColor = false;
            this.btEquipo.Click += new System.EventHandler(this.btEquipo_Click);
            // 
            // btPuestos
            // 
            this.btPuestos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(68)))), ((int)(((byte)(110)))));
            this.btPuestos.FlatAppearance.BorderSize = 0;
            this.btPuestos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btPuestos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.btPuestos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(205)))), ((int)(((byte)(235)))));
            this.btPuestos.Location = new System.Drawing.Point(212, 12);
            this.btPuestos.Name = "btPuestos";
            this.btPuestos.Size = new System.Drawing.Size(194, 74);
            this.btPuestos.TabIndex = 15;
            this.btPuestos.Text = "Puestos";
            this.btPuestos.UseVisualStyleBackColor = false;
            this.btPuestos.Click += new System.EventHandler(this.btPuestos_Click);
            // 
            // frmPersonas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(118)))), ((int)(((byte)(173)))));
            this.ClientSize = new System.Drawing.Size(417, 177);
            this.Controls.Add(this.btContactos);
            this.Controls.Add(this.btVolver);
            this.Controls.Add(this.btEquipo);
            this.Controls.Add(this.btPuestos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmPersonas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu personas";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btContactos;
        private System.Windows.Forms.Button btVolver;
        private System.Windows.Forms.Button btEquipo;
        private System.Windows.Forms.Button btPuestos;
    }
}