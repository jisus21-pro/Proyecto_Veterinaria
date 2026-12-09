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

namespace Prueba_1.Interfaces
{
    public partial class Agenda : Form
    {
        public Agenda()
        {
            InitializeComponent();
        }

        // Método para cargar las mascotas en el ComboBox
        /* Llama a las mascotas de la base de datos */
        private void CargarMascotas()
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    idPaciente,
                    NombrePaciente
                FROM [dbo].[Paciente]
                ORDER BY NombrePaciente ASC;";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbMascota.DataSource = dt;
                    cmbMascota.DisplayMember = "NombrePaciente";
                    cmbMascota.ValueMember = "idPaciente";
                    cmbMascota.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar mascotas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para cargar los horarios en el ComboBox
        private void CargarHorarios()
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = "SELECT idHorario, HoraTexto FROM [dbo].[Horario] ORDER BY idHorario ASC;";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Configura el ComboBox para mostrar los horarios
                    cmbHora.DataSource = dt;
                    // Configura las propiedades DisplayMember y ValueMember para mostrar el texto de la hora y almacenar el id del horario
                    // El DisplayMember es el nombre de la columna que se mostrará en el ComboBox, mientras que ValueMember es el valor asociado a cada elemento
                    cmbHora.DisplayMember = "HoraTexto";
                    cmbHora.ValueMember = "idHorario";
                    cmbHora.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar horarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Agenda_Load(object sender, EventArgs e)
        {
            CargarMascotas();
            CargarHorarios();
            txtCosto.KeyPress += SoloNumeros_KeyPress;
            CargarCitasRegistradas();
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo números y la tecla Backspace (borrar)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Cancela la tecla presionada si no es número
            }
        }
        private bool _actualizandoCosto = false;

        private void ConfigurarCostoConPeso()
        {
            txtCosto.TextChanged += txtCosto_TextChanged;
            txtCosto.KeyPress += txtCosto_KeyPress;

            _actualizandoCosto = true;
            txtCosto.Text = "$";
            txtCosto.SelectionStart = txtCosto.Text.Length;
            _actualizandoCosto = false;
        }

        private void txtCosto_TextChanged(object sender, EventArgs e)
        {
            if (_actualizandoCosto) return;

            if (!txtCosto.Text.StartsWith("$"))
            {
                _actualizandoCosto = true;
                int posicionAnterior = txtCosto.SelectionStart;
                string limpio = txtCosto.Text.Replace("$", "");
                txtCosto.Text = "$" + limpio;
                txtCosto.SelectionStart = Math.Min(Math.Max(posicionAnterior, 1), txtCosto.Text.Length);
                _actualizandoCosto = false;
            }
        }

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Evitar borrar el signo '$' si el cursor está justo antes o al inicio
            if (txtCosto.SelectionStart <= 1 && txtCosto.SelectionLength == 0 && e.KeyChar == (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }
        }

        private void btnAgendarcita_Click(object sender, EventArgs e)
        {
            // Validar que se hayan seleccionado mascota, hora y escrito el motivo
            if (cmbMascota.SelectedIndex == -1 || cmbMascota.SelectedItem == null ||
                cmbHora.SelectedIndex == -1 || cmbHora.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Selecciona una mascota, una hora y escribe el motivo de la cita.",
                                "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar y convertir el costo estimado (quitando el signo '$')
            string textoCosto = txtCosto.Text.Replace("$", "").Trim();
            if (!decimal.TryParse(textoCosto, out decimal costoEstimado) || costoEstimado < 0)
            {
                MessageBox.Show("Ingresa un costo estimado válido.",
                                "Costo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCosto.Focus();
                return;
            }

            // Obtiene los Id y valores desde los controles
            DataRowView filaMascota = (DataRowView)cmbMascota.SelectedItem;
            DataRowView filaHora = (DataRowView)cmbHora.SelectedItem;

            long idPaciente = Convert.ToInt64(filaMascota["idPaciente"]);
            int idHorario = Convert.ToInt32(filaHora["idHorario"]);
            DateTime fechaCita = dtpFecha.Value.Date;
            string motivo = txtMotivo.Text.Trim();

            ConexionBD conexionDb = new ConexionBD();
            // Agrega la cita a la base de datos usando un procedimiento almacenado
            // Se utiliza un bloque try-catch para manejar posibles errores de base de datos
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand("sp_RegistrarCita", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@IdPaciente", SqlDbType.BigInt).Value = idPaciente;
                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = fechaCita;
                    cmd.Parameters.Add("@IdHorario", SqlDbType.Int).Value = idHorario;
                    cmd.Parameters.Add("@Motivo", SqlDbType.VarChar, 250).Value = motivo;
                    cmd.Parameters.Add("@CostoEstimado", SqlDbType.Decimal).Value = costoEstimado;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("¡Cita agendada correctamente!",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCamposCita();
                CargarCitasRegistradas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agendar la cita: " + ex.Message,
                                "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimpiarCamposCita()
        {
            cmbMascota.SelectedIndex = -1;
            cmbHora.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            txtMotivo.Clear();
            ConfigurarCostoConPeso();
        }

        private void CargarCitasRegistradas()
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    // Se abre la conexión y se ejecuta la consulta para obtener las citas registradas
                    // Se utiliza un INNER JOIN para obtener el nombre de la mascota y el texto del horario
                    // Se ordena por fecha descendente y hora ascendente para mostrar las citas más recientes primero
                    // Se usa c como alias para la tabla Cita y p para Paciente, h para Horario
                    conn.Open();
                    string query = @"
                SELECT 
                    c.IdCita,
                    p.NombrePaciente,
                    c.Fecha,
                    h.HoraTexto,
                    c.Motivo,
                    c.CostoEstimado,
                    c.Estado
                FROM [dbo].[Cita] c
                INNER JOIN [dbo].[Paciente] p ON c.IdPaciente = p.idPaciente
                INNER JOIN [dbo].[Horario] h ON c.IdHorario = h.idHorario
                ORDER BY c.Fecha DESC, h.HoraTexto ASC;";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCitas.DataSource = dt;
                    // Oculta la columna IdCita
                    if (dgvCitas.Columns["idCita"] != null)
                    {
                        dgvCitas.Columns["idCita"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar citas registradas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Ajusta el tamaño de las columnas para que se ajusten al contenido
            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        /*Cuando se presiona el botón cancelar cita, en la columna estado
          se modifica de pendiente a cancelada, y se actualiza la base 
          de datos con el nuevo estado.*/

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Validación para asegurarse de que se haya seleccionado una fila en el DataGridView
            if (dgvCitas.SelectedRows.Count == 0 || dgvCitas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una cita para cancelar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow filaSeleccionada = dgvCitas.CurrentRow;

            if (filaSeleccionada.Cells["idCita"] == null || filaSeleccionada.Cells["idCita"].Value == null)
            {
                MessageBox.Show("No se encontró la cita seleccionada.", 
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            long idCita = Convert.ToInt64(filaSeleccionada.Cells["idCita"].Value);
            string estadoActual = filaSeleccionada.Cells["Estado"]?.Value.ToString() ?? "";

            if (estadoActual.Equals("Cancelada", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Esta cita ya esta cancelada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            if (estadoActual.Equals("Atendida", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("La cita ya fue atendida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            DialogResult confirmar = MessageBox.Show("¿Estás seguro de que deseas cancelar esta cita?",
                                                    "Confirmar Cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes)
                return;

            ConexionBD conexionDb = new ConexionBD();

            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand("sp_CancelarCita", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdCita", SqlDbType.BigInt).Value = idCita;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Cita cancelada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCitasRegistradas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar la cita: " + ex.Message,
                                "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

