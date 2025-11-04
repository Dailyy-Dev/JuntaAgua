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
    public partial class FrmConsumo : Form
    {
        private ConexionBD conexion = new ConexionBD();

        public FrmConsumo()
        {
            InitializeComponent();
        }
        private void FrmConsumo_Load(object sender, EventArgs e)
        {
            Usuarios();
            Domicilios();
            ListViewUsu();
            txtCuota.ReadOnly = true;
            txtFecha.Text = DateTime.Now.ToString("dd-MM-yyyy");
        }
        private void Usuarios()
        {
            string query = "SELECT usuid, CONCAT(usunombres, ' ', usuapellidos) AS nombrecompleto FROM usuarios ORDER BY nombrecompleto";
            DatosCmb(query, cmbUsuario, "nombrecompleto", "usuid");
        }

        private void Domicilios()
        {
            string query = "SELECT domid, CONCAT(domcalle, ' #', domnumext, ', ', domcolonia) AS direccion FROM domicilios ORDER BY domcalle";
            DatosCmb(query, cmbDomicilio, "direccion", "domid");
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
                    MessageBox.Show("Error al cargar los datos " + ex.Message);
                }
            }
        }

        private void ListViewUsu()
        {
            listView1.Items.Clear();
            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;

                string query = @"
                    SELECT c.conconsumom3 AS Consumo, c.concuota AS Cuota, c.confecha AS Fecha, CONCAT(u.usunombres, ' ', u.usuapellidos) AS Usuario, CONCAT(d.domcalle, ' #', d.domnumext) AS Domicilio, u.usuid, d.domid FROM consumos c JOIN usuarios u ON c.usuarios_usuid = u.usuid JOIN domicilios d ON c.domicilios_domid = d.domid ORDER BY c.conid DESC";

                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["Consumo"].ToString());
                            item.SubItems.Add(Convert.ToDecimal(reader["Cuota"]).ToString("C"));
                            item.SubItems.Add(Convert.ToDateTime(reader["Fecha"]).ToString("dd-MM-yyyy"));
                            item.SubItems.Add(reader["Usuario"].ToString());
                            item.SubItems.Add(reader["Domicilio"].ToString());

                            int usuid = Convert.ToInt32(reader["usuid"]);
                            int domid = Convert.ToInt32(reader["domid"]);
                            item.Tag = new Tuple<int, int>(usuid, domid);

                            listView1.Items.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar lista de consumos" + ex.Message);
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];
                if (selectedItem.Tag is Tuple<int, int> ids)
                {
                    int usuid = ids.Item1;
                    int domid = ids.Item2;

                    cmbUsuario.SelectedValue = usuid;
                    cmbDomicilio.SelectedValue = domid;

                    txtConsumo.Clear();
                    txtCuota.Clear();
                    txtFecha.Text = DateTime.Now.ToString("dd-MM-yyyy");
                    txtConsumo.Focus();
                }
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedIndex == -1 || cmbDomicilio.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtConsumo.Text) ||
                string.IsNullOrWhiteSpace(txtFecha.Text))
            {
                MessageBox.Show( "Datos incompletos");
                return;
            }

            decimal CuotaFin = 0;
            int tipoServicioId = 0;
            int domicilioId = (int)cmbDomicilio.SelectedValue;
            int consumo = 0;

            try
            {
                consumo = int.Parse(txtConsumo.Text);
                tipoServicioId = TipSer(domicilioId);

                if (tipoServicioId == 0)
                {
                    MessageBox.Show("Error");
                    return;
                }

                CuotaFin = Cuota(tipoServicioId, consumo);
                if (CuotaFin == 0)
                {
                    MessageBox.Show("Error de tarifa");
                    return;
                }

                txtCuota.Text = CuotaFin.ToString("C");
            }
            catch (FormatException)
            {
                MessageBox.Show("Error de formato");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular la cuota" + ex.Message);
                return;
            }

            string query = @"INSERT INTO consumos (conconsumom3, concuota, confecha, domicilios_domid, usuarios_usuid) VALUES (@consumo, @cuota, @fecha, @domid, @usuid)";
            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@consumo", consumo);
                    cmd.Parameters.AddWithValue("@cuota", CuotaFin);
                    cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(txtFecha.Text));
                    cmd.Parameters.AddWithValue("@domid", domicilioId);
                    cmd.Parameters.AddWithValue("@usuid", (int)cmbUsuario.SelectedValue);

                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0)
                    {
                        MessageBox.Show("Consumo registrado exitosamente.");
                        ListViewUsu();
                        LimpiarFrm();
                    }
                }
                catch (Exception ex)
                {
                         MessageBox.Show("Error al registrar el consumo: " + ex.Message);
                }
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedIndex == -1 || cmbDomicilio.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtConsumo.Text) ||
                string.IsNullOrWhiteSpace(txtCuota.Text) ||
                string.IsNullOrWhiteSpace(txtFecha.Text))
            {
                MessageBox.Show("Datos incompletos");
                return;
            }

            string query = @"INSERT INTO consumos (conconsumom3, concuota, confecha, domicilios_domid, usuarios_usuid) VALUES (@consumo, @cuota, @fecha, @domid, @usuid)";

            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return;
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    decimal cuota = decimal.Parse(txtCuota.Text, System.Globalization.NumberStyles.Currency);

                    cmd.Parameters.AddWithValue("@consumo", int.Parse(txtConsumo.Text));
                    cmd.Parameters.AddWithValue("@cuota", cuota);
                    cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(txtFecha.Text));
                    cmd.Parameters.AddWithValue("@domid", (int)cmbDomicilio.SelectedValue);
                    cmd.Parameters.AddWithValue("@usuid", (int)cmbUsuario.SelectedValue);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Consumo registrado exitosamente.");
                        ListViewUsu();
                        LimpiarFrm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar el consumo" + ex.Message);
                }
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmMenu frmMenu = new FrmMenu();
            frmMenu.Show();
        }

        private int TipSer(int domicilioId)
        {
            int tipoId = 0;
            string query = "SELECT tipodeservicio_tipid FROM domicilios WHERE domid = @domid";

            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return 0;
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@domid", domicilioId);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        tipoId = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error obteniendo tipo de servicio: " + ex.Message);
                }
            }
            return tipoId;
        }

        private decimal Cuota(int tipoServicioId, int consumo)
        {
            decimal cuota = 0;
            string query = @"SELECT tarcuota FROM tarifas WHERE tipodeservicio_tipid = @tipid AND @consumo >= tarde AND @consumo <= tara";

            using (MySqlConnection conn = conexion.Conectarse())
            {
                if (conn == null) return 0;
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@tipid", tipoServicioId);
                    cmd.Parameters.AddWithValue("@consumo", consumo);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        cuota = Convert.ToDecimal(result);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error obteniendo tarifa: " + ex.Message);
                }
            }
            return cuota;
        }

        private void LimpiarFrm()
        {
            txtConsumo.Clear();
            txtCuota.Clear();
            txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
            cmbUsuario.SelectedIndex = -1;
            cmbDomicilio.SelectedIndex = -1;
            txtConsumo.Focus();
        }

        private void txtConsumo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }
        private void txtCuota_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }
        private void txtFecha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }
        private void btnCalcular_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }

        private void cmbUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            int indAct = cmbUsuario.SelectedIndex;
            int total = cmbUsuario.Items.Count;
            if (e.KeyCode == Keys.Right)
            {
                indAct++;
                if (indAct >= total) { indAct = 0; }
                cmbUsuario.SelectedIndex = indAct;
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }

        private void cmbDomicilio_KeyDown(object sender, KeyEventArgs e)
        {
            int indAct = cmbDomicilio.SelectedIndex;
            int total = cmbDomicilio.Items.Count;
            if (e.KeyCode == Keys.Right)
            {
                indAct++;
                if (indAct >= total) { indAct = 0; }
                cmbDomicilio.SelectedIndex = indAct;
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Enter) { SendKeys.Send("{TAB}"); e.SuppressKeyPress = true; }
        }

        private void label1_Click(object sender, EventArgs e) { }
    }
}