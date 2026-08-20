using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SQL_SatisDB
{
    public partial class Personeller : Form
    {
        public Personeller()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=SatisVT;Integrated Security=True;TrustServerCertificate=True;");
        private void ListelePersonel()
        {
            baglanti.Open();
            SqlCommand komut = new("select * from PERSONEL", baglanti);
            SqlDataAdapter da = new(komut);
            DataTable dr = new();
            da.Fill(dr);
            dataGridView1.DataSource = dr;
            baglanti.Close();
        }
        private void Listele_Click(object sender, EventArgs e)
        {
            ListelePersonel();
        }

        private void Personeller_Load(object sender, EventArgs e)
        {
            ListelePersonel();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            TxtPersonelID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            TxtKategoriAd.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
        }

        private void TxtPersonelID_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new("insert into PERSONEL (PERSONEL_ADSOYAD) values (@adsoyad)", baglanti);
            komut.Parameters.AddWithValue("@adsoyad", TxtKategoriAd.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            ListelePersonel();
            MessageBox.Show("Personel başarıyla eklendi.", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new("delete PERSONEL where PERSONEL_ID = @id", baglanti);
            komut.Parameters.AddWithValue("@id", TxtPersonelID.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            ListelePersonel();
            MessageBox.Show($"{TxtKategoriAd.Text} başarıyla silindi.", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void TxtGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new("update PERSONEL set PERSONEL_ADSOYAD=@adsoyad where PERSONEL_ID=@id", baglanti);
            komut.Parameters.AddWithValue("@id", TxtPersonelID.Text);
            komut.Parameters.AddWithValue("@adsoyad", TxtKategoriAd.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            ListelePersonel();
            MessageBox.Show($"{TxtKategoriAd.Text} başarıyla güncellendi.", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }
    }
}
