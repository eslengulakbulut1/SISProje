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
    public partial class FormSekreterBilgisi : Form
    {
        public VAR.Calisan calisan;
        private void UzmanYukle()
        {
            txtAd.Text = calisan.Ad;
            txtSoyad.Text = calisan.Soyad;
            txtKimlikNo.Text = calisan.TCKimlikNo;
            txtEPosta.Text = calisan.Eposta;
            txtTelefon.Text = calisan.EvTel;
            txtGSMNo.Text = calisan.CepTel;
        }

        private bool KullaniciGirdisiDogrula()
        {
            if (string.IsNullOrEmpty(txtAd.Text))
            {
                MessageBox.Show("Ad alanı boş bırakılamaz.");
                txtAd.SelectAll();
                txtAd.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtSoyad.Text))
            {
                MessageBox.Show("Soyad alanı boş bırakılamaz.");
                txtSoyad.SelectAll();
                txtSoyad.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtEPosta.Text))
            {
                MessageBox.Show("E-Posta alanı boş bırakılamaz.");
                txtSoyad.SelectAll();
                txtSoyad.Focus();
                return false;
            }
            return true;
        }

        public FormSekreterBilgisi()
        {
            InitializeComponent();
        }

        private void FormSekreterBilgisi_Load(object sender, EventArgs e)
        {
            if(calisan != null)
                UzmanYukle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            bool dogruMu = KullaniciGirdisiDogrula();
            if (!dogruMu)
                return;

            // yeni kayıtsa yeni bir çalışan nesnesi oluşturulacak,
            if (calisan == null)
                calisan = new VAR.Calisan();

            // çalışan bilgileri doldurulacak.
            calisan.Ad = txtAd.Text;
            calisan.Soyad = txtSoyad.Text;
            calisan.TCKimlikNo = txtKimlikNo.Text;
            calisan.Eposta = txtEPosta.Text;
            calisan.EvTel = txtTelefon.Text;
            calisan.CepTel = txtGSMNo.Text;
            calisan.CalisanTipi = VAR.CalisanTipleri.Sekreter; // çalışan tipi sekreter olarak ayarlanacak.

            int sonuc = 0;

            // servis çağrılıyor.
            try
            {
                sonuc = ISK.Calisan.Kaydet(calisan);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu");
            }

            if (sonuc > 0)
            {
                MessageBox.Show("Çalışan bilgileri kaydedildi.");
                this.Close();
            }

            else
                MessageBox.Show("Çalışan bilgileri kaydedilemedi. Lütfen tekrar deneyiniz.");
        }
    }
}
