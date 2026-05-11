using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace LKS_2024
{
    public partial class FormLaporan : Form
    {
        Koneksi konn = new Koneksi();
        int currentPage = 1;
        int pageSize = 6;

        public FormLaporan()
        {
            InitializeComponent();
        }

        private void FormLaporan_Load(object sender, EventArgs e)
        {
            TampilSemuaData();
        }

        private void TampilSemuaData()
        {
            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    // Di dalam TampilSemuaData() dan TampilDataBerdasarkanPeriode()
                    string query = @"SELECT 
                    t.no_transaksi, 
                    t.tgl_transaksi, 
                    t.total_bayar, 
                    u.nama AS nama_user,     -- Beri alias nama_user
                    p.nama AS nama_pelanggan -- Beri alias nama_pelanggan
                FROM tbl_transaksi t
                INNER JOIN tbl_user u ON t.id_user = u.id_user
                INNER JOIN tbl_pelanggan p ON t.id_pelanggan = p.id_pelanggan
                ORDER BY t.tgl_transaksi DESC";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    dgvLaporan.DataSource = dt;
                    FormatGrid();
                    TampilGrafik();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            // Sembunyikan ID jika ada
            string[] idColumns = { "id_transaksi", "id_user", "id_pelanggan", "id_barang" };
            foreach (var col in idColumns)
            {
                if (dgvLaporan.Columns.Contains(col)) dgvLaporan.Columns[col].Visible = false;
            }

            // Mengubah Header berdasarkan ALIAS yang kita buat di Query tadi
            if (dgvLaporan.Columns.Contains("no_transaksi"))
                dgvLaporan.Columns["no_transaksi"].HeaderText = "No Transaksi";

            if (dgvLaporan.Columns.Contains("tgl_transaksi"))
                dgvLaporan.Columns["tgl_transaksi"].HeaderText = "Tanggal Transaksi";

            if (dgvLaporan.Columns.Contains("total_bayar"))
                dgvLaporan.Columns["total_bayar"].HeaderText = "Total Penjualan";

            if (dgvLaporan.Columns.Contains("nama_user")) // Pakai alias baru
                dgvLaporan.Columns["nama_user"].HeaderText = "Nama Kasir";

            if (dgvLaporan.Columns.Contains("nama_pelanggan")) // Pakai alias baru
                dgvLaporan.Columns["nama_pelanggan"].HeaderText = "Nama Pelanggan";

            // Format mata uang dan tanggal
            if (dgvLaporan.Columns.Contains("total_bayar"))
                dgvLaporan.Columns["total_bayar"].DefaultCellStyle.Format = "N0"; // "N0" lebih aman untuk ribuan

            if (dgvLaporan.Columns.Contains("tgl_transaksi"))
                dgvLaporan.Columns["tgl_transaksi"].DefaultCellStyle.Format = "dd MMM yyyy";

            // Pengaturan tampilan Grid
            dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLaporan.AllowUserToAddRows = false;
            dgvLaporan.ReadOnly = true;
            dgvLaporan.RowHeadersVisible = false;
        }

        private void TampilGrafik()
        {
            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    // Query untuk menjumlahkan total_bayar per tanggal
                    string query = @"SELECT tgl_transaksi, SUM(total_bayar) AS Omset 
                            FROM tbl_transaksi 
                            GROUP BY tgl_transaksi 
                            ORDER BY tgl_transaksi ASC";

                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    // Bersihkan data lama di grafik
                    chart1.Series["Series1"].Points.Clear();
                    chart1.Series["Series1"].Name = "Omset"; // Ganti nama legenda jadi Omset

                    // Masukkan data dari database ke grafik
                    foreach (DataRow row in dt.Rows)
                    {
                        // Ambil tanggal (X) dan total bayar (Y)
                        string tanggal = Convert.ToDateTime(row["tgl_transaksi"]).ToString("dd/MM");
                        double omset = Convert.ToDouble(row["Omset"]);

                        chart1.Series["Omset"].Points.AddXY(tanggal, omset);
                    }

                    // Opsional: Atur warna bar agar biru seperti contoh
                    chart1.Series["Omset"].Color = Color.FromArgb(52, 152, 219);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat grafik: " + ex.Message);
            }
        }


        private void TampilDataBerdasarkanPeriode()
        {
            using (SqlConnection conn = konn.GetConn())
            {
                conn.Open();
                // Query dengan WHERE untuk filter tanggal
                string query = @"SELECT t.no_transaksi, t.tgl_transaksi, t.total_bayar, 
                        u.nama AS nama, p.nama AS nama
                        FROM tbl_transaksi t
                        INNER JOIN tbl_user u ON t.id_user = u.id_user
                        INNER JOIN tbl_pelanggan p ON t.id_pelanggan = p.id_pelanggan
                        WHERE t.tgl_transaksi BETWEEN @tglAwal AND @tglAkhir
                        ORDER BY t.tgl_transaksi DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@tglAwal", dtpAwal.Value.Date);
                cmd.Parameters.AddWithValue("@tglAkhir", dtpAkhir.Value.Date);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dgvLaporan.DataSource = dt;
                FormatGrid();
            }
        }

        // Panggil fungsi ini di Klik Tombol Filter
        private void btnFilter_Click(object sender, EventArgs e)
        {
            TampilDataBerdasarkanPeriode();
        }
        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                TampilSemuaData();
            }
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            // Cek apakah data di halaman saat ini memang penuh (6 baris)
            // Kalau kurang dari 6, berarti sudah tidak ada data lagi di halaman berikutnya
            if (dgvLaporan.Rows.Count == pageSize)
            {
                currentPage++;
                TampilSemuaData();
            }
            else
            {
                MessageBox.Show("Sudah mencapai halaman terakhir.");
            }
        }

        private void btnLogActivity_Click(object sender, EventArgs e)
        {
            FormNavigasiAdmin log = new FormNavigasiAdmin();
            log.Show();
            this.Hide();
        }



        private void btnKelolaUser_Click(object sender, EventArgs e)

        {

            FormKelolaUser user = new FormKelolaUser();

            user.Show();

            this.Hide();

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

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    string query = @"SELECT tgl_transaksi, SUM(total_bayar) AS Omset 
                            FROM tbl_transaksi 
                            WHERE tgl_transaksi BETWEEN @tglAwal AND @tglAkhir
                            GROUP BY tgl_transaksi 
                            ORDER BY tgl_transaksi ASC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@tglAwal", dtpAwal.Value.Date);
                    cmd.Parameters.AddWithValue("@tglAkhir", dtpAkhir.Value.Date);

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    // 1. Bersihkan semua Series yang ada di Chart (biar gak bentrok)
                    chart1.Series.Clear();

                    // 2. Buat Series baru langsung lewat kode
                    var s = chart1.Series.Add("Omset");
                    s.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

                    // 3. Masukkan data
                    foreach (DataRow row in dt.Rows)
                    {
                        string tgl = Convert.ToDateTime(row["tgl_transaksi"]).ToString("dd/MM");
                        s.Points.AddXY(tgl, row["Omset"]);
                    }

                    // 4. Kasih warna biru biar mirip contoh soal
                    s.Color = Color.SteelBlue;

                    MessageBox.Show("Laporan Berhasil Di-generate!", "Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}