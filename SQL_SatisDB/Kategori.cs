using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SQL_SatisDB
{
    public partial class Kategori : Form
    {
        public Kategori()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=SatisVT;Integrated Security=True;TrustServerCertificate=True;");
        private void ListeleKategori()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT * FROM KATEGORI", baglanti);
            SqlDataAdapter da = new SqlDataAdapter(komut);
            DataTable dt2 = new DataTable();
            da.Fill(dt2);
            dataGridView1.DataSource = dt2;
            baglanti.Close();
        }
        private void Urunler_Load(object sender, EventArgs e)
        {
            ListeleKategori();
        }
        private void Listele_Click(object sender, EventArgs e)
        {
            ListeleKategori();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("insert into KATEGORI (KATEGORI_AD) values (@p1)", baglanti);
            komut3.Parameters.AddWithValue("@p1", TxtKategoriAd.Text);
            komut3.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kategori Eklendi");
        }

        private void TxtKategoriID_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut4 = new SqlCommand("delete from KATEGORI where KATEGORI_ID=@p2", baglanti);
            komut4.Parameters.AddWithValue("@p2", TxtKategoriID.Text);
            komut4.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kategori Silindi");


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtKategoriID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            TxtKategoriAd.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
        }

        private void TxtGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut5 = new SqlCommand("update KATEGORI set KATEGORI_AD=@p1 where KATEGORI_ID=@p2", baglanti);
            komut5.Parameters.AddWithValue("@p1", TxtKategoriAd.Text);
            komut5.Parameters.AddWithValue("@p2", TxtKategoriID.Text);
            komut5.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kategori Güncellendi");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
