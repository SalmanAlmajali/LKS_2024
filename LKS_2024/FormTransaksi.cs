using System;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;
using System.Windows.Forms;

namespace LKS_2024
{
    public partial class FormTransaksi : Form
    {
        Koneksi konn = new Koneksi();
        long totalBelanja = 0;

        public FormTransaksi()
        {
            InitializeComponent();
        }

        private void FormTransaksi_Load(object sender, EventArgs e)
        {
            // Tambahkan kolom secara manual jika belum ada di designer
            if (dgvKeranjang.Columns.Count == 0)
            {
                dgvKeranjang.Columns.Add("NoTrx", "No Transaksi");
                dgvKeranjang.Columns.Add("Kode", "Kode Barang");
                dgvKeranjang.Columns.Add("Nama", "Nama Barang");
                dgvKeranjang.Columns.Add("Harga", "Harga Satuan");
                dgvKeranjang.Columns.Add("Qty", "Qty");
                dgvKeranjang.Columns.Add("Total", "Total");
            }

            MuatBarang();
        }

        private void MuatBarang()
        {
            try
            {
                SqlConnection conn = konn.GetConn();
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT nama_barang FROM tbl_barang", conn);
                SqlDataReader rd = cmd.ExecuteReader();

                cbPilihMenu.Items.Clear();
                while (rd.Read())
                {
                    cbPilihMenu.Items.Add(rd["nama_barang"].ToString());
                }
                conn.Close();
            }
            catch (Exception ex) { MessageBox.Show("Gagal muat barang: " + ex.Message); }
        }

        private void cbPilihMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPilihMenu.SelectedIndex == -1) return;

            try
            {
                SqlConnection conn = konn.GetConn();
                conn.Open();
                // Ambil harga dan id_barang (penting untuk simpan transaksi nanti)
                SqlCommand cmd = new SqlCommand("SELECT harga_satuan FROM tbl_barang WHERE nama_barang = @nama", conn);
                cmd.Parameters.AddWithValue("@nama", cbPilihMenu.Text);

                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    txtHargaSatuan.Text = rd["harga_satuan"].ToString();
                }
                conn.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbPilihMenu.Text) || nmrQuantitas.Value <= 0)
            {
                MessageBox.Show("Lengkapi data barang dan jumlah!");
                return;
            }

            long harga = long.Parse(txtHargaSatuan.Text);
            long qty = (long)nmrQuantitas.Value;
            long subtotal = harga * qty;

            // SAMAKAN URUTAN INI DENGAN KOLOM DI DESIGNER:
            // Misal urutannya: No, Kode, Nama, Harga, Qty, Total
            // Karena No Transaksi & Kode belum ada variabelnya, kita pakai placeholder dulu atau sesuaikan:
            dgvKeranjang.Rows.Add(
                "TRX-" + DateTime.Now.ToString("ssmm"), // Contoh No Transaksi otomatis
                "BRG-001",                              // Placeholder Kode
                cbPilihMenu.Text,                       // Nama Barang
                harga,                                  // Harga Satuan
                qty,                                    // Qty
                subtotal                                // Total/Subtotal
            );

            totalBelanja += subtotal;
            txtTotalHarga.Text = totalBelanja.ToString();

            // Reset input
            nmrQuantitas.Value = 1; // Set ke 1 biar user tinggal tambah
            cbPilihMenu.SelectedIndex = -1;
            txtHargaSatuan.Clear();
        }

        private void txtJumlahBayar_TextChanged(object sender, EventArgs e)
        {
            if (long.TryParse(txtJumlahBayar.Text, out long bayar))
            {
                long kembali = bayar - totalBelanja;
                lblJumlahKembalian.Text = kembali >= 0 ? kembali.ToString() : "Uang Kurang";
            }
            else { lblJumlahKembalian.Text = "0"; }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dgvKeranjang.Rows.Clear();
            totalBelanja = 0;
            txtTotalHarga.Text = "0";
            txtJumlahBayar.Clear();
            lblJumlahKembalian.Text = "0";
        }

        private void txtTelepon_TextChanged(object sender, EventArgs e)
        {
            // Hindari query database jika teks terlalu pendek untuk efisiensi
            if (txtTelepon.Text.Length >= 10)
            {
                try
                {
                    using (SqlConnection conn = konn.GetConn())
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("SELECT nama FROM tbl_pelanggan WHERE telepon = @telepon", conn);
                        cmd.Parameters.AddWithValue("@telepon", txtTelepon.Text);
                        SqlDataReader rd = cmd.ExecuteReader();

                        if (rd.Read())
                        {
                            txtNamaPelanggan.Text = rd["nama"].ToString();
                            txtNamaPelanggan.ReadOnly = true; // Kunci jika data sudah ada
                        }
                        else
                        {
                            txtNamaPelanggan.Text = "";
                            txtNamaPelanggan.ReadOnly = false; // Izinkan input jika member baru
                        }
                    }
                }
                catch (Exception ex) { /* Handle error */ }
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




        private void txtCash_TextChanged(object sender, EventArgs e)
        {
            // Cek apakah angka yang diketik valid
            if (long.TryParse(txtCash.Text, out long bayar))
            {
                long kembali = bayar - totalBelanja;
                lblJumlahKembalian.Text = kembali >= 0 ? kembali.ToString("N0") : "Uang Kurang";
            }
            else
            {
                lblJumlahKembalian.Text = "0";
            }
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            // 1. Validasi awal: Keranjang dan Uang Cash tidak boleh kosong
            if (dgvKeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong! Tambahkan barang dulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtCash.Text))
            {
                MessageBox.Show("Masukkan jumlah uang Cash!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Cek apakah uang cukup
            long.TryParse(txtTotalHarga.Text, out long totalSemua);
            long.TryParse(txtDisc.Text, out long diskon);
            long.TryParse(txtCash.Text, out long cash);

            long harusBayar = totalSemua - diskon;
            if (cash < harusBayar)
            {
                MessageBox.Show("Uang Cash tidak cukup!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    // Gunakan Transaction agar jika satu gagal, semua batal (aman)
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // A. KETENTUAN NO 6: Simpan/Cek Pelanggan
                        // Cari apakah nomor telepon sudah terdaftar
                        SqlCommand cmdCekPel = new SqlCommand("SELECT id_pelanggan FROM tbl_pelanggan WHERE telepon = @telepon", conn, transaction);
                        cmdCekPel.Parameters.AddWithValue("@telepon", txtTelepon.Text);
                        object pelId = cmdCekPel.ExecuteScalar();

                        if (pelId == null) // Jika belum ada, input baru
                        {
                            SqlCommand cmdInsPel = new SqlCommand("INSERT INTO tbl_pelanggan (nama, telepon) OUTPUT INSERTED.id_pelanggan VALUES (@nama, @telepon)", conn, transaction);
                            cmdInsPel.Parameters.AddWithValue("@nama", txtNamaPelanggan.Text);
                            cmdInsPel.Parameters.AddWithValue("@telepon", txtTelepon.Text);
                            pelId = cmdInsPel.ExecuteScalar();
                        }

                        // B. KETENTUAN NO 1 & 2: Simpan Header Transaksi
                        string noTrx = "TRX-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                        string queryTrx = "INSERT INTO tbl_transaksi (no_transaksi, tgl_transaksi, total_bayar, id_pelanggan) VALUES (@no, GETDATE(), @total, @idpel)";
                        SqlCommand cmdTrx = new SqlCommand(queryTrx, conn, transaction);
                        cmdTrx.Parameters.AddWithValue("@no", noTrx);
                        cmdTrx.Parameters.AddWithValue("@total", harusBayar);
                        cmdTrx.Parameters.AddWithValue("@idpel", pelId);
                        cmdTrx.ExecuteNonQuery();

                        // C. Simpan Detail Transaksi (Looping dari DataGridView)
                        foreach (DataGridViewRow row in dgvKeranjang.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                string queryDetail = "INSERT INTO tbl_detail_transaksi (no_transaksi, nama_barang, harga, qty, subtotal) VALUES (@no, @nama, @hrg, @qty, @sub)";
                                SqlCommand cmdDet = new SqlCommand(queryDetail, conn, transaction);
                                cmdDet.Parameters.AddWithValue("@no", noTrx);
                                cmdDet.Parameters.AddWithValue("@nama", row.Cells["Nama"].Value); // Pastikan nama kolom sesuai
                                cmdDet.Parameters.AddWithValue("@hrg", row.Cells["Harga"].Value);
                                cmdDet.Parameters.AddWithValue("@qty", row.Cells["Qty"].Value);
                                cmdDet.Parameters.AddWithValue("@sub", row.Cells["Total"].Value);
                                cmdDet.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit(); // Eksekusi semua perubahan
                        MessageBox.Show("Transaksi Berhasil Disimpan!\nKembalian: Rp. " + lblJumlahKembalian.Text, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Reset Form agar siap untuk transaksi baru
                        btnReset_Click(null, null);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // Batalkan jika ada error
                        MessageBox.Show("Terjadi kesalahan saat simpan: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi Error: " + ex.Message);
            }
        }
    }
}