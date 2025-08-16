
namespace SISWin
{
    partial class FormAnaSayfa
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            mniMenu = new ToolStripMenuItem();
            mniParolaDegistir = new ToolStripMenuItem();
            mniParolaSifirla = new ToolStripMenuItem();
            mniUzmanKaydet = new ToolStripMenuItem();
            mniSekreterKaydet = new ToolStripMenuItem();
            mniCalisanAra = new ToolStripMenuItem();
            mniRandevuYonet = new ToolStripMenuItem();
            mniSeansYonet = new ToolStripMenuItem();
            mniCikis = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            tslKullanici = new ToolStripStatusLabel();
            tslTarih = new ToolStripStatusLabel();
            tslSaat = new ToolStripStatusLabel();
            tmrSaat = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mniMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1006, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mniMenu
            // 
            mniMenu.DropDownItems.AddRange(new ToolStripItem[] { mniParolaDegistir, mniParolaSifirla, mniUzmanKaydet, mniSekreterKaydet, mniCalisanAra, mniRandevuYonet, mniSeansYonet, mniCikis });
            mniMenu.Name = "mniMenu";
            mniMenu.Size = new Size(60, 24);
            mniMenu.Text = "&Menü";
            mniMenu.Click += FormAnaSayfa_Load;
            // 
            // mniParolaDegistir
            // 
            mniParolaDegistir.Name = "mniParolaDegistir";
            mniParolaDegistir.Size = new Size(240, 26);
            mniParolaDegistir.Text = "Parola &Değiştir";
            mniParolaDegistir.Click += mniparolaDegistir_Click;
            // 
            // mniParolaSifirla
            // 
            mniParolaSifirla.Name = "mniParolaSifirla";
            mniParolaSifirla.Size = new Size(240, 26);
            mniParolaSifirla.Text = "Parola &Sıfırla";
            mniParolaSifirla.Click += mniparolaSifirla_Click;
            // 
            // mniUzmanKaydet
            // 
            mniUzmanKaydet.Name = "mniUzmanKaydet";
            mniUzmanKaydet.Size = new Size(240, 26);
            mniUzmanKaydet.Text = "&Uzman Kaydet";
            mniUzmanKaydet.Click += mniuzmanKaydet_Click;
            // 
            // mniSekreterKaydet
            // 
            mniSekreterKaydet.Name = "mniSekreterKaydet";
            mniSekreterKaydet.Size = new Size(240, 26);
            mniSekreterKaydet.Text = "&Sekreter Kaydet";
            mniSekreterKaydet.Click += mnisekreterKaydet_Click;
            // 
            // mniCalisanAra
            // 
            mniCalisanAra.Name = "mniCalisanAra";
            mniCalisanAra.Size = new Size(240, 26);
            mniCalisanAra.Text = "Çalışan &Ara";
            mniCalisanAra.Click += mnicalisanAra_Click;
            // 
            // mniRandevuYonet
            // 
            mniRandevuYonet.Name = "mniRandevuYonet";
            mniRandevuYonet.Size = new Size(248, 26);
            mniRandevuYonet.Text = "Hasta && Randevu Yönet";
            mniRandevuYonet.Click += mnirandevuYonet_Click;
            // 
            // mniSeansYonet
            // 
            mniSeansYonet.Name = "mniSeansYonet";
            mniSeansYonet.Size = new Size(240, 26);
            mniSeansYonet.Text = "&Seans Yönet";
            mniSeansYonet.Click += mniseansYonetSekreter_Click;
            // 
            // mniCikis
            // 
            mniCikis.Name = "mniCikis";
            mniCikis.Size = new Size(240, 26);
            mniCikis.Text = "&Çıkış";
            mniCikis.Click += mnicikis_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { tslKullanici, tslTarih, tslSaat });
            statusStrip1.Location = new Point(0, 593);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1006, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // tslKullanici
            // 
            tslKullanici.Name = "tslKullanici";
            tslKullanici.RightToLeft = RightToLeft.No;
            tslKullanici.Size = new Size(823, 20);
            tslKullanici.Spring = true;
            tslKullanici.Text = "Eslen Gül Akbulut (Sistem Yöneticisi)";
            tslKullanici.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // tslTarih
            // 
            tslTarih.Name = "tslTarih";
            tslTarih.Size = new Size(124, 20);
            tslTarih.Text = "19 Temmuz 2025,";
            // 
            // tslSaat
            // 
            tslSaat.Name = "tslSaat";
            tslSaat.Size = new Size(44, 20);
            tslSaat.Text = "23:42";
            // 
            // tmrSaat
            // 
            tmrSaat.Enabled = true;
            tmrSaat.Interval = 1000;
            tmrSaat.Tick += tmrSaat_Tick;
            // 
            // FormAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1006, 619);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormAnaSayfa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SIS Ana Sayfa";
            Load += FormAnaSayfa_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mniMenu;
        private System.Windows.Forms.ToolStripMenuItem mniParolaDegistir;
        private System.Windows.Forms.ToolStripMenuItem mniParolaSifirla;
        private System.Windows.Forms.ToolStripMenuItem mniUzmanKaydet;
        private System.Windows.Forms.ToolStripMenuItem mniSekreterKaydet;
        private System.Windows.Forms.ToolStripMenuItem mniCalisanAra;
        private System.Windows.Forms.ToolStripMenuItem mniRandevuYonet;
        private System.Windows.Forms.ToolStripMenuItem mniSeansYonet;
        private System.Windows.Forms.ToolStripMenuItem mniCikis;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tslKullanici;
        private System.Windows.Forms.ToolStripStatusLabel tslTarih;
        private System.Windows.Forms.ToolStripStatusLabel tslSaat;
        private System.Windows.Forms.Timer tmrSaat;
    }
}