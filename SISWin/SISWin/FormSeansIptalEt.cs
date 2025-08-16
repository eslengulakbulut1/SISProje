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
    public partial class FormSeansIptalEt : Form
    {
        public VAR.Seans seans;

        public FormSeansIptalEt()
        {
            InitializeComponent();
        }

        private bool KullaniciGirdisiDogrula()
        {
            if (string.IsNullOrEmpty(txtIptalNedeni.Text))
            {
                MessageBox.Show("Lütfen iptal notunu giriniz.");
                txtIptalNedeni.Focus();
                return false;
            }
            return true;
        }

        private void FormSeansIptalEt_Load(object sender, EventArgs e)
        {
            lblUzman.Text = seans.UzmanBilgisi;
            lblSeans.Text = seans.GoruntuMetni;
            seans.IptalEdenNo = Program.KullaniciNo;
        }

        private void btnIptalEt_Click(object sender, EventArgs e)
        {
            bool dogruMu = KullaniciGirdisiDogrula();
            if (!dogruMu)
                return;

            bool sonuc = false;
            // servis çağırılıyor.

            try
            {
                sonuc = ISK.Seans.IptalEt(seans);
            }
            catch (Exception ex)
            {

                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
            }
            if(sonuc)
                MessageBox.Show("Seans başarıyla iptal edildi.");

            else
                MessageBox.Show("Seans iptal edilemedi. Lütfen daha sonra tekrar deneyiniz.");

            this.Close();
        }
    }
}
