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
    public partial class Pacientes : Form
    {
        public Pacientes()
        {
            InitializeComponent();
            ConfigurarFormularioInicial();
        }

        private void Pacientes_Load(object sender, EventArgs e)
        {

        }
        // Método para cargar las especies desde la base de datos y llenar el ComboBox
        private void CargarEspecies()
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = "SELECT idEspecie, NombreEspecie FROM Especie";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbEspecie.DataSource = dt;
                    cmbEspecie.DisplayMember = "NombreEspecie";
                    cmbEspecie.ValueMember = "idEspecie";
                    cmbEspecie.SelectedIndex = -1; // Sin selección inicial
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar especies: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Este método se llama desde el evento SelectedIndexChanged del ComboBox de especies
        // Se asegura de que el ComboBox de razas se habilite solo cuando haya una especie seleccionada
        private void cmbEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecie.SelectedIndex != -1 && cmbEspecie.SelectedItem != null)
            {
                try
                {
                    // Extraemos directamente la fila de datos seleccionada en el ComboBox
                    DataRowView filaSeleccionada = (DataRowView)cmbEspecie.SelectedItem;

                    // Obtenemos el ID de la columna 'idEspecie' de forma segura
                    long idEspecie = Convert.ToInt64(filaSeleccionada["idEspecie"]);

                    // Llamamos al método para cargar las razas correspondientes a la especie seleccionada
                    CargarRazas(idEspecie);
                    cmbRaza.Enabled = true;
                }
                catch
                {
                    // Evita cualquier parpadeo o excepción si el binding se está inicializando
                }
            }
            else
            {
                // Si no hay especie seleccionada, deshabilitamos el ComboBox de razas y limpiamos su contenido
                cmbRaza.DataSource = null;
                cmbRaza.Enabled = false;
            }
        }
        private void CargarRazas(long idEspecie)
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = "SELECT idRaza, NombreRaza FROM Raza WHERE idEspecie = @idEspecie";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idEspecie", idEspecie);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbRaza.DataSource = dt;
                        cmbRaza.DisplayMember = "NombreRaza";
                        cmbRaza.ValueMember = "idRaza";
                        cmbRaza.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar razas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Evento que se encarga de que no se puedan escribir numeros en el TextBox
        private void ConfigurarFormularioInicial()
        {
            // Cargar especies desde la BD en lugar de texto quemado
            CargarEspecies();

            // El ComboBox de Raza inicia deshabilitado hasta que elijan una especie
            cmbRaza.Enabled = false;

            // Eventos para validar la entrada de datos en los TextBox
            txtNomPac.KeyPress += SoloLetras_KeyPress;
            txtNomDue.KeyPress += SoloLetras_KeyPress;
            txtApe.KeyPress += SoloLetras_KeyPress;
            txtTel.KeyPress += SoloNumeros_KeyPress;
        }

        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo letras, espacios y la tecla Backspace (borrar)
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Cancela la tecla presionada si no es letra
            }
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite solo números y la tecla Backspace (borrar)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Cancela la tecla presionada si no es número
            }
        }

        // Evento del CheckBox para asegurar que solo se pueda seleccionar una opción (Macho o Hembra)

        private void cbHembra_CheckedChanged_1(object sender, EventArgs e)
        {
            if (cbHembra.Checked)
            {
                cbMacho.Checked = false; // Desmarca macho si se selecciona hembra
            }
        }
        private void cbMacho_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMacho.Checked)
            {
                cbHembra.Checked = false; // Desmarca hembra si se selecciona macho
            }
        }

        //EVENTO DE BOTÓN AGREGAR.

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas de campos vacíos
            if (string.IsNullOrWhiteSpace(txtNomPac.Text) ||
                string.IsNullOrWhiteSpace(txtNomDue.Text) ||
                string.IsNullOrWhiteSpace(txtApe.Text) ||
                string.IsNullOrWhiteSpace(txtTel.Text) ||
                string.IsNullOrWhiteSpace(txtMail.Text) ||
                cmbEspecie.SelectedIndex == -1 ||
                cmbRaza.SelectedIndex == -1 ||
                cmbRaza.SelectedItem == null ||
                (!cbMacho.Checked && !cbHembra.Checked))
            {
                MessageBox.Show("Por favor, completa todos los campos obligatorios.",
                                "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de edad
            int edad = (int)nudEdad.Value;
            // Usa edad < 0 si permites 0 años en cachorros muy pequeños
            if (edad <= 0) 
            {
                MessageBox.Show("Por favor, ingresa una edad válida mayor a 0.",
                                "Edad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudEdad.Focus();
                return;
            }

            /* Validación del género 
             * Se asegura que solo uno de los CheckBoxes esté seleccionado*/
            
            char genero = cbMacho.Checked ? 'M' : 'H';
            DataRowView filaRaza = (DataRowView)cmbRaza.SelectedItem;
            long idRaza = Convert.ToInt64(filaRaza["idRaza"]);

            ConexionBD conexionDb = new ConexionBD();

            // Se realiza la inserción en la base de datos usando un procedimiento almacenado
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand("sp_RegistrarPacienteYDueno", conn))
                {

                    cmd.CommandType = CommandType.StoredProcedure;

                    // Agregamos los parámetros al comando, asegurándonos de manejar valores nulos para el correo electrónico
                    // Se utiliza DBNull.Value si el campo de correo está vacío
                    // Se agregan los parámetros con sus respectivos tipos y tamaños
                    cmd.Parameters.Add("@NombreDueno", SqlDbType.VarChar, 50).Value = txtNomDue.Text.Trim();
                    cmd.Parameters.Add("@ApellidoDueno", SqlDbType.VarChar, 60).Value = txtApe.Text.Trim();
                    cmd.Parameters.Add("@TelefonoDueno", SqlDbType.VarChar, 15).Value = txtTel.Text.Trim();

                    object valorCorreo = string.IsNullOrWhiteSpace(txtMail.Text)
                        ? (object)DBNull.Value
                        : txtMail.Text.Trim();
                    cmd.Parameters.Add("@CorreoDueno", SqlDbType.VarChar, 100).Value = valorCorreo;

                    // Agregamos los parámetros para el paciente
                    // Se asegura de que el nombre del paciente, edad, género y raza se pasen correctamente al procedimiento almacenado
                    cmd.Parameters.Add("@NombrePaciente", SqlDbType.VarChar, 50).Value = txtNomPac.Text.Trim();
                    cmd.Parameters.Add("@Edad", SqlDbType.Int).Value = edad;
                    cmd.Parameters.Add("@Genero", SqlDbType.Char, 1).Value = genero;
                    cmd.Parameters.Add("@IdRaza", SqlDbType.BigInt).Value = idRaza;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("¡Paciente y dueño registrados correctamente en la base de datos!",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message,
                                "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtNomPac.Clear();
            txtNomDue.Clear();
            txtApe.Clear();
            txtTel.Clear();
            txtMail.Clear();
            nudEdad.Value = 0;
            cbMacho.Checked = false;
            cbHembra.Checked = false;
            cmbEspecie.SelectedIndex = -1;
            cmbRaza.DataSource = null;
            cmbRaza.Enabled = false;
        }

    }
}

/* SE PORDÍA CREAR UN NUEVO CAMPO QUE 
 SEA LA EDAD DEL PACIENT4E PERO CUANDO 
 TAN SOLO TIENE MESES SI SE USA ESE SE 
 DESABILITA EL OTRO*/