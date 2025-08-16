namespace SISWin
{
    partial class FormParolaSifirla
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
            txtEPosta = new TextBox();
            label3 = new Label();
            label2 = new Label();
            lblAyrac = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(459, 224);
            btnDegistir.Margin = new Padding(3, 4, 3, 4);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(102, 42);
            btnDegistir.TabIndex = 60;
            btnDegistir.Text = "Değiştir";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            // 
            // txtYeni
            // 
            txtYeni.Location = new Point(363, 109);
            txtYeni.Margin = new Padding(3, 4, 3, 4);
            txtYeni.MaxLength = 10;
            txtYeni.Name = "txtYeni";
            txtYeni.PasswordChar = '*';
            txtYeni.Size = new Size(198, 27);
            txtYeni.TabIndex = 59;
            // 
            // txtEPosta
            // 
            txtEPosta.Location = new Point(363, 65);
            txtEPosta.Margin = new Padding(3, 4, 3, 4);
            txtEPosta.MaxLength = 100;
            txtEPosta.Name = "txtEPosta";
            txtEPosta.PasswordChar = '*';
            txtEPosta.Size = new Size(198, 27);
            txtEPosta.TabIndex = 58;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(231, 112);
            label3.Name = "label3";
            label3.Size = new Size(92, 16);
            label3.TabIndex = 57;
            label3.Text = "Yeni Parola:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(231, 65);
            label2.Name = "label2";
            label2.Size = new Size(65, 16);
            label2.TabIndex = 56;
            label2.Text = "EPosta: ";
            // 
            // lblAyrac
            // 
            lblAyrac.BorderStyle = BorderStyle.Fixed3D;
            lblAyrac.Location = new Point(234, 170);
            lblAyrac.Name = "lblAyrac";
            lblAyrac.Size = new Size(325, 2);
            lblAyrac.TabIndex = 55;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.BosResim2;
            pictureBox1.Location = new Point(26, 35);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(170, 231);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 61;
            pictureBox1.TabStop = false;
            // 
            // FormParolaSifirla
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 342);
            Controls.Add(pictureBox1);
            Controls.Add(btnDegistir);
            Controls.Add(txtYeni);
            Controls.Add(txtEPosta);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblAyrac);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormParolaSifirla";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Parola Sıfırlama";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnDegistir;
        private System.Windows.Forms.TextBox txtYeni;
        private System.Windows.Forms.TextBox txtEPosta;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblAyrac;
    }
}