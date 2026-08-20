using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SQL_SatisDB
{
    public partial class Hareketler : Form
    {
        public Hareketler()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=SatisVT;Integrated Security=True;TrustServerCertificate=True;");

        private void Hareketler_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new("select * from HAREKET",baglanti);
            SqlDataAdapter da = new(komut);
            DataTable dt = new();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();

        }
    }
}
