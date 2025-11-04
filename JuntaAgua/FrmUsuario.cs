using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JuntaAgua.Datos;
using MySql.Data.MySqlClient;

namespace JuntaAgua
{
    public partial class FrmUsuario : Form
    {
        private ConexionBD conexion = new ConexionBD();

        public FrmUsuario()
        {
            InitializeComponent();
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {       
            ListViewUsu(); 
            listView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }
                
        private void button1_Click(object sender, EventArgs e)
        {           
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || 
                string.IsNullOrWhiteSpace(txtApellidos.Text) || 
                string.IsNullOrWhiteSpace(txtNumTel.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO usuarios (usunombres, usuapellidos, usutelefono) VALUES (@nombres, @apellidos, @telefono)";

            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;

                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombres", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@apellidos", txtApellidos.Text);
                    cmd.Parameters.AddWithValue("@telefono", txtNumTel.Text);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Usuario registrado exitosamente");
                        ListViewUsu(); 
                        LimpiarFrm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el usuario" + ex.Message);
                }
            }
        }
                
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();                                  
            FrmMenu frmMenu = new FrmMenu();
            frmMenu.Show();
        }
                
        private void ListViewUsu()
        {
            listView1.Items.Clear(); 
            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;

                string query = "SELECT usunombres, usuapellidos, usutelefono FROM usuarios ORDER BY usuapellidos";

                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["usunombres"].ToString());
                            item.SubItems.Add(reader["usuapellidos"].ToString());
                            item.SubItems.Add(reader["usutelefono"].ToString());
                            listView1.Items.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar usuarios: " + ex.Message);
                }
            }
        }
                
        private void LimpiarFrm()
        {
            txtNombre.Clear();
            txtNumTel.Clear();
            txtApellidos.Clear();
            txtNombre.Focus();
        }
        
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
                
        private void button1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }
    }
}