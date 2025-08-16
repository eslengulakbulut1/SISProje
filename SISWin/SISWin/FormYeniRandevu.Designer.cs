namespace SISWin
{
    partial class FormYeniRandevu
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
            lblHasta = new Label();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            cbbUzmanlar = new ComboBox();
            cbbSeanslar = new ComboBox();
            lblAyrac = new Label();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(39, 81);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(187, 262);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblHasta
            // 
            lblHasta.BorderStyle = BorderStyle.FixedSingle;
            lblHasta.Location = new Point(336, 108);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(212, 28);
            lblHasta.TabIndex = 82;
            // 
            // label4
            // 
            label4.Location = new Point(258, 108);
            label4.Name = "label4";
            label4.Size = new Size(100, 29);
            label4.TabIndex = 81;
            label4.Text = "Hasta:";
            // 
            // label1
            // 
            label1.Location = new Point(258, 158);
            label1.Name = "label1";
            label1.Size = new Size(100, 29);
            label1.TabIndex = 83;
            label1.Text = "Uzman:";
            // 
            // label2
            // 
            label2.Location = new Point(258, 201);
            label2.Name = "label2";
            label2.Size = new Size(100, 29);
            label2.TabIndex = 84;
            label2.Text = "Seans:";
            // 
            // cbbUzmanlar
            // 
            cbbUzmanlar.FormattingEnabled = true;
            cbbUzmanlar.Location = new Point(336, 154);
            cbbUzmanlar.Margin = new Padding(3, 4, 3, 4);
            cbbUzmanlar.Name = "cbbUzmanlar";
            cbbUzmanlar.Size = new Size(212, 28);
            cbbUzmanlar.TabIndex = 85;
            cbbUzmanlar.SelectedIndexChanged += cbbUzmanlar_SelectedIndexChanged;
            // 
            // cbbSeanslar
            // 
            cbbSeanslar.FormattingEnabled = true;
            cbbSeanslar.Location = new Point(336, 201);
            cbbSeanslar.Margin = new Padding(3, 4, 3, 4);
            cbbSeanslar.Name = "cbbSeanslar";
            cbbSeanslar.Size = new Size(212, 28);
            cbbSeanslar.TabIndex = 86;
            cbbSeanslar.SelectedIndexChanged += cbbSeanslar_SelectedIndexChanged;
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(261, 275);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(300, 2);
            lblAyrac.TabIndex = 87;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(455, 301);
            btnKaydet.Margin = new Padding(3, 4, 3, 4);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(93, 42);
            btnKaydet.TabIndex = 88;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // FormYeniRandevu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(598, 398);
            Controls.Add(btnKaydet);
            Controls.Add(lblAyrac);
            Controls.Add(cbbSeanslar);
            Controls.Add(cbbUzmanlar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblHasta);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormYeniRandevu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Randevu Kaydet";
            Load += FormYeniRandevu_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbUzmanlar;
        private System.Windows.Forms.ComboBox cbbSeanslar;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.Button btnKaydet;
    }
}