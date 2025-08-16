namespace SISWin
{
    partial class FormSekreterBilgisi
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
            pictureBox1 = new PictureBox();
            lblAyrac = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtKimlikNo = new TextBox();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtEPosta = new TextBox();
            txtTelefon = new TextBox();
            txtGSMNo = new TextBox();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(19, 27);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(238, 322);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(303, 282);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(400, 2);
            lblAyrac.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(300, 27);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 2;
            label1.Text = "TC Kimlik No: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(300, 68);
            label2.Name = "label2";
            label2.Size = new Size(34, 16);
            label2.TabIndex = 3;
            label2.Text = "Adı:";

            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(300, 108);
            label3.Name = "label3";
            label3.Size = new Size(64, 16);
            label3.TabIndex = 4;
            label3.Text = "Soyadı: ";

            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(300, 149);
            label4.Name = "label4";
            label4.Size = new Size(65, 16);
            label4.TabIndex = 5;
            label4.Text = "EPosta: ";

            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(300, 190);
            label5.Name = "label5";
            label5.Size = new Size(89, 20);
            label5.TabIndex = 6;
            label5.Text = "Telefon No: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(300, 233);
            label6.Name = "label6";
            label6.Size = new Size(71, 20);
            label6.TabIndex = 7;
            label6.Text = "GSM No: ";
            // 
            // txtKimlikNo
            // 
            txtKimlikNo.Location = new Point(418, 19);
            txtKimlikNo.Margin = new Padding(3, 4, 3, 4);
            txtKimlikNo.MaxLength = 11;
            txtKimlikNo.Name = "txtKimlikNo";
            txtKimlikNo.Size = new Size(285, 27);
            txtKimlikNo.TabIndex = 8;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(418, 68);
            txtAd.Margin = new Padding(3, 4, 3, 4);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(285, 27);
            txtAd.TabIndex = 9;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(418, 108);
            txtSoyad.Margin = new Padding(3, 4, 3, 4);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(285, 27);
            txtSoyad.TabIndex = 10;
            // 
            // txtEPosta
            // 
            txtEPosta.Location = new Point(418, 149);
            txtEPosta.Margin = new Padding(3, 4, 3, 4);
            txtEPosta.MaxLength = 100;
            txtEPosta.Name = "txtEPosta";
            txtEPosta.Size = new Size(285, 27);
            txtEPosta.TabIndex = 11;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(418, 190);
            txtTelefon.Margin = new Padding(3, 4, 3, 4);
            txtTelefon.MaxLength = 50;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(285, 27);
            txtTelefon.TabIndex = 12;
            // 
            // txtGSMNo
            // 
            txtGSMNo.Location = new Point(418, 233);
            txtGSMNo.Margin = new Padding(3, 4, 3, 4);
            txtGSMNo.MaxLength = 50;
            txtGSMNo.Name = "txtGSMNo";
            txtGSMNo.Size = new Size(285, 27);
            txtGSMNo.TabIndex = 13;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(601, 307);
            btnKaydet.Margin = new Padding(3, 4, 3, 4);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(102, 42);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // FormSekreterBilgisi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 383);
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
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormSekreterBilgisi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sekreter";
            Load += FormSekreterBilgisi_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtKimlikNo;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtEPosta;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtGSMNo;
        private System.Windows.Forms.Button btnKaydet;
    }
}