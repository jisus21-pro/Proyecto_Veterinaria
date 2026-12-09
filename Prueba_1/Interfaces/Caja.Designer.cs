namespace Prueba_1.Interfaces
{
    partial class Caja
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Caja));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.roundedPanel7 = new RoundedPanel();
            this.btnCobrar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.roundedPanel5 = new RoundedPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.roundedPanel1 = new RoundedPanel();
            this.dgvCobro = new System.Windows.Forms.DataGridView();
            this.roundedPanel8 = new RoundedPanel();
            this.label14 = new System.Windows.Forms.Label();
            this.roundedPanel6 = new RoundedPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.roundedPanel4 = new RoundedPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.roundedPanel3 = new RoundedPanel();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPacCob = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.roundedPanel2 = new RoundedPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbSerPro = new System.Windows.Forms.ComboBox();
            this.lblIva = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.roundedPanel7.SuspendLayout();
            this.roundedPanel5.SuspendLayout();
            this.panel2.SuspendLayout();
            this.roundedPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCobro)).BeginInit();
            this.roundedPanel8.SuspendLayout();
            this.roundedPanel6.SuspendLayout();
            this.roundedPanel4.SuspendLayout();
            this.roundedPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.roundedPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1790, 62);
            this.panel1.TabIndex = 3;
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
            // roundedPanel7
            // 
            this.roundedPanel7.BackColor = System.Drawing.Color.Lavender;
            this.roundedPanel7.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel7.BorderRadius = 0;
            this.roundedPanel7.BorderSize = 2;
            this.roundedPanel7.Controls.Add(this.btnCobrar);
            this.roundedPanel7.Controls.Add(this.btnImprimir);
            this.roundedPanel7.Location = new System.Drawing.Point(792, 724);
            this.roundedPanel7.Name = "roundedPanel7";
            this.roundedPanel7.Size = new System.Drawing.Size(665, 156);
            this.roundedPanel7.TabIndex = 19;
            // 
            // btnCobrar
            // 
            this.btnCobrar.BackColor = System.Drawing.Color.DarkBlue;
            this.btnCobrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCobrar.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCobrar.ForeColor = System.Drawing.Color.White;
            this.btnCobrar.Location = new System.Drawing.Point(374, 40);
            this.btnCobrar.Name = "btnCobrar";
            this.btnCobrar.Size = new System.Drawing.Size(256, 75);
            this.btnCobrar.TabIndex = 17;
            this.btnCobrar.Text = "Cobrar";
            this.btnCobrar.UseVisualStyleBackColor = false;
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.Navy;
            this.btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimir.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Location = new System.Drawing.Point(38, 40);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(256, 75);
            this.btnImprimir.TabIndex = 16;
            this.btnImprimir.Text = "Imprimir Ticket";
            this.btnImprimir.UseVisualStyleBackColor = false;
            // 
            // roundedPanel5
            // 
            this.roundedPanel5.BackColor = System.Drawing.Color.Lavender;
            this.roundedPanel5.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel5.BorderRadius = 0;
            this.roundedPanel5.BorderSize = 2;
            this.roundedPanel5.Controls.Add(this.lblIva);
            this.roundedPanel5.Controls.Add(this.panel2);
            this.roundedPanel5.Controls.Add(this.label11);
            this.roundedPanel5.Controls.Add(this.lblSubtotal);
            this.roundedPanel5.Controls.Add(this.label9);
            this.roundedPanel5.Controls.Add(this.label4);
            this.roundedPanel5.Location = new System.Drawing.Point(1167, 132);
            this.roundedPanel5.Name = "roundedPanel5";
            this.roundedPanel5.Size = new System.Drawing.Size(569, 486);
            this.roundedPanel5.TabIndex = 17;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Navy;
            this.panel2.Controls.Add(this.lblTotal);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Location = new System.Drawing.Point(32, 223);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(505, 155);
            this.panel2.TabIndex = 21;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Arial Rounded MT Bold", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(166, 62);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(161, 58);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "$0.00";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(182, 13);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(128, 21);
            this.label12.TabIndex = 4;
            this.label12.Text = "Total a Pagar";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial Rounded MT Bold", 33F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.DarkBlue;
            this.label11.Location = new System.Drawing.Point(21, 138);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(531, 64);
            this.label11.TabIndex = 20;
            this.label11.Text = "__________________";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSubtotal.Location = new System.Drawing.Point(419, 37);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(64, 23);
            this.lblSubtotal.TabIndex = 19;
            this.lblSubtotal.Text = "$0.00";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkBlue;
            this.label9.Location = new System.Drawing.Point(28, 115);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(50, 23);
            this.label9.TabIndex = 18;
            this.label9.Text = "IVA:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(28, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 23);
            this.label4.TabIndex = 16;
            this.label4.Text = "Subtotal:";
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BackColor = System.Drawing.Color.Lavender;
            this.roundedPanel1.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel1.BorderRadius = 0;
            this.roundedPanel1.BorderSize = 2;
            this.roundedPanel1.Controls.Add(this.dgvCobro);
            this.roundedPanel1.Location = new System.Drawing.Point(16, 350);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(1102, 311);
            this.roundedPanel1.TabIndex = 17;
            // 
            // dgvCobro
            // 
            this.dgvCobro.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvCobro.BackgroundColor = System.Drawing.Color.White;
            this.dgvCobro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCobro.Location = new System.Drawing.Point(28, 24);
            this.dgvCobro.Name = "dgvCobro";
            this.dgvCobro.ReadOnly = true;
            this.dgvCobro.RowHeadersWidth = 51;
            this.dgvCobro.RowTemplate.Height = 24;
            this.dgvCobro.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCobro.Size = new System.Drawing.Size(1043, 261);
            this.dgvCobro.TabIndex = 1;
            // 
            // roundedPanel8
            // 
            this.roundedPanel8.BackColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel8.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel8.BorderRadius = 10;
            this.roundedPanel8.BorderSize = 2;
            this.roundedPanel8.Controls.Add(this.label14);
            this.roundedPanel8.Location = new System.Drawing.Point(792, 686);
            this.roundedPanel8.Name = "roundedPanel8";
            this.roundedPanel8.Size = new System.Drawing.Size(665, 48);
            this.roundedPanel8.TabIndex = 18;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(50, 14);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 21);
            this.label14.TabIndex = 3;
            this.label14.Text = "Opciones";
            // 
            // roundedPanel6
            // 
            this.roundedPanel6.BackColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel6.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel6.BorderRadius = 10;
            this.roundedPanel6.BorderSize = 2;
            this.roundedPanel6.Controls.Add(this.label8);
            this.roundedPanel6.Location = new System.Drawing.Point(1167, 94);
            this.roundedPanel6.Name = "roundedPanel6";
            this.roundedPanel6.Size = new System.Drawing.Size(569, 388);
            this.roundedPanel6.TabIndex = 16;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(28, 14);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(170, 21);
            this.label8.TabIndex = 3;
            this.label8.Text = "Resumen de Pago";
            // 
            // roundedPanel4
            // 
            this.roundedPanel4.BackColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel4.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel4.BorderRadius = 10;
            this.roundedPanel4.BorderSize = 2;
            this.roundedPanel4.Controls.Add(this.label7);
            this.roundedPanel4.Location = new System.Drawing.Point(16, 312);
            this.roundedPanel4.Name = "roundedPanel4";
            this.roundedPanel4.Size = new System.Drawing.Size(1102, 56);
            this.roundedPanel4.TabIndex = 16;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(69, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(150, 21);
            this.label7.TabIndex = 3;
            this.label7.Text = "Ticket de Cobro";
            // 
            // roundedPanel3
            // 
            this.roundedPanel3.BackColor = System.Drawing.Color.Lavender;
            this.roundedPanel3.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel3.BorderRadius = 0;
            this.roundedPanel3.BorderSize = 2;
            this.roundedPanel3.Controls.Add(this.cmbSerPro);
            this.roundedPanel3.Controls.Add(this.label6);
            this.roundedPanel3.Controls.Add(this.nudCantidad);
            this.roundedPanel3.Controls.Add(this.label2);
            this.roundedPanel3.Controls.Add(this.cmbPacCob);
            this.roundedPanel3.Controls.Add(this.label5);
            this.roundedPanel3.Controls.Add(this.btnAgregar);
            this.roundedPanel3.Location = new System.Drawing.Point(16, 132);
            this.roundedPanel3.Name = "roundedPanel3";
            this.roundedPanel3.Size = new System.Drawing.Size(1102, 163);
            this.roundedPanel3.TabIndex = 11;
            // 
            // nudCantidad
            // 
            this.nudCantidad.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudCantidad.Location = new System.Drawing.Point(629, 57);
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(120, 27);
            this.nudCantidad.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(625, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 23);
            this.label2.TabIndex = 14;
            this.label2.Text = "Cantidad:";
            // 
            // cmbPacCob
            // 
            this.cmbPacCob.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPacCob.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPacCob.FormattingEnabled = true;
            this.cmbPacCob.Location = new System.Drawing.Point(42, 38);
            this.cmbPacCob.Name = "cmbPacCob";
            this.cmbPacCob.Size = new System.Drawing.Size(546, 27);
            this.cmbPacCob.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(38, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 23);
            this.label5.TabIndex = 12;
            this.label5.Text = "Paciente:";
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.DarkBlue;
            this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregar.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Location = new System.Drawing.Point(831, 21);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(197, 76);
            this.btnAgregar.TabIndex = 11;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            // 
            // roundedPanel2
            // 
            this.roundedPanel2.BackColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel2.BorderColor = System.Drawing.Color.DarkBlue;
            this.roundedPanel2.BorderRadius = 10;
            this.roundedPanel2.BorderSize = 2;
            this.roundedPanel2.Controls.Add(this.label3);
            this.roundedPanel2.Location = new System.Drawing.Point(16, 94);
            this.roundedPanel2.Name = "roundedPanel2";
            this.roundedPanel2.Size = new System.Drawing.Size(1102, 56);
            this.roundedPanel2.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(38, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 21);
            this.label3.TabIndex = 3;
            this.label3.Text = "Agregar Concepto";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(38, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(223, 23);
            this.label6.TabIndex = 16;
            this.label6.Text = "Servicios / Productos:";
            // 
            // cmbSerPro
            // 
            this.cmbSerPro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSerPro.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSerPro.FormattingEnabled = true;
            this.cmbSerPro.Location = new System.Drawing.Point(42, 111);
            this.cmbSerPro.Name = "cmbSerPro";
            this.cmbSerPro.Size = new System.Drawing.Size(546, 27);
            this.cmbSerPro.TabIndex = 17;
            // 
            // lblIva
            // 
            this.lblIva.AutoSize = true;
            this.lblIva.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIva.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblIva.Location = new System.Drawing.Point(419, 115);
            this.lblIva.Name = "lblIva";
            this.lblIva.Size = new System.Drawing.Size(64, 23);
            this.lblIva.TabIndex = 22;
            this.lblIva.Text = "$0.00";
            // 
            // Caja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1788, 914);
            this.Controls.Add(this.roundedPanel7);
            this.Controls.Add(this.roundedPanel5);
            this.Controls.Add(this.roundedPanel1);
            this.Controls.Add(this.roundedPanel8);
            this.Controls.Add(this.roundedPanel6);
            this.Controls.Add(this.roundedPanel4);
            this.Controls.Add(this.roundedPanel3);
            this.Controls.Add(this.roundedPanel2);
            this.Controls.Add(this.panel1);
            this.Name = "Caja";
            this.Text = "Caja";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.roundedPanel7.ResumeLayout(false);
            this.roundedPanel5.ResumeLayout(false);
            this.roundedPanel5.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.roundedPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCobro)).EndInit();
            this.roundedPanel8.ResumeLayout(false);
            this.roundedPanel8.PerformLayout();
            this.roundedPanel6.ResumeLayout(false);
            this.roundedPanel6.PerformLayout();
            this.roundedPanel4.ResumeLayout(false);
            this.roundedPanel4.PerformLayout();
            this.roundedPanel3.ResumeLayout(false);
            this.roundedPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.roundedPanel2.ResumeLayout(false);
            this.roundedPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private RoundedPanel roundedPanel3;
        private System.Windows.Forms.Button btnAgregar;
        private RoundedPanel roundedPanel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbPacCob;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label label2;
        private RoundedPanel roundedPanel1;
        private RoundedPanel roundedPanel4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvCobro;
        private RoundedPanel roundedPanel5;
        private System.Windows.Forms.Label label4;
        private RoundedPanel roundedPanel6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label12;
        private RoundedPanel roundedPanel7;
        private RoundedPanel roundedPanel8;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.ComboBox cmbSerPro;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblIva;
    }
}