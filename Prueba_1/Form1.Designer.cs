namespace Prueba_1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Pacientes = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_Caja = new System.Windows.Forms.Button();
            this.btn_Consulta = new System.Windows.Forms.Button();
            this.btn_Agenda = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.label2.Location = new System.Drawing.Point(47, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 27);
            this.label2.TabIndex = 2;
            this.label2.Text = "Menú Principal";
            // 
            // btn_Pacientes
            // 
            this.btn_Pacientes.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Pacientes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Pacientes.FlatAppearance.BorderSize = 0;
            this.btn_Pacientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Pacientes.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Pacientes.ForeColor = System.Drawing.Color.White;
            this.btn_Pacientes.Image = ((System.Drawing.Image)(resources.GetObject("btn_Pacientes.Image")));
            this.btn_Pacientes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Pacientes.Location = new System.Drawing.Point(16, 74);
            this.btn_Pacientes.Name = "btn_Pacientes";
            this.btn_Pacientes.Size = new System.Drawing.Size(306, 67);
            this.btn_Pacientes.TabIndex = 2;
            this.btn_Pacientes.Text = "Pacientes";
            this.btn_Pacientes.UseVisualStyleBackColor = false;
            this.btn_Pacientes.Click += new System.EventHandler(this.btn_Pacientes_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.btn_Caja);
            this.panel2.Controls.Add(this.btn_Consulta);
            this.panel2.Controls.Add(this.btn_Agenda);
            this.panel2.Controls.Add(this.btn_Pacientes);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(-4, 54);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(322, 573);
            this.panel2.TabIndex = 1;
            // 
            // btn_Caja
            // 
            this.btn_Caja.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Caja.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Caja.FlatAppearance.BorderSize = 0;
            this.btn_Caja.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Caja.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14F);
            this.btn_Caja.ForeColor = System.Drawing.Color.White;
            this.btn_Caja.Image = ((System.Drawing.Image)(resources.GetObject("btn_Caja.Image")));
            this.btn_Caja.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Caja.Location = new System.Drawing.Point(16, 323);
            this.btn_Caja.Name = "btn_Caja";
            this.btn_Caja.Size = new System.Drawing.Size(306, 69);
            this.btn_Caja.TabIndex = 5;
            this.btn_Caja.Text = "Caja";
            this.btn_Caja.UseVisualStyleBackColor = false;
            this.btn_Caja.Click += new System.EventHandler(this.btn_Caja_Click);
            // 
            // btn_Consulta
            // 
            this.btn_Consulta.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Consulta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Consulta.FlatAppearance.BorderSize = 0;
            this.btn_Consulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Consulta.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14F);
            this.btn_Consulta.ForeColor = System.Drawing.Color.White;
            this.btn_Consulta.Image = ((System.Drawing.Image)(resources.GetObject("btn_Consulta.Image")));
            this.btn_Consulta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Consulta.Location = new System.Drawing.Point(16, 235);
            this.btn_Consulta.Name = "btn_Consulta";
            this.btn_Consulta.Size = new System.Drawing.Size(306, 82);
            this.btn_Consulta.TabIndex = 4;
            this.btn_Consulta.Text = "Consulta";
            this.btn_Consulta.UseVisualStyleBackColor = false;
            this.btn_Consulta.Click += new System.EventHandler(this.btn_Consulta_Click);
            // 
            // btn_Agenda
            // 
            this.btn_Agenda.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Agenda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Agenda.FlatAppearance.BorderSize = 0;
            this.btn_Agenda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Agenda.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Agenda.ForeColor = System.Drawing.Color.White;
            this.btn_Agenda.Image = ((System.Drawing.Image)(resources.GetObject("btn_Agenda.Image")));
            this.btn_Agenda.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Agenda.Location = new System.Drawing.Point(16, 147);
            this.btn_Agenda.Name = "btn_Agenda";
            this.btn_Agenda.Size = new System.Drawing.Size(306, 82);
            this.btn_Agenda.TabIndex = 3;
            this.btn_Agenda.Text = "Agendar";
            this.btn_Agenda.UseVisualStyleBackColor = false;
            this.btn_Agenda.Click += new System.EventHandler(this.btn_Agenda_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(54, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(292, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "PATITAS | Clínica Veterinaria";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-4, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1113, 58);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(16, 16);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(32, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.MidnightBlue;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(16, 491);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(306, 69);
            this.button1.TabIndex = 6;
            this.button1.Text = "Cerrar Sesión";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1108, 626);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Pacientes;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Caja;
        private System.Windows.Forms.Button btn_Consulta;
        private System.Windows.Forms.Button btn_Agenda;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
    }
}

