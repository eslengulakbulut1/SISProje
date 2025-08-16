using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SISWin.Properties;
using SISWin;



namespace SISWin
{
    partial class FormCalisanAra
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
            btnAra = new Button();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            label3 = new Label();
            label2 = new Label();
            lblAyrac = new Label();
            pictureBox1 = new PictureBox();
            lstCalisanlar = new ListBox();
            label1 = new Label();
            ((ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnAra
            // 
            btnAra.Location = new Point(559, 151);
            btnAra.Margin = new Padding(3, 4, 3, 4);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(102, 42);
            btnAra.TabIndex = 45;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(463, 116);
            txtSoyad.Margin = new Padding(3, 4, 3, 4);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(198, 27);
            txtSoyad.TabIndex = 41;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(463, 76);
            txtAd.Margin = new Padding(3, 4, 3, 4);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(198, 27);
            txtAd.TabIndex = 40;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(345, 116);
            label3.Name = "label3";
            label3.Size = new Size(64, 16);
            label3.TabIndex = 35;
            label3.Text = "Soyadı: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(345, 76);
            label2.Name = "label2";
            label2.Size = new Size(34, 16);
            label2.TabIndex = 34;
            label2.Text = "Adı:";
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(348, 198);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(313, 2);
            lblAyrac.TabIndex = 32;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Resources.BosResim2;
            pictureBox1.Location = new Point(55, 74);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(238, 374);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 31;
            pictureBox1.TabStop = false;
            // 
            // lstCalisanlar
            // 
            lstCalisanlar.FormattingEnabled = true;
            lstCalisanlar.Location = new Point(348, 262);
            lstCalisanlar.Margin = new Padding(3, 4, 3, 4);
            lstCalisanlar.Name = "lstCalisanlar";
            lstCalisanlar.ScrollAlwaysVisible = true;
            lstCalisanlar.Size = new Size(313, 184);
            lstCalisanlar.TabIndex = 46;
            lstCalisanlar.DoubleClick += calisanlar_DoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(345, 221);
            label1.Name = "label1";
            label1.Size = new Size(67, 16);
            label1.TabIndex = 47;
            label1.Text = "Çalışanlar";
            // 
            // FormCalisanAra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(703, 489);
            Controls.Add(label1);
            Controls.Add(lstCalisanlar);
            Controls.Add(btnAra);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblAyrac);
            Controls.Add(pictureBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormCalisanAra";
            Text = "Çalışan Ara";
            ((ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ListBox lstCalisanlar;
        private System.Windows.Forms.Label label1;
    }
}