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
using System.Diagnostics.Eventing.Reader;

namespace SISWin
{
    public partial class FormYeniSeans : Form
    {
        public  VAR.Calisan? uzman = null;
        private const int enKisaSeansSuresi = 30; // dakika cinsinden

        public FormYeniSeans()
        {
            InitializeComponent();
        }

        private bool KullaniciGirdisiDogrula()
        {
            if (dtpBaslangic.Value > dtpBitis.Value)
            {
                MessageBox.Show("Bitiş saati, başlangıç saatinden önce olamaz.");
                dtpBaslangic.Focus();
                return false;
            }
            double seansSuresi = dtpBitis.Value.Subtract(dtpBaslangic.Value).TotalMinutes;
            if (seansSuresi < enKisaSeansSuresi)
            {
                MessageBox.Show($"Seans süresi en az {enKisaSeansSuresi} dakika olmalıdır.");
                dtpBitis.Focus();
                return false;
            }
            return true;

        }

        private void FormYeniSeans_Load(object sender, EventArgs e)
        {
            lblUzman.Text = uzman?.GoruntuMetni;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            bool dogruMu = KullaniciGirdisiDogrula();
            if (!dogruMu)
                return;

            VAR.Seans seans = new VAR.Seans();
            seans.UzmanNo = uzman.No;
            seans.Tarih = dtpTarih.Value;
            seans.BaslangicSaati = dtpBaslangic.Value.ToShortTimeString();
            seans.BitisSaati = dtpBitis.Value.ToShortTimeString();

            int sonuc = 0;
            try
            {
                sonuc = ISK.Seans.Kaydet(seans); // ✅ Artık veriler gerçekten gidiyor
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show($"Seans kaydı sırasında hata oluştu: {ex.Message}");
            }

            if (sonuc > 0)
            {
                MessageBox.Show("Kayıt işlemi tamamlandı");
                this.Close();
            }

            else if (sonuc == -1)
            {
                MessageBox.Show("Seans kaydı sırasında çakışma tespit edildi. Lütfen seans saatlerini kontrol edin.");
            }
            else
            {
                MessageBox.Show("Seans kaydı başarısız oldu. Lütfen tekrar deneyin.");
            }
        }
    }
}
