namespace SISWin
{
    partial class FormSeansYonetimi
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
            lblAyrac = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            cbbUzmanlar = new ComboBox();
            lnkSeansEkle = new LinkLabel();
            lnkSeansIptalEt = new LinkLabel();
            lstSeanslar = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(271, 92);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(400, 2);
            lblAyrac.TabIndex = 62;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(12, 56);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(241, 434);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 63;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(268, 50);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 64;
            label1.Text = "Uzman:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(268, 122);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 65;
            label2.Text = "Seanslar";
            // 
            // cbbUzmanlar
            // 
            cbbUzmanlar.FormattingEnabled = true;
            cbbUzmanlar.Location = new Point(326, 46);
            cbbUzmanlar.Margin = new Padding(3, 4, 3, 4);
            cbbUzmanlar.Name = "cbbUzmanlar";
            cbbUzmanlar.Size = new Size(154, 28);
            cbbUzmanlar.TabIndex = 66;
            cbbUzmanlar.SelectedIndexChanged += cbbUzmanlar_SelectedIndexChanged;
            // 
            // lnkSeansEkle
            // 
            lnkSeansEkle.AutoSize = true;
            lnkSeansEkle.LinkColor = Color.Black;
            lnkSeansEkle.Location = new Point(565, 122);
            lnkSeansEkle.Name = "lnkSeansEkle";
            lnkSeansEkle.Size = new Size(109, 20);
            lnkSeansEkle.TabIndex = 67;
            lnkSeansEkle.TabStop = true;
            lnkSeansEkle.Text = "Yeni Seans Ekle";
            lnkSeansEkle.LinkClicked += lnkSeansEkle_LinkClicked;
            // 
            // lnkSeansIptalEt
            // 
            lnkSeansIptalEt.AutoSize = true;
            lnkSeansIptalEt.LinkColor = Color.Black;
            lnkSeansIptalEt.Location = new Point(543, 470);
            lnkSeansIptalEt.Name = "lnkSeansIptalEt";
            lnkSeansIptalEt.Size = new Size(141, 20);
            lnkSeansIptalEt.TabIndex = 68;
            lnkSeansIptalEt.TabStop = true;
            lnkSeansIptalEt.Text = "Seçili Seansı İptal Et";
            lnkSeansIptalEt.LinkClicked += lnkSeansIptalEt_LinkClicked;
            // 
            // lstSeanslar
            // 
            lstSeanslar.FormattingEnabled = true;
            lstSeanslar.Location = new Point(271, 165);
            lstSeanslar.Margin = new Padding(3, 4, 3, 4);
            lstSeanslar.Name = "lstSeanslar";
            lstSeanslar.Size = new Size(400, 284);
            lstSeanslar.TabIndex = 69;
            lstSeanslar.SelectedIndexChanged += lstSeanslar_SelectedIndexChanged;
            // 
            // FormSeansYonetimi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(723, 539);
            Controls.Add(lstSeanslar);
            Controls.Add(lnkSeansIptalEt);
            Controls.Add(lnkSeansEkle);
            Controls.Add(cbbUzmanlar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(lblAyrac);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MinimizeBox = false;
            Name = "FormSeansYonetimi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Seans Yönetimi";
            Load += FormSeansYonetimi_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbUzmanlar;
        private System.Windows.Forms.LinkLabel lnkSeansEkle;
        private System.Windows.Forms.LinkLabel lnkSeansIptalEt;
        private System.Windows.Forms.ListBox lstSeanslar;
    }
}