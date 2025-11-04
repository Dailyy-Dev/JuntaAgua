using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using JuntaAgua.Datos;

namespace JuntaAgua
{
    public partial class FrmDomicilio : Form
    {
        private ConexionBD conexion = new ConexionBD();

        public FrmDomicilio()
        {
            InitializeComponent();
        }

        private void FrmDomicilio_Load(object sender, EventArgs e)
        {
            Servicios();
            Domicilios(); 
            if (cmbServicio.Items.Count > 0)
            {
                cmbServicio.SelectedIndex = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbServicio.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtColonia.Text) || string.IsNullOrWhiteSpace(txtCalle.Text))
            {
                MessageBox.Show("Campos incompletos");
                return;
            }

            string query = @"INSERT INTO domicilios (domlocalidad, domcolonia, domcalle, domnumext, domnumint, tipodeservicio_tipid)
                VALUES (@localidad, @colonia, @calle, @numext, @numint, @tipid)";

            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;

                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@localidad", txtLocalidad.Text);
                    cmd.Parameters.AddWithValue("@colonia", txtColonia.Text);
                    cmd.Parameters.AddWithValue("@calle", txtCalle.Text);
                    cmd.Parameters.AddWithValue("@numext", txtNume.Text);
                    cmd.Parameters.AddWithValue("@numint", txtNumi.Text);
                    cmd.Parameters.AddWithValue("@tipid", (int)cmbServicio.SelectedValue);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Domicilio registrado exitosamente");
                        Domicilios();
                        LimpiarFrm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el domicilio" + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); 
            FrmMenu frmMenu = new FrmMenu();
            frmMenu.Show();
        }

        private void Servicios()
        {
            DatosCmb("SELECT tipid, tpservicio FROM tiposdeservicio", cmbServicio, "tpservicio", "tipid");
        }

        private void DatosCmb(string query, ComboBox cmb, string displayMember, string valueMember)
        {
            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmb.DataSource = dt;
                    cmb.DisplayMember = displayMember;
                    cmb.ValueMember = valueMember;
                    cmb.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar datos" + ex.Message);
                }
            }
        }

        private void Domicilios()
        {
            listView1.Items.Clear();
            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;

                string query = @"SELECT d.domlocalidad AS Localidad, d.domcolonia AS Colonia, d.domcalle AS Calle, d.domnumext AS NumExt, d.domnumint AS NumInt, t.tpservicio AS Servicio FROM domicilios d JOIN tiposdeservicio t ON d.tipodeservicio_tipid = t.tipid ORDER BY d.domid DESC";

                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["Localidad"].ToString());
                            item.SubItems.Add(reader["Colonia"].ToString());
                            item.SubItems.Add(reader["Calle"].ToString());
                            item.SubItems.Add(reader["NumExt"].ToString());
                            item.SubItems.Add(reader["NumInt"].ToString());
                            item.SubItems.Add(reader["Servicio"].ToString());
                            listView1.Items.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar domicilios" + ex.Message);
                }
            }
        }

        private void LimpiarFrm()
        {
            txtLocalidad.Clear();
            txtColonia.Clear();
            txtCalle.Clear();
            txtNume.Clear();
            txtNumi.Clear();
            cmbServicio.SelectedIndex = -1;
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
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
        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }
        private void textBox5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }
        private void button1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
                e.SuppressKeyPress = true;
            }
            int indAct = cmbServicio.SelectedIndex;
            int total = cmbServicio.Items.Count;
            if (e.KeyCode == Keys.Right)
            {
                indAct++;
                if (indAct >= total)
                {
                    indAct = 0;
                }
                cmbServicio.SelectedIndex = indAct;
                e.SuppressKeyPress = true;
            }
        }
    }
}