using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Prueba_1.Interfaces.Clases;

namespace Prueba_1.Interfaces
{
    public partial class Caja : Form
    {
        /*Clase interna para representar un ítem en el cobro
          Esta clase encapsula la información de cada producto o servicio agregado al carrito de cobro.*/
        private class ItemCobro
        {
            public long IdProductoServicio { get; set; }
            public string Concepto { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Importe => Cantidad * PrecioUnitario;
        }

        /* Lista que representa el carrito de cobro, donde se almacenan los ítems agregados.
           Estas variables se utilizan para calcular y mostrar los totales en la interfaz de usuario.*/
        private readonly List<ItemCobro> _carrito = new List<ItemCobro>();
        private decimal _subtotal = 0m;
        private decimal _iva = 0m;
        private decimal _total = 0m;
        private long _ultimaVentaId = 0;

        public Caja()
        {
            InitializeComponent();
            this.Load += Caja_Load;
            btnAgregar.Click += btnAgregar_Click;
            btnCobrar.Click += btnCobrar_Click;
            btnImprimir.Click += btnImprimir_Click;
        }

        /* Método que se ejecuta cuando se carga el formulario de la caja 
           Configura los controles iniciales, carga los datos de pacientes y servicios/productos, y calcula los totales iniciales.
           Se asegura de que el control de cantidad tenga un valor mínimo de 1.*/
        private void Caja_Load(object sender, EventArgs e)
        {
            nudCantidad.Minimum = 1;
            nudCantidad.Value = 1;

            ConfigurarTablaCobro();
            CargarPacientes();
            CargarServiciosProductos();
            CalcularTotales();
        }


        /* Método que configura la tabla de cobro 
         // Configura las columnas del DataGridView para mostrar los conceptos, cantidades, precios unitarios e importes de los ítems agregados al carrito de cobro.
        // Se asegura de que las columnas tengan el formato adecuado y se ajusten al tamaño del contenido.*/
        private void ConfigurarTablaCobro()
        {
            dgvCobro.AutoGenerateColumns = false;
            dgvCobro.Columns.Clear();

            dgvCobro.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Concepto",
                HeaderText = "Servicio / Producto",
                DataPropertyName = "Concepto",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvCobro.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cant.",
                DataPropertyName = "Cantidad",
                Width = 65
            });

            dgvCobro.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PrecioUnitario",
                HeaderText = "Precio Unit.",
                DataPropertyName = "PrecioUnitario",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });

            dgvCobro.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Importe",
                HeaderText = "Importe",
                DataPropertyName = "Importe",
                Width = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            });
        }

        /* Método que carga los datos de los pacientes en el combo box */
        private void CargarPacientes()
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            p.idPaciente,
                            p.NombrePaciente + ' (' + LTRIM(RTRIM(CONCAT(d.Nombre, ' ', d.Apellido))) + ')' AS PacienteInfo
                        FROM [dbo].[Paciente] p
                        INNER JOIN [dbo].[Dueno] d ON p.idDueno = d.idDueno
                        ORDER BY p.NombrePaciente ASC;";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbPacCob.DataSource = dt;
                    cmbPacCob.DisplayMember = "PacienteInfo";
                    cmbPacCob.ValueMember = "idPaciente";
                    cmbPacCob.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pacientes: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /* Método que carga los datos de los servicios y productos en el combo box */
        private void CargarServiciosProductos()
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            idProductosServicio,
                            Nombre,
                            Precio,
                            Nombre + ' - $' + CONVERT(VARCHAR(20), Precio) AS Descripcion
                        FROM [dbo].[ProductosServicio]
                        ORDER BY Tipo ASC, Nombre ASC;";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSerPro.DataSource = dt;
                    cmbSerPro.DisplayMember = "Descripcion";
                    cmbSerPro.ValueMember = "idProductosServicio";
                    cmbSerPro.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar servicios y productos: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /* Método que se ejecuta cuando se hace clic en el botón de agregar al carrito */
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbSerPro.SelectedItem == null || !(cmbSerPro.SelectedItem is DataRowView fila))
            {
                MessageBox.Show("Selecciona un servicio o producto.",
                                "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            /* Método que se ejecuta cuando se hace clic en el botón de agregar al carrito */
            int cantidad = (int)nudCantidad.Value;
            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.",
                                "Cantidad inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long idProd = Convert.ToInt64(fila["idProductosServicio"]);
            string nombre = fila["Nombre"].ToString();
            decimal precio = Convert.ToDecimal(fila["Precio"]);

            // Si ya estaba agregado, acumula la cantidad
            var existente = _carrito.FirstOrDefault(x => x.IdProductoServicio == idProd);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                _carrito.Add(new ItemCobro
                {
                    IdProductoServicio = idProd,
                    Concepto = nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = precio
                });
            }

            RefrescarGrid();
            CalcularTotales();

            cmbSerPro.SelectedIndex = -1;
            nudCantidad.Value = 1;
        }

        private void RefrescarGrid()
        {
            dgvCobro.DataSource = null;
            dgvCobro.DataSource = _carrito.ToList();
        }

        private void CalcularTotales()
        {
            _subtotal = _carrito.Sum(x => x.Importe);
            // Calcula el IVA como el 16% del subtotal y redondea a dos decimales
            _iva = Math.Round(_subtotal * 0.16m, 2);
            _total = _subtotal + _iva;

            lblSubtotal.Text = _subtotal.ToString("C2");
            lblIva.Text = _iva.ToString("C2");
            lblTotal.Text = _total.ToString("C2");
        }

        private bool PacienteTieneCitaAtendida(long idPaciente)
        {
            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                {
                    conn.Open();
                    string query = @"
                SELECT COUNT(1)
                FROM [dbo].[Cita]
                WHERE idPaciente = @IdPaciente
                  AND Estado = 'Atendida';";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@IdPaciente", SqlDbType.BigInt).Value = idPaciente;
                        int totalAtendidas = Convert.ToInt32(cmd.ExecuteScalar());
                        return totalAtendidas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al verificar el estado de la cita del paciente: " + ex.Message,
                                "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Método que se ejecuta cuando se hace clic en el botón de cobrar
        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (cmbPacCob.SelectedItem == null || !(cmbPacCob.SelectedItem is DataRowView filaPaciente))
            {
                MessageBox.Show("Selecciona el paciente al que se le realizará el cobro.",
                                "Paciente requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("Agrega al menos un servicio o producto antes de cobrar.",
                                "Ticket vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long idPaciente = Convert.ToInt64(filaPaciente["idPaciente"]);
            if (!PacienteTieneCitaAtendida(idPaciente))
            {
                MessageBox.Show(
                    "Solo se puede realizar el cobro cuando el paciente sea atendido.",
                    "Cobro no permitido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DataTable dtDetalles = new DataTable();
            dtDetalles.Columns.Add("idProductosServicio", typeof(long));
            dtDetalles.Columns.Add("Cantidad", typeof(int));
            dtDetalles.Columns.Add("PrecioUnitario", typeof(decimal));

            foreach (var item in _carrito)
            {
                dtDetalles.Rows.Add(item.IdProductoServicio, item.Cantidad, item.PrecioUnitario);
            }

            ConexionBD conexionDb = new ConexionBD();
            try
            {
                using (SqlConnection conn = conexionDb.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand("sp_RegistrarVenta", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@IdPaciente", SqlDbType.BigInt).Value = idPaciente;

                    var pSub = cmd.Parameters.Add("@Subtotal", SqlDbType.Decimal);
                    pSub.Precision = 10; pSub.Scale = 2; pSub.Value = _subtotal;

                    var pIva = cmd.Parameters.Add("@Iva", SqlDbType.Decimal);
                    pIva.Precision = 10; pIva.Scale = 2; pIva.Value = _iva;

                    var pTot = cmd.Parameters.Add("@Total", SqlDbType.Decimal);
                    pTot.Precision = 10; pTot.Scale = 2; pTot.Value = _total;

                    var pDet = cmd.Parameters.AddWithValue("@Detalles", dtDetalles);
                    pDet.SqlDbType = SqlDbType.Structured;
                    pDet.TypeName = "dbo.TipoDetalleVenta";

                    var pIdSalida = cmd.Parameters.Add("@IdVentaGenerada", SqlDbType.BigInt);
                    pIdSalida.Direction = ParameterDirection.Output;

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    _ultimaVentaId = Convert.ToInt64(pIdSalida.Value);
                }

                MessageBox.Show($"¡Cobro registrado exitosamente!\nFolio: #{_ultimaVentaId}\nTotal cobrado: {_total:C2}",
                                "Cobro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el cobro: " + ex.Message,
                                "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /* Método que se ejecuta cuando se hace clic en el botón de imprimir 
        // Este método genera un ticket de cobro en formato de texto y lo envía a la impresora. 
           Si el carrito está vacío, muestra un mensaje de advertencia. Después de imprimir, limpia el carrito para el siguiente cobro.*/
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (_carrito.Count == 0)
            {
                MessageBox.Show("No hay conceptos en el ticket para imprimir.",
                                "Ticket vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string pacienteTexto = cmbPacCob.Text;

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                // Fuente más grande para que se lea claro en hoja o ticket
                Font fuenteTitulo = new Font("Consolas", 15, FontStyle.Bold);
                Font fuenteCuerpo = new Font("Consolas", 13);
                Font fuenteTotal = new Font("Consolas", 14, FontStyle.Bold);

                float x = 30;
                float y = 30;
                float altoLinea = fuenteCuerpo.GetHeight(ev.Graphics) + 4;

                void Escribir(string texto, Font fuente)
                {
                    ev.Graphics.DrawString(texto, fuente, Brushes.Black, x, y);
                    y += fuente.GetHeight(ev.Graphics) + 4;
                }

                Escribir("==========================================", fuenteCuerpo);
                Escribir("       PATITAS | CLÍNICA VETERINARIA        ", fuenteTitulo);
                Escribir("==========================================", fuenteCuerpo);

                if (_ultimaVentaId > 0)
                    Escribir($"Folio Venta: #{_ultimaVentaId}", fuenteCuerpo);

                Escribir($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", fuenteCuerpo);

                if (!string.IsNullOrWhiteSpace(pacienteTexto))
                    Escribir($"Paciente: {pacienteTexto}", fuenteCuerpo);

                Escribir("------------------------------------------", fuenteCuerpo);
                Escribir(string.Format("{0,-20} {1,4} {2,7} {3,8}", "CONCEPTO", "CANT", "P.U.", "IMP."), fuenteCuerpo);
                Escribir("------------------------------------------", fuenteCuerpo);

                foreach (var item in _carrito)
                {
                    string nombreCorto = item.Concepto.Length > 19 ? item.Concepto.Substring(0, 19) : item.Concepto;
                    Escribir(string.Format("{0,-20} {1,4} {2,7:N2} {3,8:N2}",
                        nombreCorto, item.Cantidad, item.PrecioUnitario, item.Importe), fuenteCuerpo);
                }

                Escribir("------------------------------------------", fuenteCuerpo);
                Escribir($"Subtotal:      {_subtotal,12:C2}", fuenteCuerpo);
                Escribir($"IVA (16%):     {_iva,12:C2}", fuenteCuerpo);
                Escribir($"TOTAL A PAGAR: {_total,12:C2}", fuenteTotal);
                Escribir("==========================================", fuenteCuerpo);
                Escribir("     ¡Gracias por confiar en PATITAS!       ", fuenteCuerpo);
            };

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = pd,
                WindowState = FormWindowState.Maximized
            };
            preview.PrintPreviewControl.Zoom = 1.25; // 125% de zoom
            preview.ShowDialog();

            LimpiarCobro();
        }

        private void LimpiarCobro()
        {
            _carrito.Clear();
            _ultimaVentaId = 0;
            RefrescarGrid();
            CalcularTotales();
            cmbPacCob.SelectedIndex = -1;
            cmbSerPro.SelectedIndex = -1;
            nudCantidad.Value = 1;
        }
    }
}