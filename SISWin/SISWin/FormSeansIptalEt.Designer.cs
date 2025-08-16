namespace SISWin
{
    partial class FormSeansIptalEt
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
            lblUzman = new Label();
            label1 = new Label();
            lblSeans = new Label();
            label3 = new Label();
            lblAyrac = new Label();
            label2 = new Label();
            txtIptalNedeni = new TextBox();
            btnIptalEt = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(12, 39);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 412);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 72;
            pictureBox1.TabStop = false;
            // 
            // lblUzman
            // 
            lblUzman.BorderStyle = BorderStyle.FixedSingle;
            lblUzman.Location = new Point(336, 59);
            lblUzman.Name = "lblUzman";
            lblUzman.Size = new Size(268, 28);
            lblUzman.TabIndex = 80;
            // 
            // label1
            // 
            label1.Location = new Point(246, 60);
            label1.Name = "label1";
            label1.Size = new Size(100, 29);
            label1.TabIndex = 79;
            label1.Text = "Uzman:";
            // 
            // lblSeans
            // 
            lblSeans.BorderStyle = BorderStyle.FixedSingle;
            lblSeans.Location = new Point(336, 109);
            lblSeans.Name = "lblSeans";
            lblSeans.Size = new Size(268, 28);
            lblSeans.TabIndex = 82;
            // 
            // label3
            // 
            label3.Location = new Point(246, 110);
            label3.Name = "label3";
            label3.Size = new Size(100, 29);
            label3.TabIndex = 81;
            label3.Text = "Seans:";
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(249, 172);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(355, 2);
            lblAyrac.TabIndex = 83;
            // 
            // label2
            // 
            label2.Location = new Point(246, 205);
            label2.Name = "label2";
            label2.Size = new Size(100, 29);
            label2.TabIndex = 84;
            label2.Text = "İptal Nedeni:";
            // 
            // txtIptalNedeni
            // 
            txtIptalNedeni.Location = new Point(336, 205);
            txtIptalNedeni.Margin = new Padding(3, 4, 3, 4);
            txtIptalNedeni.Multiline = true;
            txtIptalNedeni.Name = "txtIptalNedeni";
            txtIptalNedeni.Size = new Size(268, 169);
            txtIptalNedeni.TabIndex = 85;
            // 
            // btnIptalEt
            // 
            btnIptalEt.Location = new Point(513, 412);
            btnIptalEt.Margin = new Padding(3, 4, 3, 4);
            btnIptalEt.Name = "btnIptalEt";
            btnIptalEt.Size = new Size(91, 39);
            btnIptalEt.TabIndex = 86;
            btnIptalEt.Text = "İptal Et";
            btnIptalEt.UseVisualStyleBackColor = true;
            btnIptalEt.Click += btnIptalEt_Click;
            // 
            // FormSeansIptalEt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(646, 529);
            Controls.Add(btnIptalEt);
            Controls.Add(txtIptalNedeni);
            Controls.Add(label2);
            Controls.Add(lblAyrac);
            Controls.Add(lblSeans);
            Controls.Add(label3);
            Controls.Add(lblUzman);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormSeansIptalEt";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Seans İptal Et";
            Load += FormSeansIptalEt_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblUzman;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSeans;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIptalNedeni;
        private System.Windows.Forms.Button btnIptalEt;
    }
}