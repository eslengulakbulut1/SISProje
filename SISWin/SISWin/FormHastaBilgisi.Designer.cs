namespace SISWin
{
    partial class FormHastaBilgisi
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
            cbbCinsiyet = new ComboBox();
            label7 = new Label();
            btnKaydet = new Button();
            txtGSMNo = new TextBox();
            txtTelefon = new TextBox();
            txtEPosta = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            txtKimlikNo = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblAyrac = new Label();
            pictureBox1 = new PictureBox();
            dtpDogumTarihi = new DateTimePicker();
            label8 = new Label();
            label9 = new Label();
            txtAdres = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // cbbCinsiyet
            // 
            cbbCinsiyet.FormattingEnabled = true;
            cbbCinsiyet.Items.AddRange(new object[] { "E", "K" });
            cbbCinsiyet.Location = new Point(423, 221);
            cbbCinsiyet.Margin = new Padding(3, 4, 3, 4);
            cbbCinsiyet.Name = "cbbCinsiyet";
            cbbCinsiyet.Size = new Size(198, 28);
            cbbCinsiyet.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(305, 171);
            label7.Name = "label7";
            label7.Size = new Size(101, 20);
            label7.TabIndex = 46;
            label7.Text = "Doğum Tarihi:";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(519, 486);
            btnKaydet.Margin = new Padding(3, 4, 3, 4);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(102, 42);
            btnKaydet.TabIndex = 45;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtGSMNo
            // 
            txtGSMNo.Location = new Point(423, 355);
            txtGSMNo.Margin = new Padding(3, 4, 3, 4);
            txtGSMNo.MaxLength = 50;
            txtGSMNo.Name = "txtGSMNo";
            txtGSMNo.Size = new Size(198, 27);
            txtGSMNo.TabIndex = 44;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(423, 312);
            txtTelefon.Margin = new Padding(3, 4, 3, 4);
            txtTelefon.MaxLength = 50;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(198, 27);
            txtTelefon.TabIndex = 43;
            // 
            // txtEPosta
            // 
            txtEPosta.Location = new Point(423, 271);
            txtEPosta.Margin = new Padding(3, 4, 3, 4);
            txtEPosta.MaxLength = 100;
            txtEPosta.Name = "txtEPosta";
            txtEPosta.Size = new Size(198, 27);
            txtEPosta.TabIndex = 42;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(423, 120);
            txtSoyad.Margin = new Padding(3, 4, 3, 4);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(198, 27);
            txtSoyad.TabIndex = 41;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(423, 80);
            txtAd.Margin = new Padding(3, 4, 3, 4);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(198, 27);
            txtAd.TabIndex = 40;
            // 
            // txtKimlikNo
            // 
            txtKimlikNo.Location = new Point(423, 31);
            txtKimlikNo.Margin = new Padding(3, 4, 3, 4);
            txtKimlikNo.MaxLength = 11;
            txtKimlikNo.Name = "txtKimlikNo";
            txtKimlikNo.Size = new Size(198, 27);
            txtKimlikNo.TabIndex = 39;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(305, 355);
            label6.Name = "label6";
            label6.Size = new Size(71, 20);
            label6.TabIndex = 38;
            label6.Text = "GSM No: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(305, 312);
            label5.Name = "label5";
            label5.Size = new Size(89, 20);
            label5.TabIndex = 37;
            label5.Text = "Telefon No: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(305, 271);
            label4.Name = "label4";
            label4.Size = new Size(65, 16);
            label4.TabIndex = 36;
            label4.Text = "EPosta: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(305, 120);
            label3.Name = "label3";
            label3.Size = new Size(64, 16);
            label3.TabIndex = 35;
            label3.Text = "Soyadı: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(305, 80);
            label2.Name = "label2";
            label2.Size = new Size(34, 16);
            label2.TabIndex = 34;
            label2.Text = "Adı:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(305, 39);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 33;
            label1.Text = "TC Kimlik No: ";
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(292, 452);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(329, 2);
            lblAyrac.TabIndex = 32;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(20, 34);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(238, 495);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 31;
            pictureBox1.TabStop = false;
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Location = new Point(423, 171);
            dtpDogumTarihi.Margin = new Padding(3, 4, 3, 4);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(200, 27);
            dtpDogumTarihi.TabIndex = 47;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(305, 225);
            label8.Name = "label8";
            label8.Size = new Size(67, 20);
            label8.TabIndex = 48;
            label8.Text = "Cinsiyeti:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(306, 402);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 49;
            label9.Text = "Adres:";
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(423, 402);
            txtAdres.Margin = new Padding(3, 4, 3, 4);
            txtAdres.MaxLength = 300;
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(198, 27);
            txtAdres.TabIndex = 50;
            // 
            // FormHastaBilgisi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(673, 564);
            Controls.Add(txtAdres);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(dtpDogumTarihi);
            Controls.Add(label7);
            Controls.Add(btnKaydet);
            Controls.Add(txtGSMNo);
            Controls.Add(txtTelefon);
            Controls.Add(txtEPosta);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(txtKimlikNo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblAyrac);
            Controls.Add(pictureBox1);
            Controls.Add(cbbCinsiyet);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormHastaBilgisi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hasta Bilgisi";
            Load += FormHastaBilgisi_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox cbbCinsiyet;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.TextBox txtGSMNo;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEPosta;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtKimlikNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtAdres;
    }
}