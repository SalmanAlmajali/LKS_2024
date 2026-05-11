using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace LKS_2024
{
    public partial class FormKelolaBarang : Form
    {
        // Variabel koneksi agar bisa dipakai di seluruh fungsi
        Koneksi konn = new Koneksi();
        int currentPage = 1;
        int pageSize = 6;
        string idTerpilih = "";

        public FormKelolaBarang()
        {
            InitializeComponent();
        }

        // Jalankan saat form dibuka
        private void FormKelolaBarang_Load(object sender, EventArgs e)
        {
            TampilData();
            Bersihkan();
        }

        // Fungsi menampilkan data ke DataGridView
        void TampilData()
        {
            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    int offset = (currentPage - 1) * pageSize;

                    string query = @"SELECT id_barang, kode_barang, nama_barang, expired_date, jumlah_barang, satuan, harga_satuan 
                             FROM tbl_barang 
                             ORDER BY id_barang ASC 
                             OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@offset", offset);
                    cmd.Parameters.AddWithValue("@limit", pageSize);

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    // PENTING: Bersihkan DataSource grid sebelum diisi data baru
                    dgvBarang.DataSource = null;

                    sda.Fill(dt);
                    dgvBarang.DataSource = dt;

                    if (dgvBarang.Columns.Contains("id_barang"))
                        dgvBarang.Columns["id_barang"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Gagal: " + ex.Message); }
        }

        // Fungsi membersihkan form input
        void Bersihkan()
        {
            txtKodeBarang.Clear();
            txtNamaBarang.Clear();
            nmrJumlah.Value = 0;
            txtHarga.Clear();
            cbSatuan.SelectedIndex = -1;
            dtpExpired.Value = DateTime.Now;
        }


        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (txtKodeBarang.Text == "" || txtNamaBarang.Text == "" || txtHarga.Text == "")
            {
                MessageBox.Show("Data belum lengkap!");
                return;
            }

            DialogResult dr = MessageBox.Show("Apakah Anda yakin ingin menambah data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    SqlConnection conn = konn.GetConn();
                    conn.Open();
                    string query = "INSERT INTO tbl_barang (kode_barang, nama_barang, expired_date, jumlah_barang, satuan, harga_satuan) VALUES('" + txtKodeBarang.Text + "','" + txtNamaBarang.Text + "','" + dtpExpired.Value.ToString("yyyy-MM-dd") + "','" + nmrJumlah.Value + "','" + cbSatuan.Text + "','" + txtHarga.Text + "')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil disimpan!");
                    TampilData();
                    Bersihkan();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal simpan: " + ex.Message);
                }
            }
        }
        private void dgvBarang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBarang.Rows[e.RowIndex];

                // Cek apakah kolom pertama (id_barang) tidak null
                if (row.Cells[0].Value != DBNull.Value)
                {
                    idTerpilih = row.Cells[0].Value.ToString();
                    txtKodeBarang.Text = row.Cells[1].Value.ToString();
                    txtNamaBarang.Text = row.Cells[2].Value.ToString();
                    dtpExpired.Value = Convert.ToDateTime(row.Cells[3].Value);
                    nmrJumlah.Value = Convert.ToDecimal(row.Cells[4].Value);
                    cbSatuan.Text = row.Cells[5].Value.ToString();
                    txtHarga.Text = row.Cells[6].Value.ToString();
                }
            }
        }

        // Validasi hanya angka untuk Harga
        private void txtHarga_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idTerpilih))
            {
                MessageBox.Show("Klik dulu baris di tabel yang mau dihapus!", "Peringatan");
                return;
            }

            if (MessageBox.Show($"Yakin ingin menghapus {txtNamaBarang.Text}?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = konn.GetConn())
                    {
                        conn.Open();
                        // Hapus berdasarkan id_barang (Primary Key angka)
                        string query = "DELETE FROM tbl_barang WHERE id_barang = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", idTerpilih);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Barang berhasil dihapus!");
                        conn.Close();
                    }
                    TampilData();
                    Bersihkan();
                    idTerpilih = ""; // Reset
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idTerpilih))
            {
                MessageBox.Show("Klik dulu baris di tabel yang mau diedit!", "Info");
                return;
            }

            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    string query = "UPDATE tbl_barang SET kode_barang=@kode, nama_barang=@nama, " +
                                   "expired_date=@exp, jumlah_barang=@jml, satuan=@sat, harga_satuan=@hrg " +
                                   "WHERE id_barang=@id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@kode", txtKodeBarang.Text);
                    cmd.Parameters.AddWithValue("@nama", txtNamaBarang.Text);
                    cmd.Parameters.AddWithValue("@exp", dtpExpired.Value);
                    cmd.Parameters.AddWithValue("@jml", nmrJumlah.Value);
                    cmd.Parameters.AddWithValue("@sat", cbSatuan.Text);
                    cmd.Parameters.AddWithValue("@hrg", txtHarga.Text);
                    cmd.Parameters.AddWithValue("@id", idTerpilih); // ID yang didapat dari CellClick

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data barang berhasil diperbarui!");
                    conn.Close();
                }
                TampilData();
                Bersihkan();
                idTerpilih = "";
            }
            catch (Exception ex) { MessageBox.Show("Gagal Ubah: " + ex.Message); }
        }

        int GetTotalData()
        {
            int total = 0;
            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM tbl_barang";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    total = (int)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            return total;
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                TampilData();
            }
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            int totalData = GetTotalData();
            // Hitung apakah halaman sekarang dikali ukuran halaman masih kurang dari total data
            if (currentPage * pageSize < totalData)
            {
                currentPage++;
                TampilData();
            }
            else
            {
                MessageBox.Show("Sudah mencapai halaman terakhir.");
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Koneksi konn = new Koneksi();
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    // idUserAktif harus diambil dari variabel yang menyimpan siapa yang sedang login
                    string queryLog = "INSERT INTO tbl_log (waktu, aktivitas, id_user) VALUES (GETDATE(), 'Logout dari sistem', @id)";
                    SqlCommand cmd = new SqlCommand(queryLog, conn);
                    cmd.Parameters.AddWithValue("@id", 1); // Ganti dengan ID user yang sedang aktif
                    cmd.ExecuteNonQuery();
                }

                Form1 login = new Form1();
                login.Show();
                this.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    // Tambahkan spasi sebelum kata FROM
                    string query = "SELECT id_barang, kode_barang, nama_barang, expired_date, jumlah_barang, satuan, harga_satuan " +
                                   " FROM tbl_barang WHERE nama_barang LIKE @cari";

                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.SelectCommand.Parameters.AddWithValue("@cari", "%" + txtSearch.Text + "%");

                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dgvBarang.DataSource = dt;

                    if (dgvBarang.Columns.Contains("id_barang"))
                        dgvBarang.Columns["id_barang"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari: " + ex.Message);
            }
        }
    }
}
