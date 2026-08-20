using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
namespace SQL_SatisDB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=SatisVT;Integrated Security=True;TrustServerCertificate=True;");
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Kategori urun = new Kategori();
            urun.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Hareketler hrkt = new();
            hrkt.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void btnMusteri_MouseClick(object sender, MouseEventArgs e)
        {
            FrmMusteri fr = new FrmMusteri();
            fr.Show();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void dataKritikListe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {

        }

        private void chart1_Click_1(object sender, EventArgs e)
        {

        }

        private void dataKritikListe_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void dataKritikListe_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chart1_Click_2(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlCommand komut = new("exec URUN_DURUM", baglanti);
            SqlDataAdapter ad = new(komut);
            DataTable dt = new DataTable();
            ad.Fill(dt);
            dataKritikListe.DataSource = dt;
        }

        private void chart1_Click_3(object sender, EventArgs e)
        {

        }

        private void chart1_Click_4(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Personeller prs = new();
            prs.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new("select TOPLAM from KASA", baglanti);
            string parametre = komut.ExecuteScalar().ToString();

            MessageBox.Show($"Kasadaki toplam para : {parametre}", "Kasa", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            baglanti.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Urunler urn = new();
            urn.Show();
        }
    }
}
