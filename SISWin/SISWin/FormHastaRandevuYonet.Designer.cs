namespace SISWin
{
    partial class FormHastaRandevuYonet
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
            grpArama = new GroupBox();
            lnkYeniHastaGir = new LinkLabel();
            label1 = new Label();
            lstHastalar = new ListBox();
            btnAra = new Button();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            label3 = new Label();
            label2 = new Label();
            grpHastaBilgileri = new GroupBox();
            lnkHastaGuncelle = new LinkLabel();
            lblAdres = new Label();
            label16 = new Label();
            lblDogumTarihi = new Label();
            label8 = new Label();
            lblGSMNo = new Label();
            label11 = new Label();
            lblTelefonNo = new Label();
            label13 = new Label();
            lblEPosta = new Label();
            label15 = new Label();
            lblCinsiyet = new Label();
            label7 = new Label();
            lblSoyad = new Label();
            label9 = new Label();
            lblAd = new Label();
            label6 = new Label();
            lblTCKimlikNo = new Label();
            label4 = new Label();
            grpRandevuBilgileri = new GroupBox();
            label22 = new Label();
            label19 = new Label();
            lblSeansNot = new Label();
            label20 = new Label();
            lblSeansSeans = new Label();
            label14 = new Label();
            lblSeansUzman = new Label();
            label18 = new Label();
            lnkYeniRandevu = new LinkLabel();
            lnkRandevuIptal = new LinkLabel();
            lblRandevuSeans = new Label();
            label5 = new Label();
            lblRandevuUzman = new Label();
            label10 = new Label();
            grpArama.SuspendLayout();
            grpHastaBilgileri.SuspendLayout();
            grpRandevuBilgileri.SuspendLayout();
            SuspendLayout();
            // 
            // grpArama
            // 
            grpArama.Controls.Add(lnkYeniHastaGir);
            grpArama.Controls.Add(label1);
            grpArama.Controls.Add(lstHastalar);
            grpArama.Controls.Add(btnAra);
            grpArama.Controls.Add(txtSoyad);
            grpArama.Controls.Add(txtAd);
            grpArama.Controls.Add(label3);
            grpArama.Controls.Add(label2);
            grpArama.Location = new Point(30, 16);
            grpArama.Margin = new Padding(3, 4, 3, 4);
            grpArama.Name = "grpArama";
            grpArama.Padding = new Padding(3, 4, 3, 4);
            grpArama.Size = new Size(299, 578);
            grpArama.TabIndex = 0;
            grpArama.TabStop = false;
            grpArama.Text = "Arama";
            // 
            // lnkYeniHastaGir
            // 
            lnkYeniHastaGir.AutoSize = true;
            lnkYeniHastaGir.LinkColor = Color.Black;
            lnkYeniHastaGir.Location = new Point(159, 171);
            lnkYeniHastaGir.Name = "lnkYeniHastaGir";
            lnkYeniHastaGir.Size = new Size(115, 20);
            lnkYeniHastaGir.TabIndex = 56;
            lnkYeniHastaGir.TabStop = true;
            lnkYeniHastaGir.Text = "Yeni Hasta Girişi";
            lnkYeniHastaGir.LinkClicked += lnkYeniHastaGir_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(6, 205);
            label1.Name = "label1";
            label1.Size = new Size(58, 16);
            label1.TabIndex = 55;
            label1.Text = "Hastalar";
            // 
            // lstHastalar
            // 
            lstHastalar.FormattingEnabled = true;
            lstHastalar.Location = new Point(9, 240);
            lstHastalar.Margin = new Padding(3, 4, 3, 4);
            lstHastalar.Name = "lstHastalar";
            lstHastalar.ScrollAlwaysVisible = true;
            lstHastalar.Size = new Size(256, 304);
            lstHastalar.TabIndex = 54;
            lstHastalar.SelectedIndexChanged += lstHastalar_SelectedIndexChanged;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(178, 109);
            btnAra.Margin = new Padding(3, 4, 3, 4);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(87, 38);
            btnAra.TabIndex = 53;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(67, 74);
            txtSoyad.Margin = new Padding(3, 4, 3, 4);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(198, 27);
            txtSoyad.TabIndex = 52;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(67, 39);
            txtAd.Margin = new Padding(3, 4, 3, 4);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(198, 27);
            txtAd.TabIndex = 51;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(6, 76);
            label3.Name = "label3";
            label3.Size = new Size(64, 16);
            label3.TabIndex = 50;
            label3.Text = "Soyadı: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(6, 42);
            label2.Name = "label2";
            label2.Size = new Size(34, 16);
            label2.TabIndex = 49;
            label2.Text = "Adı:";
            // 
            // grpHastaBilgileri
            // 
            grpHastaBilgileri.Controls.Add(lnkHastaGuncelle);
            grpHastaBilgileri.Controls.Add(lblAdres);
            grpHastaBilgileri.Controls.Add(label16);
            grpHastaBilgileri.Controls.Add(lblDogumTarihi);
            grpHastaBilgileri.Controls.Add(label8);
            grpHastaBilgileri.Controls.Add(lblGSMNo);
            grpHastaBilgileri.Controls.Add(label11);
            grpHastaBilgileri.Controls.Add(lblTelefonNo);
            grpHastaBilgileri.Controls.Add(label13);
            grpHastaBilgileri.Controls.Add(lblEPosta);
            grpHastaBilgileri.Controls.Add(label15);
            grpHastaBilgileri.Controls.Add(lblCinsiyet);
            grpHastaBilgileri.Controls.Add(label7);
            grpHastaBilgileri.Controls.Add(lblSoyad);
            grpHastaBilgileri.Controls.Add(label9);
            grpHastaBilgileri.Controls.Add(lblAd);
            grpHastaBilgileri.Controls.Add(label6);
            grpHastaBilgileri.Controls.Add(lblTCKimlikNo);
            grpHastaBilgileri.Controls.Add(label4);
            grpHastaBilgileri.Location = new Point(335, 16);
            grpHastaBilgileri.Margin = new Padding(3, 4, 3, 4);
            grpHastaBilgileri.Name = "grpHastaBilgileri";
            grpHastaBilgileri.Padding = new Padding(3, 4, 3, 4);
            grpHastaBilgileri.Size = new Size(362, 578);
            grpHastaBilgileri.TabIndex = 1;
            grpHastaBilgileri.TabStop = false;
            grpHastaBilgileri.Text = "Hasta Bilgileri";
            // 
            // lnkHastaGuncelle
            // 
            lnkHastaGuncelle.AutoSize = true;
            lnkHastaGuncelle.LinkColor = Color.Black;
            lnkHastaGuncelle.Location = new Point(165, 46);
            lnkHastaGuncelle.Name = "lnkHastaGuncelle";
            lnkHastaGuncelle.Size = new Size(175, 20);
            lnkHastaGuncelle.TabIndex = 97;
            lnkHastaGuncelle.TabStop = true;
            lnkHastaGuncelle.Text = "Hasta Bilgilerini Güncelle";
            lnkHastaGuncelle.LinkClicked += lnkHastaGuncelle_LinkClicked;
            // 
            // lblAdres
            // 
            lblAdres.BorderStyle = BorderStyle.FixedSingle;
            lblAdres.Location = new Point(117, 420);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new Size(204, 124);
            lblAdres.TabIndex = 96;
            // 
            // label16
            // 
            label16.Location = new Point(11, 420);
            label16.Name = "label16";
            label16.Size = new Size(100, 29);
            label16.TabIndex = 95;
            label16.Text = "Adres:";
            // 
            // lblDogumTarihi
            // 
            lblDogumTarihi.BorderStyle = BorderStyle.FixedSingle;
            lblDogumTarihi.Location = new Point(117, 374);
            lblDogumTarihi.Name = "lblDogumTarihi";
            lblDogumTarihi.Size = new Size(204, 28);
            lblDogumTarihi.TabIndex = 94;
            // 
            // label8
            // 
            label8.Location = new Point(11, 378);
            label8.Name = "label8";
            label8.Size = new Size(100, 29);
            label8.TabIndex = 93;
            label8.Text = "Doğum Tarihi:";
            // 
            // lblGSMNo
            // 
            lblGSMNo.BorderStyle = BorderStyle.FixedSingle;
            lblGSMNo.Location = new Point(117, 336);
            lblGSMNo.Name = "lblGSMNo";
            lblGSMNo.Size = new Size(204, 28);
            lblGSMNo.TabIndex = 92;
            // 
            // label11
            // 
            label11.Location = new Point(11, 340);
            label11.Name = "label11";
            label11.Size = new Size(100, 29);
            label11.TabIndex = 91;
            label11.Text = "GSM No:";
            // 
            // lblTelefonNo
            // 
            lblTelefonNo.BorderStyle = BorderStyle.FixedSingle;
            lblTelefonNo.Location = new Point(117, 295);
            lblTelefonNo.Name = "lblTelefonNo";
            lblTelefonNo.Size = new Size(204, 28);
            lblTelefonNo.TabIndex = 90;
            // 
            // label13
            // 
            label13.Location = new Point(11, 299);
            label13.Name = "label13";
            label13.Size = new Size(100, 29);
            label13.TabIndex = 89;
            label13.Text = "Telefon No:";
            // 
            // lblEPosta
            // 
            lblEPosta.BorderStyle = BorderStyle.FixedSingle;
            lblEPosta.Location = new Point(117, 258);
            lblEPosta.Name = "lblEPosta";
            lblEPosta.Size = new Size(204, 28);
            lblEPosta.TabIndex = 88;
            // 
            // label15
            // 
            label15.Location = new Point(11, 261);
            label15.Name = "label15";
            label15.Size = new Size(100, 29);
            label15.TabIndex = 87;
            label15.Text = "EPosta:";
            // 
            // lblCinsiyet
            // 
            lblCinsiyet.BorderStyle = BorderStyle.FixedSingle;
            lblCinsiyet.Location = new Point(117, 214);
            lblCinsiyet.Name = "lblCinsiyet";
            lblCinsiyet.Size = new Size(204, 28);
            lblCinsiyet.TabIndex = 86;
            // 
            // label7
            // 
            label7.Location = new Point(11, 218);
            label7.Name = "label7";
            label7.Size = new Size(100, 29);
            label7.TabIndex = 85;
            label7.Text = "Cinsiyeti:";
            // 
            // lblSoyad
            // 
            lblSoyad.BorderStyle = BorderStyle.FixedSingle;
            lblSoyad.Location = new Point(117, 176);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(204, 28);
            lblSoyad.TabIndex = 84;
            // 
            // label9
            // 
            label9.Location = new Point(11, 180);
            label9.Name = "label9";
            label9.Size = new Size(100, 29);
            label9.TabIndex = 83;
            label9.Text = "Soyad:";
            // 
            // lblAd
            // 
            lblAd.BorderStyle = BorderStyle.FixedSingle;
            lblAd.Location = new Point(117, 135);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(204, 28);
            lblAd.TabIndex = 82;
            // 
            // label6
            // 
            label6.Location = new Point(11, 139);
            label6.Name = "label6";
            label6.Size = new Size(100, 29);
            label6.TabIndex = 81;
            label6.Text = "Ad:";
            // 
            // lblTCKimlikNo
            // 
            lblTCKimlikNo.BorderStyle = BorderStyle.FixedSingle;
            lblTCKimlikNo.Location = new Point(117, 98);
            lblTCKimlikNo.Name = "lblTCKimlikNo";
            lblTCKimlikNo.Size = new Size(204, 28);
            lblTCKimlikNo.TabIndex = 80;
            // 
            // label4
            // 
            label4.Location = new Point(11, 101);
            label4.Name = "label4";
            label4.Size = new Size(100, 29);
            label4.TabIndex = 79;
            label4.Text = "T.C. Kimlik No:";
            // 
            // grpRandevuBilgileri
            // 
            grpRandevuBilgileri.Controls.Add(label22);
            grpRandevuBilgileri.Controls.Add(label19);
            grpRandevuBilgileri.Controls.Add(lblSeansNot);
            grpRandevuBilgileri.Controls.Add(label20);
            grpRandevuBilgileri.Controls.Add(lblSeansSeans);
            grpRandevuBilgileri.Controls.Add(label14);
            grpRandevuBilgileri.Controls.Add(lblSeansUzman);
            grpRandevuBilgileri.Controls.Add(label18);
            grpRandevuBilgileri.Controls.Add(lnkYeniRandevu);
            grpRandevuBilgileri.Controls.Add(lnkRandevuIptal);
            grpRandevuBilgileri.Controls.Add(lblRandevuSeans);
            grpRandevuBilgileri.Controls.Add(label5);
            grpRandevuBilgileri.Controls.Add(lblRandevuUzman);
            grpRandevuBilgileri.Controls.Add(label10);
            grpRandevuBilgileri.Location = new Point(714, 16);
            grpRandevuBilgileri.Margin = new Padding(3, 4, 3, 4);
            grpRandevuBilgileri.Name = "grpRandevuBilgileri";
            grpRandevuBilgileri.Padding = new Padding(3, 4, 3, 4);
            grpRandevuBilgileri.Size = new Size(345, 578);
            grpRandevuBilgileri.TabIndex = 2;
            grpRandevuBilgileri.TabStop = false;
            grpRandevuBilgileri.Text = "Randevu Bilgileri";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 162);
            label22.Location = new Point(6, 295);
            label22.Name = "label22";
            label22.Size = new Size(139, 16);
            label22.TabIndex = 98;
            label22.Text = "Son Seans Bilgileri";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 162);
            label19.Location = new Point(6, 100);
            label19.Name = "label19";
            label19.Size = new Size(157, 16);
            label19.TabIndex = 96;
            label19.Text = "Son Randevu Bilgileri";
            // 
            // lblSeansNot
            // 
            lblSeansNot.BorderStyle = BorderStyle.FixedSingle;
            lblSeansNot.Location = new Point(130, 434);
            lblSeansNot.Name = "lblSeansNot";
            lblSeansNot.Size = new Size(183, 111);
            lblSeansNot.TabIndex = 95;
            // 
            // label20
            // 
            label20.Location = new Point(68, 434);
            label20.Name = "label20";
            label20.Size = new Size(71, 29);
            label20.TabIndex = 94;
            label20.Text = "Not:";
            // 
            // lblSeansSeans
            // 
            lblSeansSeans.BorderStyle = BorderStyle.FixedSingle;
            lblSeansSeans.Location = new Point(130, 386);
            lblSeansSeans.Name = "lblSeansSeans";
            lblSeansSeans.Size = new Size(183, 28);
            lblSeansSeans.TabIndex = 93;
            // 
            // label14
            // 
            label14.Location = new Point(68, 386);
            label14.Name = "label14";
            label14.Size = new Size(71, 29);
            label14.TabIndex = 92;
            label14.Text = "Seans:";
            // 
            // lblSeansUzman
            // 
            lblSeansUzman.BorderStyle = BorderStyle.FixedSingle;
            lblSeansUzman.Location = new Point(130, 336);
            lblSeansUzman.Name = "lblSeansUzman";
            lblSeansUzman.Size = new Size(183, 28);
            lblSeansUzman.TabIndex = 91;
            // 
            // label18
            // 
            label18.Location = new Point(68, 336);
            label18.Name = "label18";
            label18.Size = new Size(71, 29);
            label18.TabIndex = 90;
            label18.Text = "Uzman:";
            // 
            // lnkYeniRandevu
            // 
            lnkYeniRandevu.AutoSize = true;
            lnkYeniRandevu.LinkColor = Color.Black;
            lnkYeniRandevu.Location = new Point(221, 39);
            lnkYeniRandevu.Name = "lnkYeniRandevu";
            lnkYeniRandevu.Size = new Size(97, 20);
            lnkYeniRandevu.TabIndex = 88;
            lnkYeniRandevu.TabStop = true;
            lnkYeniRandevu.Text = "Yeni Randevu";
            lnkYeniRandevu.LinkClicked += lnkYeniRandevu_LinkClicked;
            // 
            // lnkRandevuIptal
            // 
            lnkRandevuIptal.AutoSize = true;
            lnkRandevuIptal.LinkColor = Color.Black;
            lnkRandevuIptal.Location = new Point(194, 242);
            lnkRandevuIptal.Name = "lnkRandevuIptal";
            lnkRandevuIptal.Size = new Size(132, 20);
            lnkRandevuIptal.TabIndex = 87;
            lnkRandevuIptal.TabStop = true;
            lnkRandevuIptal.Text = "Randevuyu İptal Et";
            lnkRandevuIptal.LinkClicked += lnkRandevuIptal_LinkClicked;
            // 
            // lblRandevuSeans
            // 
            lblRandevuSeans.BorderStyle = BorderStyle.FixedSingle;
            lblRandevuSeans.Location = new Point(130, 185);
            lblRandevuSeans.Name = "lblRandevuSeans";
            lblRandevuSeans.Size = new Size(183, 28);
            lblRandevuSeans.TabIndex = 86;
            lblRandevuSeans.Click += lblRandevuSeans_Click;
            // 
            // label5
            // 
            label5.Location = new Point(68, 185);
            label5.Name = "label5";
            label5.Size = new Size(71, 29);
            label5.TabIndex = 85;
            label5.Text = "Seans:";
            // 
            // lblRandevuUzman
            // 
            lblRandevuUzman.BorderStyle = BorderStyle.FixedSingle;
            lblRandevuUzman.Location = new Point(130, 135);
            lblRandevuUzman.Name = "lblRandevuUzman";
            lblRandevuUzman.Size = new Size(183, 28);
            lblRandevuUzman.TabIndex = 84;
            // 
            // label10
            // 
            label10.Location = new Point(68, 135);
            label10.Name = "label10";
            label10.Size = new Size(71, 29);
            label10.TabIndex = 83;
            label10.Text = "Uzman:";
            // 
            // FormHastaRandevuYonet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1111, 644);
            Controls.Add(grpHastaBilgileri);
            Controls.Add(grpRandevuBilgileri);
            Controls.Add(grpArama);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormHastaRandevuYonet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hasta & Randevu Yönetimi";
            Load += FormHastaRandevuYonet_Load;
            grpArama.ResumeLayout(false);
            grpArama.PerformLayout();
            grpHastaBilgileri.ResumeLayout(false);
            grpHastaBilgileri.PerformLayout();
            grpRandevuBilgileri.ResumeLayout(false);
            grpRandevuBilgileri.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpArama;
        private System.Windows.Forms.GroupBox grpHastaBilgileri;
        private System.Windows.Forms.GroupBox grpRandevuBilgileri;
        private System.Windows.Forms.LinkLabel lnkYeniHastaGir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstHastalar;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTCKimlikNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblGSMNo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTelefonNo;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblEPosta;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.LinkLabel lnkHastaGuncelle;
        private System.Windows.Forms.LinkLabel lnkYeniRandevu;
        private System.Windows.Forms.LinkLabel lnkRandevuIptal;
        private System.Windows.Forms.Label lblRandevuSeans;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblRandevuUzman;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lblSeansNot;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label lblSeansSeans;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblSeansUzman;
        private System.Windows.Forms.Label label18;
    }
}