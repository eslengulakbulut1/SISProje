using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VAR = SISVarliklar;
using ISK= SISIsKatmani;

namespace SISWin
{
    public partial class FormAnaSayfa : Form
    {
        public VAR.Calisan calisan;

        private void SaatYaz()
        {
            tslSaat.Text = DateTime.Now.ToLongTimeString();
            tslTarih.Text = DateTime.Now.ToLongDateString();
        }
        private void MenuYukle()
        {
            // Tüm menüleri önce görünmez yap
            mniSekreterKaydet.Visible = false;
            mniParolaDegistir.Visible = false;
            mniRandevuYonet.Visible = false;
            mniSeansYonet.Visible = false;
            mniUzmanKaydet.Visible = false;
            mniCalisanAra.Visible = false;
            mniParolaSifirla.Visible = false;

            // Ortak menüler
            mniCikis.Visible = true;
            mniParolaDegistir.Visible = true;

            switch (calisan.CalisanTipi)
            {
                case VAR.CalisanTipleri.SistemYoneticisi:
                    mniSekreterKaydet.Visible = true;
                    mniParolaSifirla.Visible = true;
                    tslKullanici.Text += " (Sistem Yöneticisi)";
                    break;

                case VAR.CalisanTipleri.Sekreter:
                    mniRandevuYonet.Visible = true;
                    mniSeansYonet.Visible = true;
                    mniUzmanKaydet.Visible = true;
                    mniCalisanAra.Visible = true;
                    tslKullanici.Text += " (Sekreter)";
                    break;

                case VAR.CalisanTipleri.Uzman:
                    mniSeansYonet.Visible = true;
                    tslKullanici.Text += " (Uzman)";
                    break;

                default:
                    break;
            }
        }


        public FormAnaSayfa()
        {
            InitializeComponent();
        }

        private void tmrSaat_Tick(object sender, EventArgs e)
        {
            SaatYaz();
        }

        private void mniparolaDegistir_Click(object sender, EventArgs e)
        {
            FormParolaDegistir frm = new FormParolaDegistir();
            frm.calisan = this.calisan;
            frm.ShowDialog();
        }

        private void mniparolaSifirla_Click(object sender, EventArgs e)
        {
            FormParolaSifirla frm = new FormParolaSifirla();
            frm.ShowDialog();
        }

        private void mniuzmanKaydet_Click(object sender, EventArgs e)
        {
            FormUzmanBilgisi frmUzman = new FormUzmanBilgisi();
            frmUzman.ShowDialog();
        }

        private void mnisekreterKaydet_Click(object sender, EventArgs e)
        {
            FormSekreterBilgisi form = new FormSekreterBilgisi();
            form.ShowDialog();
        }

        private void mnicalisanAra_Click(object sender, EventArgs e)
        {
            FormCalisanAra form = new FormCalisanAra();
            form.ShowDialog();
        }

        private void mnirandevuYonet_Click(object sender, EventArgs e)
        {
            FormHastaRandevuYonet form = new FormHastaRandevuYonet();
            form.ShowDialog();
        }

        private void mniseansYonetSekreter_Click(object sender, EventArgs e)
        {
            FormSeansYonetimi form = new FormSeansYonetimi();
            form.ShowDialog();
        }
        private void mniseansYonetUzman_Click(object sender, EventArgs e)
        {
            FormSeansYonetimi form = new FormSeansYonetimi();
            form.Show();
        }
        private void mnicikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        bool girisYapildi = false; // Giriş yapılıp yapılmadığını kontrol etmek için
        private void FormAnaSayfa_Load(object sender, EventArgs e)
        {
            // Hata Kaydet test ediliyor
            Yardimci.HataKaydet(new Exception("Test Hatası"));

            if (!girisYapildi)
            {
                this.Hide();
                FormGiris frmGiris = new FormGiris();
                frmGiris.ShowDialog();

                if (Yardimci.KullaniciNo >= 0)
                {
                    girisYapildi = true; // Giriş yapıldığını işaretle
                    SaatYaz();

                    try
                    {
                        this.calisan = ISK.Calisan.CalisanGetir(Yardimci.KullaniciNo);
                    }
                    catch (Exception ex)
                    {
                        Yardimci.HataKaydet(ex);
                        MessageBox.Show("Serviste bir hata oluştu");
                    }

                    if (this.calisan == null)
                    {
                        return;
                    }

                    // kullanıcı bilgisi durum çubuğunda gösteriliyor
                    tslKullanici.Text = calisan.GoruntuMetni;

                    // menü öğeleri yükleniyor
                    MenuYukle();

                    this.Show(); // FormAnaSayfa'yı tekrar göster
                }
                else
                {
                    this.Close(); // Kullanıcı giriş yapmadıysa uygulamayı kapat
                }
            }
        }
       
    }
}
