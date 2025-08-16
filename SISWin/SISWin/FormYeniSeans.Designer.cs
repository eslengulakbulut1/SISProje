namespace SISWin
{
    partial class FormYeniSeans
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            lblAyrac = new Label();
            lblUzman = new Label();
            dtpTarih = new DateTimePicker();
            dtpBaslangic = new DateTimePicker();
            dtpBitis = new DateTimePicker();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(20, 36);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 244);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 71;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Location = new Point(244, 51);
            label1.Name = "label1";
            label1.Size = new Size(100, 29);
            label1.TabIndex = 72;
            label1.Text = "Uzman:";
            // 
            // label2
            // 
            label2.Location = new Point(244, 99);
            label2.Name = "label2";
            label2.Size = new Size(100, 29);
            label2.TabIndex = 73;
            label2.Text = "Tarih:";
            // 
            // label3
            // 
            label3.Location = new Point(244, 145);
            label3.Name = "label3";
            label3.Size = new Size(138, 29);
            label3.TabIndex = 74;
            label3.Text = "Başlangıç Saati:";
            // 
            // label5
            // 
            label5.Location = new Point(443, 144);
            label5.Name = "label5";
            label5.Size = new Size(100, 29);
            label5.TabIndex = 76;
            label5.Text = "Bitiş Saati:";
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(247, 225);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(340, 2);
            lblAyrac.TabIndex = 77;
            // 
            // lblUzman
            // 
            lblUzman.BorderStyle = BorderStyle.FixedSingle;
            lblUzman.Location = new Point(325, 50);
            lblUzman.Name = "lblUzman";
            lblUzman.Size = new Size(262, 28);
            lblUzman.TabIndex = 78;
            // 
            // dtpTarih
            // 
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(325, 99);
            dtpTarih.Margin = new Padding(3, 4, 3, 4);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(262, 27);
            dtpTarih.TabIndex = 79;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.CustomFormat = "HH:mm";
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.Location = new Point(358, 145);
            dtpBaslangic.Margin = new Padding(3, 4, 3, 4);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(63, 27);
            dtpBaslangic.TabIndex = 80;
            // 
            // dtpBitis
            // 
            dtpBitis.CustomFormat = "HH:mm";
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.Location = new Point(524, 145);
            dtpBitis.Margin = new Padding(3, 4, 3, 4);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(63, 27);
            dtpBitis.TabIndex = 81;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(499, 251);
            btnKaydet.Margin = new Padding(3, 4, 3, 4);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(88, 29);
            btnKaydet.TabIndex = 82;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // FormYeniSeans
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(695, 382);
            Controls.Add(btnKaydet);
            Controls.Add(dtpBitis);
            Controls.Add(dtpBaslangic);
            Controls.Add(dtpTarih);
            Controls.Add(lblUzman);
            Controls.Add(lblAyrac);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormYeniSeans";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yeni Seans";
            Load += FormYeniSeans_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.Label lblUzman;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnKaydet;
    }
}