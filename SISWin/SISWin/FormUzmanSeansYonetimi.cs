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
using ISK = SISIsKatmani;

namespace SISWin
{
    public partial class FormUzmanSeansYonetimi : Form
    {
        public VAR.Calisan? uzman = null;
        private VAR.Hasta? hasta = null;
        private VAR.Seans? aktifSeans = null;
        private VAR.Seans? gecmisSeans = null;

        private void UzmanSeanslariniYukle() 
        {
            VAR.Seans[]? seanslar = null;
            try
            {
                seanslar = ISK.Seans.UzmanSeanslariniListele(uzman.No);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
            }
            cbbSeanslar.DataSource = seanslar;
            cbbSeanslar.DisplayMember = "GoruntuMetni";
        }
        private void BilgileriYukle() 
        {
            if (hasta != null)
            {
                // hasta bilgileri yükleniyor
                lblAd.Text = hasta.Ad;
                lblSoyad.Text = hasta.Soyad;
                lblTCKimlikNo.Text = hasta.TCKimlikNo;
                lblDogumTarihi.Text = hasta.DogumTarihi.ToShortDateString();
                lblCinsiyet.Text = hasta.Cinsiyeti;
                lblGSMNo.Text = hasta.CepTel;
                lblEPosta.Text = hasta.Eposta;
                lblTelefonNo.Text = hasta.EvTel;
                lblAdres.Text = hasta.Adres;

                // aktif seans notunu yükle
                txtAktifSeansNotu.Text = aktifSeans?.SeansNotu;

                VAR.Seans[] hastaSeanslari = null;
                try
                {
                    hastaSeanslari = ISK.Seans.HastaSeanslariniListele(hasta.No);
                }
                catch (Exception ex)
                {
                    Yardimci.HataKaydet(ex);
                    MessageBox.Show("Serviste bir hata oluştu.");
                }
                lstSeanslar.DataSource = hastaSeanslari;
                lstSeanslar.DisplayMember = "GoruntuMetni";
            }
        }
        private bool SeansNotuKaydet(int seansNo, string seansNotu)
        {
            bool sonuc = false;
            try
            {
                sonuc = ISK.Seans.NotGuncelle(seansNo, seansNotu);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu");
            }
            return sonuc;
        }

        private void EkraniTemizle()
        {
            hasta = null;

            // hasta bilgisi temizleniyor
            lblTCKimlikNo.Text = "";
            lblAd.Text = "";
            lblSoyad.Text = "";
            lblDogumTarihi.Text = "";
            lblCinsiyet.Text = "";
            lblGSMNo.Text = "";
            lblEPosta.Text = "";
            lblTelefonNo.Text = "";
            lblAdres.Text = "";
        }


        public FormUzmanSeansYonetimi()
        {
            InitializeComponent();
        }

        private void cbbSeanslar_SelectedIndexChanged(object sender, EventArgs e)
        {
            EkraniTemizle();
            aktifSeans = (VAR.Seans)cbbSeanslar.SelectedItem;
            if(aktifSeans.HastaNo > 0)
            {
                try
                {
                    hasta = ISK.Hasta.HastaGetir(hasta.No);
                }
                catch (Exception ex)
                {
                    Yardimci.HataKaydet(ex);
                    MessageBox.Show("Serviste bir hata oluştu.");
                }
            }
            BilgileriYukle();
        }

        private void lstSeanslar_SelectedIndexChanged(object sender, EventArgs e)
        {
            gecmisSeans = (VAR.Seans)lstSeanslar.SelectedItem;
            if (gecmisSeans != null)
            {
                txtGecmisSeansNotu.Text = gecmisSeans.SeansNotu;
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtGecmisSeansNotu.Text))
            {
                MessageBox.Show("Lütfen geçmiş seans notunu giriniz.");
                txtGecmisSeansNotu.Focus();
                return;
            }

            bool sonuc = SeansNotuKaydet(gecmisSeans.No, txtGecmisSeansNotu.Text);
            if (sonuc)
            {
                MessageBox.Show("Eski seans notu gğncellendi");
                gecmisSeans.SeansNotu = txtGecmisSeansNotu.Text;
            }
            else
                MessageBox.Show("Eski seans notu güncellenemedi. Lütfen tekrar deneyiniz.");
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtAktifSeansNotu.Text))
            {
                MessageBox.Show("Lütfen aktif seans notunu giriniz.");
                txtAktifSeansNotu.Focus();
                return;
            }

            bool sonuc = SeansNotuKaydet(aktifSeans.No, txtAktifSeansNotu.Text);

            if (sonuc)
            {
                MessageBox.Show("Seans notu başarıyla kaydedildi.");
                aktifSeans.SeansNotu = txtAktifSeansNotu.Text;
                EkraniTemizle();
                UzmanSeanslariniYukle();
            }
            else
                MessageBox.Show("Seans notu kaydedilemedi. Lütfen tekrar deneyiniz.");

        }

        private void FormUzmanSeansYonetimi_Load(object sender, EventArgs e)
        {
            EkraniTemizle();
            try
            {
                uzman = ISK.Calisan.CalisanGetir(Program.KullaniciNo);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
            }
            UzmanSeanslariniYukle();
        }
    }
}
