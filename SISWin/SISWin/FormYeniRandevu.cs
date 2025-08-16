using SISVarliklar;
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
    public partial class FormYeniRandevu : Form
    {
        public VAR.Hasta hasta;
        public VAR.Calisan? uzman;
        public VAR.Seans seans;

        private void UzmanlariYukle() 
        {
            VAR.Calisan[] calisanlar = null;
            try
            {
                // Veri erişim katmanından uzman bilgileri alınıyor.
                calisanlar = ISK.Calisan.UzmanlariListele();
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Uzman bilgileri yüklenemedi.");
            }
            cbbUzmanlar.DataSource = calisanlar;
            cbbUzmanlar.DisplayMember = "GoruntuMetni";
        }
        private void UzmanSeanslariniYukle() 
        {
            VAR.Seans[] seanslar = null;
            try
            {
                // Veri erişim katmanından uzman bilgileri alınıyor.
                seanslar = ISK.Seans.UzmanSeanslariniListele(uzman.No);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Uzman bilgileri yüklenemedi.");
            }
            cbbSeanslar.DataSource = seanslar;
            cbbSeanslar.DisplayMember = "GoruntuMetni";
        }

        private bool KullaniciGirdisiDogrula()
        {
            if (uzman == null)
            {
                MessageBox.Show("Uzman bilgisini boş geçemezsiniz.");
                cbbUzmanlar.Focus();
                return false;
            }
            if (seans == null)
            {
                MessageBox.Show("Seans bilgisini boş geçemezsiniz.");
                cbbSeanslar.Focus();
                return false;
            }

            return true;
        }


        public FormYeniRandevu()
        {
            InitializeComponent();
        }

        private void FormYeniRandevu_Load(object sender, EventArgs e)
        {
            lblHasta.Text = hasta.GoruntuMetni;
            UzmanlariYukle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            bool dogruMu = KullaniciGirdisiDogrula();
            bool sonuc = false;

            if (!dogruMu)
                return;
            try
            {
                seans.HastaNo = hasta.No;
                sonuc = ISK.Seans.RandevuKaydet(seans.No, hasta.No);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
            }
            if(sonuc)
            {
                MessageBox.Show("Kayıt işlemi tamamlandı");
                this.Close();
            }
            else
                MessageBox.Show("Kayıt işlemi başarısız. Lütfen daha sonra tekrar deneyiniz.");
        }

        private void cbbUzmanlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            uzman = (VAR.Calisan)cbbUzmanlar.SelectedItem;
            UzmanSeanslariniYukle();
        }

        private void cbbSeanslar_SelectedIndexChanged(object sender, EventArgs e)
        {
            seans = (VAR.Seans)cbbSeanslar.SelectedItem;
        }
    }
}
