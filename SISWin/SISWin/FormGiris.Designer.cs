namespace SISWin
{
    partial class FormGiris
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
            btnGir = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            txtKullanici = new TextBox();
            txtParola = new TextBox();
            lblAyrac = new Label();
            lblAyracc = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnGir
            // 
            btnGir.Location = new Point(445, 224);
            btnGir.Margin = new Padding(3, 4, 3, 4);
            btnGir.Name = "btnGir";
            btnGir.Size = new Size(92, 44);
            btnGir.TabIndex = 0;
            btnGir.Text = "Gir";
            btnGir.UseVisualStyleBackColor = true;
            btnGir.Click += btnGir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(229, 131);
            label1.Name = "label1";
            label1.Size = new Size(73, 16);
            label1.TabIndex = 1;
            label1.Text = "Kullanıcı: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(229, 165);
            label2.Name = "label2";
            label2.Size = new Size(61, 16);
            label2.TabIndex = 2;
            label2.Text = "Parola: ";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.kilit__2_;
            pictureBox1.Location = new Point(32, 79);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(154, 210);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // txtKullanici
            // 
            txtKullanici.Location = new Point(320, 124);
            txtKullanici.Margin = new Padding(3, 4, 3, 4);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(217, 27);
            txtKullanici.TabIndex = 4;
            txtKullanici.Text = "abc";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(320, 165);
            txtParola.Margin = new Padding(3, 4, 3, 4);
            txtParola.Name = "txtParola";
            txtParola.PasswordChar = '*';
            txtParola.Size = new Size(217, 27);
            txtParola.TabIndex = 5;
            txtParola.Text = "123";
            // 
            // lblAyrac
            // 
            lblAyrac.AutoSize = true;
            lblAyrac.Location = new Point(232, 206);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(0, 20);
            lblAyrac.TabIndex = 6;
            // 
            // lblAyracc
            // 
            lblAyracc.BorderStyle = BorderStyle.Fixed3D;
            lblAyracc.Enabled = false;
            lblAyracc.Location = new Point(229, 206);
            lblAyracc.Name = "lblAyracc";
            lblAyracc.Size = new Size(308, 2);
            lblAyracc.TabIndex = 7;
            // 
            // FormGiris
            // 
            AcceptButton = btnGir;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(572, 352);
            Controls.Add(lblAyracc);
            Controls.Add(lblAyrac);
            Controls.Add(txtParola);
            Controls.Add(txtKullanici);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Girişi";
            Load += FormGiris_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnGir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.TextBox txtParola;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.Label lblAyracc;
    }
}

