namespace SQL_SatisDB
{
    partial class Kategori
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Kategori));
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            Listele = new Button();
            pictureBox2 = new PictureBox();
            BtnKaydet = new Button();
            pictureBox3 = new PictureBox();
            BtnDelete = new Button();
            pictureBox4 = new PictureBox();
            TxtGuncelle = new Button();
            TxtKategoriID = new TextBox();
            TxtKategoriAd = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 64);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-5, 197);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(561, 262);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(8, 62);
            label1.Name = "label1";
            label1.Size = new Size(125, 28);
            label1.TabIndex = 1;
            label1.Text = "Kategori ID:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(8, 109);
            label2.Name = "label2";
            label2.Size = new Size(133, 28);
            label2.TabIndex = 3;
            label2.Text = "Kategori adı:";
            label2.Click += label2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(290, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 32);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Listele
            // 
            Listele.Cursor = Cursors.Hand;
            Listele.FlatAppearance.BorderSize = 0;
            Listele.FlatStyle = FlatStyle.Flat;
            Listele.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Listele.ForeColor = Color.White;
            Listele.Location = new Point(335, 23);
            Listele.Name = "Listele";
            Listele.Size = new Size(205, 32);
            Listele.TabIndex = 5;
            Listele.Text = "Listele";
            Listele.UseVisualStyleBackColor = true;
            Listele.Click += Listele_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(290, 66);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(48, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // BtnKaydet
            // 
            BtnKaydet.Cursor = Cursors.Hand;
            BtnKaydet.FlatAppearance.BorderSize = 0;
            BtnKaydet.FlatStyle = FlatStyle.Flat;
            BtnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnKaydet.ForeColor = Color.White;
            BtnKaydet.Location = new Point(335, 66);
            BtnKaydet.Name = "BtnKaydet";
            BtnKaydet.Size = new Size(205, 32);
            BtnKaydet.TabIndex = 7;
            BtnKaydet.Text = "Kaydet";
            BtnKaydet.UseVisualStyleBackColor = true;
            BtnKaydet.Click += button2_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Cursor = Cursors.Hand;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(290, 104);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(48, 32);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            // 
            // BtnDelete
            // 
            BtnDelete.Cursor = Cursors.Hand;
            BtnDelete.FlatAppearance.BorderSize = 0;
            BtnDelete.FlatStyle = FlatStyle.Flat;
            BtnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BtnDelete.ForeColor = Color.White;
            BtnDelete.Location = new Point(335, 104);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(205, 32);
            BtnDelete.TabIndex = 9;
            BtnDelete.Text = "Sil";
            BtnDelete.UseVisualStyleBackColor = true;
            BtnDelete.Click += button3_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Cursor = Cursors.Hand;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(290, 142);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(48, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // TxtGuncelle
            // 
            TxtGuncelle.Cursor = Cursors.Hand;
            TxtGuncelle.FlatAppearance.BorderSize = 0;
            TxtGuncelle.FlatStyle = FlatStyle.Flat;
            TxtGuncelle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            TxtGuncelle.ForeColor = Color.White;
            TxtGuncelle.Location = new Point(335, 142);
            TxtGuncelle.Name = "TxtGuncelle";
            TxtGuncelle.Size = new Size(205, 32);
            TxtGuncelle.TabIndex = 11;
            TxtGuncelle.Text = "Güncelle";
            TxtGuncelle.UseVisualStyleBackColor = true;
            TxtGuncelle.Click += TxtGuncelle_Click;
            // 
            // TxtKategoriID
            // 
            TxtKategoriID.BackColor = SystemColors.ActiveCaption;
            TxtKategoriID.Location = new Point(139, 66);
            TxtKategoriID.Name = "TxtKategoriID";
            TxtKategoriID.Size = new Size(125, 27);
            TxtKategoriID.TabIndex = 13;
            TxtKategoriID.TextChanged += TxtKategoriID_TextChanged;
            // 
            // TxtKategoriAd
            // 
            TxtKategoriAd.BackColor = SystemColors.GradientActiveCaption;
            TxtKategoriAd.Location = new Point(139, 113);
            TxtKategoriAd.Name = "TxtKategoriAd";
            TxtKategoriAd.Size = new Size(125, 27);
            TxtKategoriAd.TabIndex = 14;
            // 
            // Kategori
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 64);
            ClientSize = new Size(553, 432);
            Controls.Add(TxtKategoriAd);
            Controls.Add(TxtKategoriID);
            Controls.Add(pictureBox4);
            Controls.Add(TxtGuncelle);
            Controls.Add(pictureBox3);
            Controls.Add(BtnDelete);
            Controls.Add(pictureBox2);
            Controls.Add(BtnKaydet);
            Controls.Add(pictureBox1);
            Controls.Add(Listele);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Kategori";
            Text = "Kategori Menü";
            Load += Urunler_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private TextBox TxtKategoriAd;
        private TextBox textBox2;
        private Label label2;
        private PictureBox pictureBox1;
        private Button Listele;
        private PictureBox pictureBox2;
        private Button BtnKaydet;
        private PictureBox pictureBox3;
        private Button BtnDelete;
        private PictureBox pictureBox4;
        private Button TxtGuncelle;
        private TextBox TxtKategoriID;
    }
}