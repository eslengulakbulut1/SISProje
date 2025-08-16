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
    public partial class FormHastaBilgisi : Form
    {
        public VAR.Hasta hasta;

        private void HastaYukle()
        {
            txtAd.Text = hasta.Ad;
            txtSoyad.Text = hasta.Soyad;
            txtKimlikNo.Text = hasta.TCKimlikNo;
            txtGSMNo.Text = hasta.CepTel;
            txtAdres.Text = hasta.Adres;
            cbbCinsiyet.SelectedText = hasta.Cinsiyeti;
            dtpDogumTarihi.Value = hasta.DogumTarihi;
            txtTelefon.Text = hasta.EvTel;
            txtEPosta.Text = hasta.Eposta;
        }

        private bool KullaniciGirdisiDogrula()
        {
            if (string.IsNullOrEmpty(txtAd.Text))
            {
                MessageBox.Show("Ad alanı boş bırakılamaz");
                txtAd.SelectAll();
                txtAd.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtSoyad.Text))
            {
                MessageBox.Show("Soyad alanı boş bırakılamaz");
                txtSoyad.SelectAll();
                txtSoyad.Focus();
                return false;
            }
            return true;
        }

        public FormHastaBilgisi()
        {
            InitializeComponent();
        }

        private void FormHastaBilgisi_Load(object sender, EventArgs e)
        {
            dtpDogumTarihi.Value = DateTime.Now;
            cbbCinsiyet.SelectedIndex = 0; // İlk öğe "Erkek" olarak varsayıldı
            if (hasta != null)
            {
                HastaYukle();
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            bool dogruMu = KullaniciGirdisiDogrula();
            if(!dogruMu)
                return;

            // yeni kayıtsa, yeni bir calisan nesnesi oluşturulur
            if (hasta == null)
                hasta = new VAR.Hasta();

            // kullanıcı girdileri hasta nesnesine aktarılır
            hasta.Ad = txtAd.Text;
            hasta.Soyad = txtSoyad.Text;
            hasta.TCKimlikNo = txtKimlikNo.Text;
            hasta.CepTel = txtGSMNo.Text;
            hasta.Adres = txtAdres.Text;
            hasta.Cinsiyeti = cbbCinsiyet.Items[cbbCinsiyet.SelectedIndex].ToString();
            hasta.DogumTarihi = dtpDogumTarihi.Value;
            hasta.EvTel = txtTelefon.Text;
            hasta.Eposta = txtEPosta.Text;

            int sonuc = 0;

            // servis çağırılıyor
            try
            {
                sonuc = ISK.Hasta.Kaydet(hasta);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
            }
            if(sonuc > 0)
            {
                MessageBox.Show("Hasta bilgileri başarıyla kaydedildi.");
                this.Close();
            }
            else
                MessageBox.Show("Hasta bilgileri kaydedilemedi.");
        }

    }
}
