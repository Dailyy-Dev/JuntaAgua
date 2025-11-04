using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace JuntaAgua.Datos
{
    public class ConexionBD
    {
        private string Token = "Server=localhost;Database=junta_agua_potable;Uid=root;Pwd=rootroot;";

        public MySqlConnection Conectarse()
        {
            MySqlConnection conexion = new MySqlConnection(Token);
            try
            {
                conexion.Open();
                return conexion;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Hubo un error en la conexion" + ex.Message);
                return null;
            }
        }
    }
}
