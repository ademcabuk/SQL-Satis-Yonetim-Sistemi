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
    public partial class FrmMusteri : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=SatisVT;Integrated Security=True;TrustServerCertificate=True;");
        public FrmMusteri()
        {
            InitializeComponent();
        }

        private void TxtKategoriAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
        void ListeleMusteri()
        {
            SqlCommand komut = new SqlCommand("SELECT * FROM MUSTERI", baglanti);
            SqlDataAdapter da = new SqlDataAdapter(komut);
            DataTable dt2 = new DataTable();
            da.Fill(dt2);
            dataGridView1.DataSource = dt2;
        }

        private void Listele_Click(object sender, EventArgs e)
        {
            ListeleMusteri();

        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO MUSTERI (MUSTERI_ADSOYAD,MUSTERI_SEHIR,MUSTERI_BAKIYE) VALUES (@p1,@p2,@p3)", baglanti);
            komut.Parameters.AddWithValue("@p1", TxtKategoriAd.Text.ToString().ToUpper());
            komut.Parameters.AddWithValue("@p2", cmbSehir.Text);
            komut.Parameters.AddWithValue("@p3", decimal.Parse(TxtBakiye.Text));
            komut.ExecuteNonQuery();
            baglanti.Close();
            ListeleMusteri();
        }

        private void FrmMusteri_Load(object sender, EventArgs e)
        {
            ListeleMusteri();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT * FROM SEHIRLER", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                cmbSehir.Items.Add(dr["SEHIR_AD"].ToString().ToUpper());
            }
            baglanti.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtMusteriID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            TxtKategoriAd.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            TxtBakiye.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            cmbSehir.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
        }

        private void Ara_Click(object sender, EventArgs e)
        {
            if (TxtKategoriAd.Text != "")
            {
                baglanti.Open();
                SqlCommand komut2 = new SqlCommand("select * from MUSTERI where MUSTERI_ADSOYAD like '%'+@p2+'%'", baglanti);
                komut2.Parameters.AddWithValue("@p2", TxtKategoriAd.Text);
                SqlDataAdapter add = new SqlDataAdapter(komut2);
                DataTable dtt = new DataTable();
                add.Fill(dtt);
                dataGridView1.DataSource = dtt;
                baglanti.Close();
            }
            else if (cmbSehir.Text != "")
            {
                baglanti.Open();
                SqlCommand komut1 = new SqlCommand("select * from MUSTERI where MUSTERI_SEHIR=@p1", baglanti);
                komut1.Parameters.AddWithValue("@p1", cmbSehir.Text);
                SqlDataAdapter ad = new SqlDataAdapter(komut1);
                DataTable dt = new DataTable();
                ad.Fill(dt);
                dataGridView1.DataSource = dt;
                baglanti.Close();
            }
            else
            {
                MessageBox.Show("Lütfen Ad veya Şehir giriniz.");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete MUSTERI where MUSTERI_ID=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", int.Parse(TxtMusteriID.Text));
            komut.ExecuteNonQuery();
            baglanti.Close();
            ListeleMusteri();
        }

        private void TxtGuncelle_Click(object sender, EventArgs e)
        {

        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update MUSTERI set MUSTERI_ADSOYAD = @p1,MUSTERI_SEHIR=@p2,MUSTERI_BAKIYE=@p3 where MUSTERI_ID=@p4", baglanti);
            komut.Parameters.AddWithValue("@p1", TxtKategoriAd.Text);
            komut.Parameters.AddWithValue("@p2", cmbSehir.Text);
            komut.Parameters.AddWithValue("@p3", decimal.Parse(TxtBakiye.Text));
            komut.Parameters.AddWithValue("@p4", int.Parse(TxtMusteriID.Text));
            komut.ExecuteNonQuery();
            baglanti.Close();
            ListeleMusteri();
        }

        private void BtnListele_Click(object sender, EventArgs e)
        {
            ListeleMusteri();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TxtMusteriID_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbSehir_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
