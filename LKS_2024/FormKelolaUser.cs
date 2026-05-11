using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace LKS_2024
{
    public partial class FormKelolaUser : Form
    {
        int currentPage = 1;
        int pageSize = 6;
        string idTerpilih = "";

        public FormKelolaUser()
        {
            InitializeComponent();
        }

        Koneksi konn = new Koneksi();

       

        void Bersihkan()
        {
            // Pastikan nama textbox ini sesuai dengan yang ada di desain kamu
            txtTelepon.Clear(); // Jika ini digunakan untuk menampung ID sementara
            txtNama.Clear();
            txtAlamat.Clear(); // Tambahkan jika ada field alamat di desain
            cbTipeUser.SelectedIndex = -1;
        }

        private void SetActiveButton(Button btnAktif)
        {
            btnKelolaUser.BackColor = Color.White;
            btnKelolaLaporan.BackColor = Color.White;
            btnLogActivity.BackColor = Color.White;

            btnKelolaUser.ForeColor = Color.Black;
            btnKelolaLaporan.ForeColor = Color.Black;
            btnLogActivity.ForeColor = Color.Black;

            if (btnAktif != null)
            {
                btnAktif.BackColor = Color.DodgerBlue;
                btnAktif.ForeColor = Color.White;
            }
        }

        // --- LOGIKA CRUD ---

        void TampilData()
        {
            SqlConnection conn = konn.GetConn();
            try
            {
                // 1. Ambil data (Pastikan urutannya benar)
                string query = "SELECT tipe_user, nama, alamat, telepon, id_user, username, password FROM tbl_user";
                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dgvUser.DataSource = dt;

                // 2. Cek apakah data berhasil ditarik sebelum merapikan
                if (dgvUser.Columns.Count > 0)
                {
                    // Menggunakan Indeks [0, 1, 2...] jauh lebih aman daripada nama kolom
                    dgvUser.Columns[0].HeaderText = "Tipe User";
                    dgvUser.Columns[1].HeaderText = "Nama User";
                    dgvUser.Columns[2].HeaderText = "Alamat";
                    dgvUser.Columns[3].HeaderText = "Telepon";

                    // Sembunyikan ID (kolom ke-4), Username (ke-5), dan Password (ke-6)
                    dgvUser.Columns[4].Visible = false;
                    dgvUser.Columns[5].Visible = false;
                    dgvUser.Columns[6].Visible = false;

                    dgvUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvUser.RowHeadersVisible = false;
                }
            }
            catch (Exception ex)
            {
                // Jika masih error, MessageBox ini akan kasih tahu baris mana yang bermasalah
                MessageBox.Show("Ada yang salah di database atau nama kolom: " + ex.Message);
            }
        }

        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Pastikan yang diklik bukan judul kolom
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvUser.Rows[e.RowIndex];

                // Ambil ID dari kolom ke-4 (id_user)
                idTerpilih = row.Cells[4].Value.ToString();

                // Tes apakah ID berhasil diambil
                MessageBox.Show("Sistem berhasil memilih ID: " + idTerpilih);

                cbTipeUser.Text = row.Cells[0].Value.ToString();
                txtNama.Text = row.Cells[1].Value.ToString();
                txtAlamat.Text = row.Cells[2].Value.ToString();
                txtTelepon.Text = row.Cells[3].Value.ToString();
                txtUsername.Text = row.Cells[5].Value.ToString();
                txtPassword.Text = row.Cells[6].Value.ToString();
            }
        }

        private void FormKelolaUser_Load(object sender, EventArgs e)
        {
            TampilData();
            SetActiveButton(btnKelolaUser);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (txtNama.Text == "" || txtUsername.Text == "" || txtPassword.Text == "" || cbTipeUser.Text == "" || txtAlamat.Text == "" || txtTelepon.Text == "")
            {
                MessageBox.Show("Semua kolom harus diisi!", "Peringatan");
            }
            else
            {
                try
                {
                    using (SqlConnection conn = konn.GetConn())
                    {
                        conn.Open();
                        // Menggunakan Parameter @ agar data Alamat & Telepon tidak NULL/Kosong
                        string query = "INSERT INTO tbl_user (nama, tipe_user, alamat, telepon) VALUES (@nama, @tipe, @alamat, @telp)";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@tipe", cbTipeUser.Text);
                        cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                        cmd.Parameters.AddWithValue("@telp", txtTelepon.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data User berhasil ditambah!");
                        conn.Close();
                    }
                    TampilData();
                    Bersihkan();
                }
                catch (Exception ex) { MessageBox.Show("Gagal Tambah: " + ex.Message); }
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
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
                  
                    string query = "UPDATE tbl_user SET nama=@nama, username=@user, password=@pass, " +
                                   "tipe_user=@tipe, alamat=@alamat, telepon=@telp WHERE id_user=@id";

                    SqlCommand cmd = new SqlCommand(query, conn);

                  
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@tipe", cbTipeUser.Text);
                    cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                    cmd.Parameters.AddWithValue("@telp", txtTelepon.Text);
                    cmd.Parameters.AddWithValue("@id", idTerpilih); 

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil diperbarui!");
                    conn.Close();
                }
                TampilData();
                Bersihkan();
                idTerpilih = ""; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Ubah: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrEmpty(idTerpilih))
            {
                MessageBox.Show("Variabel ID masih kosong! Pastikan kamu sudah klik baris di tabel sampai muncul pesan 'Sistem berhasil memilih ID'.", "Peringatan");
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show($"Yakin ingin menghapus {txtNama.Text}?", "Konfirmasi", MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.Yes)
                {
                    
                    try
                    {
                        SqlConnection conn = konn.GetConn();
                        conn.Open();

                        // 1. Hapus dulu semua log milik user ini
                        string queryLog = $"DELETE FROM tbl_log WHERE id_user = '{idTerpilih}'";
                        SqlCommand cmdLog = new SqlCommand(queryLog, conn);
                        cmdLog.ExecuteNonQuery();

                       
                        string queryUser = $"DELETE FROM tbl_user WHERE id_user = '{idTerpilih}'";
                        SqlCommand cmdUser = new SqlCommand(queryUser, conn);
                        cmdUser.ExecuteNonQuery();

                        MessageBox.Show("User dan riwayat aktivitasnya berhasil dihapus!");
                        conn.Close();
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
            }
        }


        private void btnLogActivity_Click(object sender, EventArgs e)
        {
            FormNavigasiAdmin log = new FormNavigasiAdmin();
            log.Show();
            this.Hide();
        }

        private void btnKelolaLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan user = new FormLaporan();
            user.Show();
            this.Hide();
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

            if (dgvUser.Rows.Count == pageSize)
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
                    string queryLog = "INSERT INTO tbl_log (waktu, aktivitas, id_user) VALUES (GETDATE(), 'Logout dari sistem', @id)";
                    SqlCommand cmd = new SqlCommand(queryLog, conn);
                    cmd.Parameters.AddWithValue("@id", 1); 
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
                    string query = "SELECT tipe_user, nama, alamat, telepon, id_user, username, password " +
                                   "FROM tbl_user WHERE nama LIKE @cari OR tipe_user LIKE @cari";

                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.SelectCommand.Parameters.AddWithValue("@cari", "%" + txtSearch.Text + "%");

                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    dgvUser.DataSource = dt;

                    if (dgvUser.Columns.Count > 0)
                    {
                        dgvUser.Columns[4].Visible = false;
                        dgvUser.Columns[5].Visible = false;
                        dgvUser.Columns[6].Visible = false;
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencari: " + ex.Message);
            }
        }
    }
}