using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Prueba_1.Interfaces;

namespace Prueba_1
{
    public partial class Form1 : Form
    {
        /*Declaración de variables para realizar la forma modal
          para cada uno de los botones*/
        private Pacientes PaciForm = null;
        private Agenda AgendaForm = null;
        private Consulta ConsulForm = null;
        private Caja CajaForm = null; 

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btn_Pacientes_Click(object sender, EventArgs e)
        {
            if (PaciForm == null || PaciForm.IsDisposed)
            {
                PaciForm = new Pacientes();
                PaciForm.ShowDialog();
            }
            else
            {
                PaciForm.BringToFront();
            }
        }

        private void btn_Agenda_Click(object sender, EventArgs e)
        {
            if (AgendaForm == null || AgendaForm.IsDisposed)
            {
                AgendaForm = new Agenda();
                AgendaForm.ShowDialog();
            }
            else
            {
                AgendaForm.BringToFront();
            }
        }

        private void btn_Consulta_Click(object sender, EventArgs e)
        {
            if (ConsulForm == null || ConsulForm.IsDisposed)
            {
                ConsulForm = new Consulta();
                ConsulForm.ShowDialog();
            }
            else
            {
                ConsulForm.BringToFront();
            }
        
        }

        private void btn_Caja_Click(object sender, EventArgs e)
        {
            if (CajaForm == null || CajaForm.IsDisposed)
            {
                CajaForm = new Caja();
                CajaForm.ShowDialog();
            }
            else
            {
                CajaForm.BringToFront();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Estás seguro de cerrar sesión?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                this.Close();
        }
    }
}
