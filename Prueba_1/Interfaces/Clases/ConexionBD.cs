using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Prueba_1.Interfaces.Clases
{
    internal class ConexionBD
    {
        private readonly string cadenaConexion = "Server=.\\SQLEXPRESS;Database=Veterinaria;Integrated Security=True;TrustServerCertificate=True;";

        // Método que crea y devuelve la conexión lista para usarse
        public SqlConnection AbrirConexion()
        {
            try
            {
                SqlConnection conexion = new SqlConnection(cadenaConexion);
                return conexion;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
        }
    }
}
