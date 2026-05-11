using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LKS_2024
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var cn = new Koneksi().GetConn())
                try
                {
                    cn.Open();
                    var cmd = new SqlCommand("SELECT * FROM tbl_user WHERE username=@u AND password=@p", cn);
                    cmd.Parameters.AddWithValue("@u", txtUserName.Text);
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt); // Pakai Fill supaya Reader langsung tertutup otomatis

                    if (dt.Rows.Count > 0)
                    {
                        var r = dt.Rows[0];
                        new SqlCommand($"INSERT INTO tbl_log VALUES (GETDATE(),'Login','{r["id_user"]}')", cn).ExecuteNonQuery();

                        string role = r["tipe_user"].ToString().ToLower();
                        if (role == "admin") new FormNavigasiAdmin().Show();
                        else if (role == "kasir") new FormTransaksi().Show();
                        else new FormKelolaBarang().Show();
                        this.Hide();
                    }
                    else MessageBox.Show("Gagal!");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtUserName.Focus();
        }
    }
}