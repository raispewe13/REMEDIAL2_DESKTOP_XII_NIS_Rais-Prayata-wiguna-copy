using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;

namespace REMEDIAL2_DESKTOP_XII_NIS_Rais_Prayata_
{
    public partial class Form1 : Form
    {
        string connStr = "server=localhost;port=3306;user=root;password=;database=db_laundry_remedial2;";
        int selectedIdOrder = -1;
        string selectedKodeOrder = "";
        public Form1()
        {
            InitializeComponent();
        }
       
        private void dgvLaundry_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLaundry.Rows[e.RowIndex];

                selectedIdOrder = Convert.ToInt32(row.Cells["id_order"].Value);
                selectedKodeOrder = row.Cells["kode_order"].Value.ToString();
                txtKodeOrder.Text = row.Cells["kode_order"].Value.ToString();
                txtNamaPelanggan.Text = row.Cells["nama_pelanggan"].Value.ToString();
                txtJenisLayanan.Text = row.Cells["jenis_layanan"].Value.ToString();
                txtBerat.Text = row.Cells["berat_kg"].Value.ToString();
                txtTotalBiaya.Text = row.Cells["total_biaya"].Value.ToString().Replace(".", "").Replace(",", "");
            }
        }

        
   
        private void BersihkanForm()
        {
            MySqlConnection con = new MySqlConnection(connStr);
            con.Open();
            string query = @"select id_order, kode_order, nama_pelanggan, jenis_layanan, berat_kg, total_biaya, status_cucian from tb_order_laundry";
            MySqlCommand cmd = new MySqlCommand(query,con);
            DataTable dt = new DataTable();
            new MySqlDataAdapter(cmd).Fill(dt);
            dgvLaundry.DataSource = dt;
            long totalPendapatan = 0;
            foreach (DataGridViewRow row in dgvLaundry.Rows) {
                if (row.IsNewRow) continue;
                string status = row.Cells["status_cucian"].Value?.ToString() ?? "";
                row.DefaultCellStyle.BackColor = status.Equals("Proses", StringComparison.OrdinalIgnoreCase) ? Color.Yellow : Color.White;
                if (long.TryParse(row.Cells["total_biaya"].Value?.ToString(), out long biaya)) totalPendapatan += biaya;
            
            }
            CultureInfo idculture = new CultureInfo("id-ID");
            lblTotalPendapatan.Text = "total pendapatan" + totalPendapatan.ToString("NO", idculture);

            txtKodeOrder.Clear();
            txtNamaPelanggan.Clear();
            txtJenisLayanan.Clear();
            txtBerat.Clear();
            txtTotalBiaya.Clear();
            selectedIdOrder = -1;
            selectedKodeOrder = "";
            dgvLaundry.ClearSelection();
            txtKodeOrder.Focus();

        }
        private void TampilData()
        {
            MySqlConnection con = new MySqlConnection(connStr);
            try
            {
                con.Open();
                string query = "select * from tb_order_laundry";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter ad = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                ad.Fill(dt);
                dgvLaundry.DataSource = dt;
            }
            catch(Exception ex) 
            {

            }



        }

        

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            TampilData();
            BersihkanForm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedIdOrder == -1)
            {
                MessageBox.Show("pilih data yang ingin dihapus terlebih dahulu", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string sql = "DELETE FROM tb_order_laundry WHERE id_order = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", selectedIdOrder);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data order berhasil dihapus" + MessageBoxButtons.OK);
                    BersihkanForm();
                    TampilData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data:\n");
                }
                BersihkanForm();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void button4_click(object sender, EventArgs e)
        {
            dgvLaundry.Rows.Clear();

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id_order, kode_order, nama_pelanggan, jenis_layanan, berat_kg, total_biaya, status_cucian FROM tb_order_laundry WHERE nama_pelanggan LIKE @keyword OR kode_order LIKE @keyword ORDER BY id_order DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@keyword", "%" + txtCari.Text.Trim() + "%");

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["id_order"]);
                            string kode = reader["kode_order"].ToString();
                            string pelanggan = reader["nama_pelanggan"].ToString();
                            string layanan = reader["jenis_layanan"].ToString();
                            int berat = Convert.ToInt32(reader["berat_kg"]);
                            int biaya = Convert.ToInt32(reader["total_biaya"]);
                            string status = reader["status_cucian"].ToString();

                            dgvLaundry.Rows.Add(id, kode, pelanggan, layanan, berat, biaya.ToString("N0"), status);
                        }
                    }

                    BersihkanForm();

                    dgvLaundry.ClearSelection();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mencari data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKodeOrder.Text) ||
                string.IsNullOrWhiteSpace(txtNamaPelanggan.Text) ||
                string.IsNullOrWhiteSpace(txtJenisLayanan.Text) ||
                string.IsNullOrWhiteSpace(txtBerat.Text) ||
                string.IsNullOrWhiteSpace(txtTotalBiaya.Text))
            {
                MessageBox.Show("Semua kolom wajib diisi");
                return;
            }

            if (!int.TryParse(txtBerat.Text.Trim(), out int berat) ||
                !int.TryParse(txtTotalBiaya.Text.Trim(), out int totalBiaya) ||
                berat <= 0 || totalBiaya <= 0)
            {
                MessageBox.Show("berat dan total harus lebih dari 0");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string sql = "INSERT INTO tb_order_laundry (kode_order, nama_pelanggan, jenis_layanan, berat_kg, total_biaya, status_cucian) VALUES (@kode, @pelanggan, @layanan, @berat, @biaya, 'Proses')";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kode", txtKodeOrder.Text.Trim());
                    cmd.Parameters.AddWithValue("@pelanggan", txtNamaPelanggan.Text.Trim());
                    cmd.Parameters.AddWithValue("@layanan", txtJenisLayanan.Text.Trim());
                    cmd.Parameters.AddWithValue("@berat", berat);
                    cmd.Parameters.AddWithValue("@biaya", totalBiaya);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Data order berhasil ditambahkan");
                    TampilData();
                    BersihkanForm();

                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                    {
                        MessageBox.Show("Kode order sudah terdaftar");
                        txtKodeOrder.Focus();
                        TampilData();
                    }
                    else
                    {
                        MessageBox.Show("Terjadi kesalahan database:\n");
                    }
                }
            }
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanForm();
            TampilData();
        }
    }
}
