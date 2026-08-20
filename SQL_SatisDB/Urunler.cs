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
    public partial class Urunler : Form
    {
        public Urunler()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=SatisVT;Integrated Security=True;TrustServerCertificate=True;");

        private void UrunListele()
        {
            baglanti.Open();
            SqlCommand komut = new("select * from URUNLER", baglanti);
            SqlDataAdapter da = new(komut);
            DataTable dt = new();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            baglanti.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Urunler_Load(object sender, EventArgs e)
        {
            UrunListele();
            baglanti.Open();
            SqlCommand komut = new("select * from KATEGORI", baglanti);
            SqlDataReader read = komut.ExecuteReader();
            while (read.Read())
                comboBox1.Items.Add(read["KATEGORI_ID"].ToString());
            baglanti.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            textBox6.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
        }

        private void Listele_Click(object sender, EventArgs e)
        {
            UrunListele();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new("insert into URUNLER (URUN_AD,URUN_MARKA,KATEGORI,URUN_ALISFIYAT,URUN_SATISFIYAT,URUN_STOK) values (@ad,@marka,@kategori,@alis,@satis,@stok)", baglanti);
            komut.Parameters.AddWithValue("@ad", textBox2.Text);
            komut.Parameters.AddWithValue("@marka", textBox3.Text);
            komut.Parameters.AddWithValue("@kategori", comboBox1.Text);
            komut.Parameters.AddWithValue("@alis", textBox4.Text);
            komut.Parameters.AddWithValue("@satis", textBox5.Text);
            komut.Parameters.AddWithValue("@stok", textBox6.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            UrunListele();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new("delete from URUNLER where URUN_ID=@id", baglanti);
            komut.Parameters.AddWithValue("@id",textBox1.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            UrunListele();
        }
    }
}
