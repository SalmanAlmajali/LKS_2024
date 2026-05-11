using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; // Wajib ada untuk akses SQL Server
using System.Data;

namespace LKS_2024
{
    class Koneksi
    {
        // Ganti 'LAPTOP-XXXXXX' dengan nama Server di SSMS kamu saat login tadi
        public SqlConnection GetConn()
        {
            // Menggunakan nama server yang baru kamu temukan
            SqlConnection conn = new SqlConnection(@"Data Source=SILVERPULS\SQLEXPRESS02;Initial Catalog=LKS_2024;Integrated Security=True");
            return conn;
        }
    }
}