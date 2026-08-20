namespace SQL_SatisDB
{
    partial class FrmMusteri
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMusteri));
            TxtKategoriAd = new TextBox();
            TxtMusteriID = new TextBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            BtnDelete = new Button();
            pictureBox2 = new PictureBox();
            BtnKaydet = new Button();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            BtnGuncelle = new Button();
            BtnListele = new Button();
            pictureBox5 = new PictureBox();
            BtnAra = new Button();
            cmbSehir = new ComboBox();
            label4 = new Label();
            TxtBakiye = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // TxtKategoriAd
            // 
            TxtKategoriAd.BackColor = SystemColors.GradientActiveCaption;
            TxtKategoriAd.Location = new Point(193, 72);
            TxtKategoriAd.Name = "TxtKategoriAd";
            TxtKategoriAd.Size = new Size(125, 27);
            TxtKategoriAd.TabIndex = 27;
            TxtKategoriAd.TextChanged += TxtKategoriAd_TextChanged;
            // 
            // TxtMusteriID
            // 
            TxtMusteriID.BackColor = SystemColors.ActiveCaption;
            TxtMusteriID.Location = new Point(193, 39);
            TxtMusteriID.Name = "TxtMusteriID";
            TxtMusteriID.Size = new Size(125, 27);
            TxtMusteriID.TabIndex = 26;
            TxtMusteriID.TextChanged += TxtMusteriID_TextChanged;
            // 
            // pictureBox4
            // 
            pictureBox4.Cursor = Cursors.Hand;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(68, 323);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(48, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 25;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(68, 285);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(48, 32);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 23;
            pictureBox3.TabStop = false;
            // 
            // BtnDelete
            // 
            BtnDelete.Cursor = Cursors.Hand;
            BtnDelete.FlatAppearance.BorderSize = 0;
            BtnDelete.FlatStyle = FlatStyle.Flat;
            BtnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDelete.ForeColor = Color.White;
            BtnDelete.Location = new Point(122, 285);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(205, 32);
            BtnDelete.TabIndex = 22;
            BtnDelete.Text = "Sil";
            BtnDelete.TextAlign = ContentAlignment.TopCenter;
            BtnDelete.UseVisualStyleBackColor = true;
            BtnDelete.Click += BtnDelete_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(68, 247);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(48, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 21;
            pictureBox2.TabStop = false;
            // 
            // BtnKaydet
            // 
            BtnKaydet.Cursor = Cursors.Hand;
            BtnKaydet.FlatAppearance.BorderSize = 0;
            BtnKaydet.FlatStyle = FlatStyle.Flat;
            BtnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnKaydet.ForeColor = Color.White;
            BtnKaydet.Location = new Point(122, 247);
            BtnKaydet.Name = "BtnKaydet";
            BtnKaydet.Size = new Size(205, 32);
            BtnKaydet.TabIndex = 20;
            BtnKaydet.Text = "Kaydet";
            BtnKaydet.TextAlign = ContentAlignment.TopCenter;
            BtnKaydet.UseVisualStyleBackColor = true;
            BtnKaydet.Click += BtnKaydet_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(68, 204);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 32);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(6, 71);
            label2.Name = "label2";
            label2.Size = new Size(187, 28);
            label2.TabIndex = 17;
            label2.Text = "Müşteri Ad-Soyad:";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(70, 36);
            label1.Name = "label1";
            label1.Size = new Size(117, 28);
            label1.TabIndex = 16;
            label1.Text = "Müşteri ID:";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 64);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(567, 437);
            dataGridView1.TabIndex = 15;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnGuncelle);
            groupBox1.Controls.Add(BtnListele);
            groupBox1.Controls.Add(pictureBox5);
            groupBox1.Controls.Add(BtnAra);
            groupBox1.Controls.Add(cmbSehir);
            groupBox1.Controls.Add(pictureBox4);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(TxtBakiye);
            groupBox1.Controls.Add(BtnDelete);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(pictureBox2);
            groupBox1.Controls.Add(TxtKategoriAd);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(TxtMusteriID);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(BtnKaydet);
            groupBox1.Location = new Point(579, -2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 451);
            groupBox1.TabIndex = 28;
            groupBox1.TabStop = false;
            // 
            // BtnGuncelle
            // 
            BtnGuncelle.Cursor = Cursors.Hand;
            BtnGuncelle.FlatAppearance.BorderSize = 0;
            BtnGuncelle.FlatStyle = FlatStyle.Flat;
            BtnGuncelle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnGuncelle.ForeColor = Color.White;
            BtnGuncelle.Location = new Point(122, 323);
            BtnGuncelle.Name = "BtnGuncelle";
            BtnGuncelle.Size = new Size(205, 32);
            BtnGuncelle.TabIndex = 36;
            BtnGuncelle.Text = "Güncelle";
            BtnGuncelle.TextAlign = ContentAlignment.TopCenter;
            BtnGuncelle.UseVisualStyleBackColor = true;
            BtnGuncelle.Click += BtnGuncelle_Click;
            // 
            // BtnListele
            // 
            BtnListele.Cursor = Cursors.Hand;
            BtnListele.FlatAppearance.BorderSize = 0;
            BtnListele.FlatStyle = FlatStyle.Flat;
            BtnListele.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnListele.ForeColor = Color.White;
            BtnListele.Location = new Point(122, 204);
            BtnListele.Name = "BtnListele";
            BtnListele.Size = new Size(205, 32);
            BtnListele.TabIndex = 35;
            BtnListele.Text = "Listele";
            BtnListele.TextAlign = ContentAlignment.TopCenter;
            BtnListele.UseVisualStyleBackColor = true;
            BtnListele.Click += BtnListele_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Cursor = Cursors.Hand;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(68, 361);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(48, 32);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 34;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // BtnAra
            // 
            BtnAra.Cursor = Cursors.Hand;
            BtnAra.FlatAppearance.BorderSize = 0;
            BtnAra.FlatStyle = FlatStyle.Flat;
            BtnAra.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnAra.ForeColor = Color.White;
            BtnAra.Location = new Point(122, 361);
            BtnAra.Name = "BtnAra";
            BtnAra.Size = new Size(205, 32);
            BtnAra.TabIndex = 33;
            BtnAra.Text = "Ara";
            BtnAra.TextAlign = ContentAlignment.TopCenter;
            BtnAra.UseVisualStyleBackColor = true;
            BtnAra.Click += Ara_Click;
            // 
            // cmbSehir
            // 
            cmbSehir.FormattingEnabled = true;
            cmbSehir.Location = new Point(193, 105);
            cmbSehir.Name = "cmbSehir";
            cmbSehir.Size = new Size(151, 28);
            cmbSehir.TabIndex = 32;
            cmbSehir.SelectedIndexChanged += cmbSehir_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(42, 105);
            label4.Name = "label4";
            label4.Size = new Size(145, 28);
            label4.TabIndex = 30;
            label4.Text = "Müşteri Şehir:";
            // 
            // TxtBakiye
            // 
            TxtBakiye.BackColor = SystemColors.GradientActiveCaption;
            TxtBakiye.Location = new Point(193, 144);
            TxtBakiye.Name = "TxtBakiye";
            TxtBakiye.Size = new Size(125, 27);
            TxtBakiye.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(28, 144);
            label3.Name = "label3";
            label3.Size = new Size(159, 28);
            label3.TabIndex = 28;
            label3.Text = "Müşteri Bakiye:";
            // 
            // FrmMusteri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 64);
            ClientSize = new Size(935, 450);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmMusteri";
            Text = "Müşteri Menü";
            Load += FrmMusteri_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox TxtKategoriAd;
        private TextBox TxtMusteriID;
        private PictureBox pictureBox4;
        private Button TxtGuncelle;
        private PictureBox pictureBox3;
        private Button BtnDelete;
        private PictureBox pictureBox2;
        private Button BtnKaydet;
        private PictureBox pictureBox1;
        private Button Listele;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label4;
        private TextBox TxtBakiye;
        private Label label3;
        private ComboBox cmbSehir;
        private PictureBox pictureBox5;
        private Button BtnAra;
        private Button BtnGuncelle;
        private Button BtnListele;
    }
}