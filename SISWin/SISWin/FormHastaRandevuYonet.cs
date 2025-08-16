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
    public partial class FormHastaRandevuYonet : Form
    {
        public FormHastaRandevuYonet()
        {
            InitializeComponent();
        }
        public VAR.Hasta? hasta = null;
        public VAR.Seans? sonRandevu = null;
        public VAR.Seans? sonSeans = null;

        private void RandevuBilgisiYukle()
        {
            RandevuBilgisiTemizle();
            try
            {
                sonRandevu = ISK.Seans.SonRandevuBilgisiGetir(hasta.No);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
                return;
            }

            if (sonRandevu != null)
            {
                lblRandevuSeans.Text = sonRandevu.GoruntuMetni;
                lblRandevuUzman.Text = sonRandevu.UzmanBilgisi;
                lnkRandevuIptal.Enabled = true;
            }
            else
                lnkYeniRandevu.Enabled = true;

            try
            {
                sonRandevu = ISK.Seans.SonSeansBilgisiGetir(hasta.No);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
                return;
            }
            if (sonRandevu != null)
            {
                lblSeansSeans.Text = sonSeans.GoruntuMetni;
                lblSeansUzman.Text = sonSeans.UzmanBilgisi;
                lblSeansNot.Text = sonSeans.SeansNotu;
            }
        }
        private void HastalariListele()
        {
            lstHastalar.DisplayMember = "GoruntuMetni";
            VAR.Hasta[] hastalar = null;
            try
            {
                // Veri erişim katmanından hasta bilgileri alınıyor.
                hastalar = ISK.Hasta.HastalariListele(txtAd.Text, txtSoyad.Text);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
                return;
            }
            finally
            {
                lstHastalar.DataSource = hastalar;
            }
        }
        private void HastaBilgisiYukle()
        {
            HastaBilgisiTemizle();

            lblAd.Text = hasta?.Ad;
            lblSoyad.Text = hasta?.Soyad;
            lblGSMNo.Text = hasta?.CepTel;
            lblAdres.Text = hasta?.Adres;
            lblDogumTarihi.Text = hasta?.DogumTarihi.ToShortDateString();
            lblCinsiyet.Text = hasta?.Cinsiyeti;
            lblTelefonNo.Text = hasta?.EvTel;
            lblEPosta.Text = hasta?.Eposta;
            lblTCKimlikNo.Text = hasta?.TCKimlikNo;

        }
        private void RandevuBilgisiTemizle()
        {
            lblRandevuSeans.Text = " ";
            lblRandevuUzman.Text = " ";

            lblSeansSeans.Text = " ";
            lblSeansUzman.Text = " ";
            lblSeansNot.Text = " ";

            lnkYeniRandevu.Enabled = false;
            lnkRandevuIptal.Enabled = false;
        }
        private void HastaBilgisiTemizle()
        {
            lblAd.Text = " ";
            lblSoyad.Text = " ";
            lblGSMNo.Text = " ";
            lblAdres.Text = " ";
            lblDogumTarihi.Text = " ";
            lblCinsiyet.Text = " ";
            lblTelefonNo.Text = " ";
            lblEPosta.Text = " ";
            lblTCKimlikNo.Text = " ";
        }
        private void FormHastaRandevuYonet_Load(object sender, EventArgs e)
        {
            HastaBilgisiTemizle();
            RandevuBilgisiTemizle();
        }
        private void lnkYeniHastaGir_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // burası bug olabilir?
            FormHastaBilgisi form = new FormHastaBilgisi();
            DialogResult cevap = form.ShowDialog();
            if (cevap == DialogResult.OK)
            {
                txtAd.Text = form.hasta.Ad;
                txtSoyad.Text = form.hasta.Soyad;
                HastalariListele();
                if (lstHastalar.Items.Count > 0)
                    lstHastalar.SelectedIndex = 0;
            }

        }
        private void lnkHastaGuncelle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int index = lstHastalar.SelectedIndex;
            FormHastaBilgisi form = new FormHastaBilgisi();
            form.hasta = this.hasta;
            form.ShowDialog();

            HastalariListele();
            lstHastalar.SelectedIndex = index;
        }
        private void lnkYeniRandevu_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormYeniRandevu form = new FormYeniRandevu();
            form.hasta = this.hasta;
            form.ShowDialog();

            RandevuBilgisiYukle();
        }
        private void lnkRandevuIptal_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string mesaj = "Seçili randevuyu iptal etmek istediğinize emin misiniz?";
            DialogResult cevap = MessageBox.Show(mesaj, "Randevu İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                bool sonuc = false;
                try
                {
                    sonuc = ISK.Seans.RandevuIptalEt(sonRandevu.No);
                }
                catch (Exception ex)
                {
                    Yardimci.HataKaydet(ex);
                    MessageBox.Show("Serviste bir hata oluştu.");
                    return;
                }
                if (sonuc)
                    RandevuBilgisiYukle();
            }
            
        }
        private void btnAra_Click(object sender, EventArgs e)
        {
            HastalariListele();
        }
        private void lstHastalar_SelectedIndexChanged(object sender, EventArgs e)
        {
            hasta = (VAR.Hasta)lstHastalar.Items[lstHastalar.SelectedIndex];
            HastaBilgisiYukle();
            RandevuBilgisiYukle();
        }

        private void lblRandevuSeans_Click(object sender, EventArgs e)
        {

        }
    }
}
