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
    public partial class FormParolaSifirla : Form
    {
        public FormParolaSifirla()
        {
            InitializeComponent();
        }
        private bool KullaniciGirdisiDogrula()
        {
            if(string.IsNullOrEmpty(txtEPosta.Text))
            {
                MessageBox.Show("E posta bilgisi boş geçilmez.");
                txtEPosta.SelectAll();
                txtEPosta.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtYeni.Text))
            {
                MessageBox.Show("Kullanıcı adı boş geçilmez.");
                txtYeni.SelectAll();
                txtYeni.Focus();
                return false;
            }
            return true;
        }


        private void btnDegistir_Click(object sender, EventArgs e)
        {
            bool dogruMu = KullaniciGirdisiDogrula();
            if (!dogruMu)
                return;

            // servis çağırılıyor

            bool sonuc = false;
            try
            {
                sonuc = ISK.Calisan.ParolaSifirla(txtEPosta.Text, txtYeni.Text);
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
                MessageBox.Show("Parola başarıyla sıfırlandı.");

        }
    }
}
