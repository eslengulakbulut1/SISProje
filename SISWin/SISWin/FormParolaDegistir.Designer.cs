namespace SISWin
{
    partial class FormParolaDegistir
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
            btnDegistir = new Button();
            txtYeni = new TextBox();
            txtEski = new TextBox();
            label3 = new Label();
            label2 = new Label();
            lblAyrac = new Label();
            txtYeni2 = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(533, 248);
            btnDegistir.Margin = new Padding(3, 4, 3, 4);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(102, 42);
            btnDegistir.TabIndex = 51;
            btnDegistir.Text = "Değiştir";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            // 
            // txtYeni
            // 
            txtYeni.Location = new Point(437, 104);
            txtYeni.Margin = new Padding(3, 4, 3, 4);
            txtYeni.MaxLength = 10;
            txtYeni.Name = "txtYeni";
            txtYeni.PasswordChar = '*';
            txtYeni.Size = new Size(198, 27);
            txtYeni.TabIndex = 50;
            // 
            // txtEski
            // 
            txtEski.Location = new Point(437, 64);
            txtEski.Margin = new Padding(3, 4, 3, 4);
            txtEski.MaxLength = 10;
            txtEski.Name = "txtEski";
            txtEski.PasswordChar = '*';
            txtEski.Size = new Size(198, 27);
            txtEski.TabIndex = 49;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(286, 111);
            label3.Name = "label3";
            label3.Size = new Size(92, 16);
            label3.TabIndex = 48;
            label3.Text = "Yeni Parola:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(286, 64);
            label2.Name = "label2";
            label2.Size = new Size(95, 16);
            label2.TabIndex = 47;
            label2.Text = "Eski Parola: ";
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(289, 218);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(346, 2);
            lblAyrac.TabIndex = 46;
            // 
            // txtYeni2
            // 
            txtYeni2.Location = new Point(437, 149);
            txtYeni2.Margin = new Padding(3, 4, 3, 4);
            txtYeni2.MaxLength = 10;
            txtYeni2.Name = "txtYeni2";
            txtYeni2.PasswordChar = '*';
            txtYeni2.Size = new Size(198, 27);
            txtYeni2.TabIndex = 54;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(286, 152);
            label1.Name = "label1";
            label1.Size = new Size(152, 16);
            label1.TabIndex = 53;
            label1.Text = "Yeni Parola (Tekrar):";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(36, 41);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(186, 249);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 52;
            pictureBox1.TabStop = false;
            // 
            // FormParolaDegistir
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 372);
            Controls.Add(txtYeni2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(btnDegistir);
            Controls.Add(txtYeni);
            Controls.Add(txtEski);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblAyrac);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormParolaDegistir";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Parola Değiştirme";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnDegistir;
        private System.Windows.Forms.TextBox txtYeni;
        private System.Windows.Forms.TextBox txtEski;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblAyrac;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtYeni2;
        private System.Windows.Forms.Label label1;
    }
}