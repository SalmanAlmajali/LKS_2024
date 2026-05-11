using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LKS_2024
{
    public partial class FormNavigasiAdmin : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LevelUser { get; set; } = string.Empty;

        // Variabel untuk Paging
        int currentPage = 1;
        int pageSize = 6; // Menampilkan 10 baris per halaman

        public FormNavigasiAdmin()
        {
            InitializeComponent();
        }

        private void LoadLogData()
        {
            try
            {
                Koneksi konn = new Koneksi();
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();

                    // Offset menghitung baris mana yang harus dilewati
                    // Hal 1: (1-1) * 6 = 0 baris dilewati
                    // Hal 2: (2-1) * 6 = 6 baris dilewati (Baris 7 jadi yang pertama muncul)
                    int offset = (currentPage - 1) * pageSize;

                    string query = $@"SELECT u.username AS [Username], 
                                    l.waktu AS [Waktu], 
                                    l.aktivitas AS [Aktivitas] 
                             FROM tbl_log l 
                             JOIN tbl_user u ON l.id_user = u.id_user 
                             WHERE l.aktivitas LIKE '%login%' OR l.aktivitas LIKE '%logout%'
                             ORDER BY l.waktu DESC
                             OFFSET {offset} ROWS FETCH NEXT {pageSize} ROWS ONLY";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvLog.DataSource = dt;

                    lblPage.Text = currentPage.ToString();
                    AturWarnaLog();
                    FormatGrid();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void FormatGrid()
        {
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLog.AllowUserToAddRows = false;
            dgvLog.RowHeadersVisible = false;
            dgvLog.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void AturWarnaLog()
        {
            foreach (DataGridViewRow row in dgvLog.Rows)
            {
                
             
                if (row.Cells[2].Value != null)
                {
                    string status = row.Cells[2].Value.ToString().ToLower();

                   
                    row.Cells[1].Style.ForeColor = Color.Black;

                    if (status.Contains("login"))
                    {
                        row.Cells[2].Style.ForeColor = Color.Green;
                        row.Cells[2].Value = "Login";
                    }
                    else if (status.Contains("logout"))
                    {
                        row.Cells[2].Style.ForeColor = Color.Red;
                        row.Cells[2].Value = "Logout";
                    }
                }
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                currentPage = 1; // Reset ke hal 1 saat filter baru
                Koneksi konn = new Koneksi();
                using (SqlConnection conn = konn.GetConn())
                {
                    conn.Open();
                    string query = @"SELECT u.username AS [Username], l.waktu AS [Waktu], l.aktivitas AS [Aktivitas] 
                                     FROM tbl_log l 
                                     JOIN tbl_user u ON l.id_user = u.id_user 
                                     WHERE (l.aktivitas LIKE '%login%' OR l.aktivitas LIKE '%logout%')
                                     AND CAST(l.waktu AS DATE) >= @start AND CAST(l.waktu AS DATE) <= @end 
                                     ORDER BY l.waktu DESC";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@start", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@end", dtpEnd.Value.Date);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvLog.DataSource = dt;

                   
                    FormatGrid();
                }
            }
            catch (Exception ex) { MessageBox.Show("Filter Gagal: " + ex.Message); }
        }

        
        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadLogData();
            }
        }

       
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvLog.Rows.Count == pageSize)
            {
                currentPage++;
                LoadLogData();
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

        private void FormNavigasiAdmin_Load(object sender, EventArgs e)
        {
            LoadLogData();
        }

        private void btnKelolaUser_Click(object sender, EventArgs e)

        {

            FormKelolaUser user = new FormKelolaUser();

            user.Show();

            this.Hide();

        }

        private void btnKelolaLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan user = new FormLaporan();
            user.Show();
            this.Hide();
        }
    }
}