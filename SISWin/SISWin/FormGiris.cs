using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ISK = SISIsKatmani;
using VAR = SISVarliklar;


namespace SISWin
{
    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();
        }

        private void btnGir_Click(object sender, EventArgs e)
        {
            // Kullanıcı girişi kontrolü
            if(string.IsNullOrEmpty(txtKullanici.Text))
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz.");
                txtKullanici.SelectAll();
                txtKullanici.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtParola.Text))
            {
                MessageBox.Show("Şifre boş bırakılamaz.");
                txtParola.SelectAll();
                txtParola.Focus();
                return;
            }

            int calisanNo = 0;
            // servis çağırılıyor. 
            try
            {
                calisanNo = ISK.Calisan.KullaniciGirisiniDoğrula(txtKullanici.Text, txtParola.Text);

            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu. Lütfen tekrar deneyiniz.");
            }

            if (calisanNo > 0)
            {
                // Giriş başarılı
                Yardimci.KullaniciNo = calisanNo;
                this.Close(); // Formu kapat
            }
            else
            {
                // Giriş başarısız
                MessageBox.Show("Kullanıcı adı veya şifre yanlış.");
                txtKullanici.SelectAll();
                txtKullanici.Focus();
            }
        }


        private void FormGiris_Load(object sender, EventArgs e)
        {

        }

    }
}
