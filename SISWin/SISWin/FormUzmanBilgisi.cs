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
    public partial class FormUzmanBilgisi : Form
    {
        public VAR.Calisan calisan;
        public FormUzmanBilgisi()
        {
            InitializeComponent();
        }

        private void UzmanYukle()
        {
            txtAd.Text = calisan.Ad;
            txtSoyad.Text = calisan.Soyad;
            txtKimlikNo.Text = calisan.TCKimlikNo;
            txtTelefon.Text = calisan.EvTel;
            txtGSMNo.Text = calisan.CepTel;
            txtUnvan.Text = calisan.Unvan;
            txtEPosta.Text = calisan.Eposta;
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


        private void FormUzmanBilgisi_Load(object sender, EventArgs e)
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
            calisan.Unvan = txtUnvan.Text;
            calisan.CalisanTipi = VAR.CalisanTipleri.Uzman; // çalışan tipi uzman olarak ayarlanacak.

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
