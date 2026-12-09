using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Prueba_1.Interfaces.Clases
{
    internal class UserDao
    {
        private readonly ConexionBD _conexionBD = new ConexionBD();

        public bool Login(string usuario, string contrasena)
        {
            using (var connection = _conexionBD.AbrirConexion())
            {
                connection.Open();
                using (var command = new SqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"
                        SELECT 1
                        FROM [dbo].[Usuarios]
                        WHERE Usuario = @usuario
                          AND Contraseña = @pass;";
                    command.CommandType = CommandType.Text;

                    command.Parameters.Add("@usuario", SqlDbType.NVarChar, 120).Value = usuario.Trim();
                    command.Parameters.Add("@pass", SqlDbType.VarChar, 120).Value = contrasena;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.HasRows;
                    }
                }
            }
        }
    }
}
