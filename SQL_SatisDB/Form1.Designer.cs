namespace SQL_SatisDB
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            button8 = new Button();
            button1 = new Button();
            button10 = new Button();
            button5 = new Button();
            btnMusteri = new Button();
            button3 = new Button();
            BtnKategori = new Button();
            panel3 = new Panel();
            label3 = new Label();
            dataKritikListe = new DataGridView();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataKritikListe).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 30, 64);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button10);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(btnMusteri);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(BtnKategori);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(287, 414);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 17);
            label2.Name = "label2";
            label2.Size = new Size(210, 22);
            label2.TabIndex = 21;
            label2.Text = "Veritabanı Yönetimi";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1, 39);
            label1.Name = "label1";
            label1.Size = new Size(283, 22);
            label1.TabIndex = 20;
            label1.Text = "_____________________";
            label1.Click += label1_Click;
            // 
            // button8
            // 
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.ForeColor = Color.White;
            button8.Image = (Image)resources.GetObject("button8.Image");
            button8.ImageAlign = ContentAlignment.MiddleLeft;
            button8.Location = new Point(12, 311);
            button8.Name = "button8";
            button8.Size = new Size(268, 42);
            button8.TabIndex = 14;
            button8.Text = "İşlemler Hareketler";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(12, 68);
            button1.Name = "button1";
            button1.Size = new Size(222, 42);
            button1.TabIndex = 0;
            button1.Text = "Ürünler";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button10
            // 
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Flat;
            button10.ForeColor = Color.White;
            button10.Image = (Image)resources.GetObject("button10.Image");
            button10.ImageAlign = ContentAlignment.MiddleLeft;
            button10.Location = new Point(12, 359);
            button10.Name = "button10";
            button10.Size = new Size(222, 42);
            button10.TabIndex = 18;
            button10.Text = "Çıkış";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // button5
            // 
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.White;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.ImageAlign = ContentAlignment.MiddleLeft;
            button5.Location = new Point(12, 263);
            button5.Name = "button5";
            button5.Size = new Size(222, 42);
            button5.TabIndex = 8;
            button5.Text = "Kasa";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // btnMusteri
            // 
            btnMusteri.Cursor = Cursors.Hand;
            btnMusteri.FlatAppearance.BorderSize = 0;
            btnMusteri.FlatStyle = FlatStyle.Flat;
            btnMusteri.ForeColor = Color.White;
            btnMusteri.Image = (Image)resources.GetObject("btnMusteri.Image");
            btnMusteri.ImageAlign = ContentAlignment.MiddleLeft;
            btnMusteri.Location = new Point(12, 116);
            btnMusteri.Name = "btnMusteri";
            btnMusteri.Size = new Size(222, 42);
            btnMusteri.TabIndex = 6;
            btnMusteri.Text = "Müşteriler";
            btnMusteri.UseVisualStyleBackColor = true;
            btnMusteri.MouseClick += btnMusteri_MouseClick;
            // 
            // button3
            // 
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.Location = new Point(12, 212);
            button3.Name = "button3";
            button3.Size = new Size(222, 42);
            button3.TabIndex = 4;
            button3.Text = "Personeller";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click_1;
            // 
            // BtnKategori
            // 
            BtnKategori.FlatAppearance.BorderSize = 0;
            BtnKategori.FlatStyle = FlatStyle.Flat;
            BtnKategori.ForeColor = Color.White;
            BtnKategori.Image = (Image)resources.GetObject("BtnKategori.Image");
            BtnKategori.ImageAlign = ContentAlignment.MiddleLeft;
            BtnKategori.Location = new Point(12, 164);
            BtnKategori.Name = "BtnKategori";
            BtnKategori.Size = new Size(222, 42);
            BtnKategori.TabIndex = 2;
            BtnKategori.Text = "Kategoriler";
            BtnKategori.UseVisualStyleBackColor = true;
            BtnKategori.Click += button2_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(30, 30, 64);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(276, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(876, 36);
            panel3.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(237, 9);
            label3.Name = "label3";
            label3.Size = new Size(303, 22);
            label3.TabIndex = 3;
            label3.Text = "Kritik Seviyedeki Stok Listesi";
            label3.Click += label3_Click;
            // 
            // dataKritikListe
            // 
            dataGridViewCellStyle1.BackColor = SystemColors.ButtonFace;
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.SteelBlue;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataKritikListe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataKritikListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataKritikListe.BackgroundColor = SystemColors.HighlightText;
            dataKritikListe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataKritikListe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 30, 56);
            dataGridViewCellStyle2.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(30, 30, 56);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataKritikListe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataKritikListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(50, 100, 150);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataKritikListe.DefaultCellStyle = dataGridViewCellStyle3;
            dataKritikListe.EnableHeadersVisualStyles = false;
            dataKritikListe.GridColor = Color.FromArgb(224, 224, 224);
            dataKritikListe.Location = new Point(286, 36);
            dataKritikListe.Name = "dataKritikListe";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataKritikListe.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataKritikListe.RowHeadersVisible = false;
            dataKritikListe.RowHeadersWidth = 51;
            dataKritikListe.Size = new Size(847, 413);
            dataKritikListe.TabIndex = 2;
            dataKritikListe.CellContentClick += dataKritikListe_CellContentClick_2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(208, 208, 225);
            ClientSize = new Size(1135, 414);
            Controls.Add(dataKritikListe);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 3, 5, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.Manual;
            Text = "Ana Menü";
            Load += Form1_Load;
            MouseClick += Form1_MouseClick;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataKritikListe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Button button6;
        private Button button5;
        private Button btnMusteri;
        private Button button3;
        private Button BtnKategori;
        private Button button8;
        private Button button10;
        private Label label1;
        private Label label2;
        private Panel panel3;
        private DataGridView dataKritikListe;
        private Label label3;
    }
}
