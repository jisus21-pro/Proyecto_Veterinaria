using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Prueba_1.Interfaces.Clases;
using static System.Net.Mime.MediaTypeNames;

namespace Prueba_1.Interfaces
{
    public partial class Consulta : Form
    {
        public Consulta()
        {
            InitializeComponent();
            this.Load += Consulta_Load;
            cmbDueñoCon.SelectedIndexChanged += cmbDueñoCon_SelectedIndexChanged;
        }
        private void Consulta_Load(object sender, EventArgs e)
        {
            CargarDuenos();
            ConfigurarFormularioInicial();

        }

        private void ConfigurarFormularioInicial()
        {
            // Eventos para validar la entrada de datos en los TextBox
            txtFrecuencia.KeyPress += SoloNumeros_KeyPress;
            txtPeso.KeyPress += SoloNumeros_KeyPress;
            txtTemperatura.KeyPress += SoloNumeros_KeyPress;



        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;
            // Permite solo números y la tecla Backspace (borrar)
            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permitir un solo punto decimal en los TextBox de peso y temperatura
            if (e.KeyChar == '.')
            {
                if (txt != null && txt.Text.Length > 0 && !txt.Text.Contains("."))
                {
                    return;
                }
            }

            // Bloquear letras y cualquier otro carácter
            e.Handled = true;
        }

        // Variable para evitar que el evento SelectedIndexChanged se dispare durante la carga de datos
        private bool _cargandoDuenos = false;

        private void CargarDuenos()
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = "SELECT idDueno, LTRIM(RTRIM(CONCAT(Nombre, ' ', Apellido))) AS NombreCompleto FROM [dbo].[Dueno] ORDER BY Nombre ASC, Apellido ASC;";
                    
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    _cargandoDuenos = true;
                    cmbDueñoCon.DataSource = dt;
                    cmbDueñoCon.DisplayMember = "NombreCompleto";
                    cmbDueñoCon.ValueMember = "idDueno";
                    cmbDueñoCon.SelectedIndex = -1;
                    _cargandoDuenos = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar dueños: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento que se dispara cuando se selecciona un dueño en el ComboBox
        private void cmbDueñoCon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cargandoDuenos || cmbDueñoCon.SelectedValue == null || cmbDueñoCon.SelectedValue is DataRowView)
                return;

            long idDueno = Convert.ToInt64(cmbDueñoCon.SelectedValue);
            CargarPacientes(idDueno);   
        }

        // Método para cargar los pacientes de un dueño específico
        private void CargarPacientes(long IdDueno)
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = @"
                SELECT idPaciente, NombrePaciente
                FROM [dbo].[Paciente]
                WHERE IdDueno = @IdDueno
                ORDER BY NombrePaciente ASC;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@IdDueno", SqlDbType.BigInt).Value = IdDueno;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbPacCon.DataSource = dt;
                        cmbPacCon.DisplayMember = "NombrePaciente";
                        cmbPacCon.ValueMember = "idPaciente";
                        cmbPacCon.SelectedIndex = dt.Rows.Count > 0 ? 0 : -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pacientes del dueño: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarHistorialPaciente(long idPaciente)
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand("sp_ConsultarHistorialPaciente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdPaciente", SqlDbType.BigInt).Value = idPaciente;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvHistorial.DataSource = dt;

                    if (dgvHistorial.Columns["IdConsulta"] != null)
                        dgvHistorial.Columns["IdConsulta"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el historial: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            if (cmbPacCon.SelectedValue == null || cmbPacCon.SelectedValue is DataRowView)
            {
                MessageBox.Show("Selecciona un dueño y un paciente para cargar su historial.",
                                "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long idPaciente = Convert.ToInt64(cmbPacCon.SelectedValue);
            CargarHistorialPaciente(idPaciente);
        }

        private void btnGuardarRegistro_Click(object sender, EventArgs e)
        {
            // Validar que se haya seleccionado un paciente y que los campos no estén vacíos
            if (cmbPacCon.SelectedValue == null || cmbPacCon.SelectedValue is DataRowView)
            {
                MessageBox.Show("Selecciona un paciente antes de guardar la consulta.",
                                "Paciente requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que los campos de texto no estén vacíos
            if (string.IsNullOrWhiteSpace(txtSintomas.Text) ||
                string.IsNullOrWhiteSpace(txtDiagnostico.Text) ||
                string.IsNullOrWhiteSpace(txtTratamiento.Text) ||
                string.IsNullOrWhiteSpace(txtMedicamento.Text))
            {
                MessageBox.Show("Completa síntomas, diagnóstico, tratamiento y medicamento recetado.",
                                "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar y convertir los valores numéricos
            long idPaciente = Convert.ToInt64(cmbPacCon.SelectedValue);
            ConexionBD conexionDb = new ConexionBD();

            // Validar y convertir los valores numéricos sin mostrar avisos extra
            decimal.TryParse(txtPeso.Text.Trim(), out decimal peso);
            decimal.TryParse(txtTemperatura.Text.Trim(), out decimal temperatura);
            int.TryParse(txtFrecuencia.Text.Trim(), out int frecuenciaCardiaca);

            try
            {
                // Guardar la consulta en la base de datos
                using (SqlConnection conn = conexionDb.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand("sp_RegistrarConsulta", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@IdPaciente", SqlDbType.BigInt).Value = idPaciente;

                    var pPeso = cmd.Parameters.Add("@Peso", SqlDbType.Decimal);
                    pPeso.Precision = 6;
                    pPeso.Scale = 2;
                    pPeso.Value = peso;

                    var pTemp = cmd.Parameters.Add("@Temperatura", SqlDbType.Decimal);
                    pTemp.Precision = 5;
                    pTemp.Scale = 2;
                    pTemp.Value = temperatura;

                    cmd.Parameters.Add("@FrecuenciaCardiaca", SqlDbType.Int).Value = frecuenciaCardiaca;
                    cmd.Parameters.Add("@Sintomas", SqlDbType.VarChar, 300).Value = txtSintomas.Text.Trim();
                    cmd.Parameters.Add("@Diagnostico", SqlDbType.VarChar, 300).Value = txtDiagnostico.Text.Trim();
                    cmd.Parameters.Add("@Tratamiento", SqlDbType.VarChar, 300).Value = txtTratamiento.Text.Trim();
                    cmd.Parameters.Add("@MedicamentoRecetado", SqlDbType.VarChar, 250).Value = txtMedicamento.Text.Trim();

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("¡Consulta guardada correctamente!",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCamposConsulta();
                CargarHistorialPaciente(idPaciente);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la consulta: " + ex.Message,
                                "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para limpiar los campos de la consulta después de guardar
        private void LimpiarCamposConsulta()
        {
            txtPeso.Clear();
            txtTemperatura.Clear();
            txtFrecuencia.Clear();
            txtSintomas.Clear();
            txtDiagnostico.Clear();
            txtTratamiento.Clear();
            txtMedicamento.Clear();
        }
      
    }
}
