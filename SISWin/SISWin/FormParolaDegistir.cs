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
using System.Web;

namespace SISWin
{

    public partial class FormParolaDegistir : Form
    {
        public FormParolaDegistir()
        {
            InitializeComponent();
        }

        public VAR.Calisan calisan { get; internal set; }
        private bool KullaniciGirdisiDogrula()
        {
            if (string.IsNullOrEmpty(txtEski.Text))
            {
                MessageBox.Show("Eski parola bilgisi boş bırakılamaz.");
                txtEski.SelectAll();
                txtEski.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtYeni.Text))
            {
                MessageBox.Show("Yeni parola bilgisi boş bırakılamaz.");
                txtYeni.SelectAll();
                txtYeni.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtYeni2.Text))
            {
                MessageBox.Show("Yeni parola (tekrar) bilgisi boş bırakılamaz.");
                txtYeni2.SelectAll();
                txtYeni2.Focus();
                return false;
            }
            if(txtYeni.Text != txtYeni2.Text)
            {
                MessageBox.Show("Yeni parola ve yeni parola (tekrar) bilgileri eşleşmiyor.");
                txtYeni2.SelectAll();
                txtYeni2.Focus();
                return false;
            }

            return true;
        }
        private void btnDegistir_Click(object sender, EventArgs e)
        {
            bool dogruMu = KullaniciGirdisiDogrula();
            if (!dogruMu)
                return;

            bool sonuc = false;

            // servis çağırılıyor
            try
            {
                sonuc = ISK.Calisan.ParolaDegistir(calisan.No, txtYeni.Text);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
            }
            if (sonuc)
            {
                MessageBox.Show("İşlem gerçekleştirilirken bir hata oluştu.");
                this.Close();
            }
            else
                MessageBox.Show("Parola başarıyla değiştirildi.");
        }
        
    }
}
