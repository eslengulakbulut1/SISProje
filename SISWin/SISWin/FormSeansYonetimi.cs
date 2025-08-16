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
    public partial class FormSeansYonetimi : Form
    {
        public FormSeansYonetimi()
        {
            InitializeComponent();
        }

        public VAR.Calisan uzman = null;

        private void UzmanlariYukle()
        {
            cbbUzmanlar.DataSource = ISK.Calisan.UzmanlariListele();
            cbbUzmanlar.DisplayMember = "GoruntuMetni";
        }
        private void UzmanSeanslariniYukle()
        {
            VAR.Seans[] seanslar = null;
            try
            {
                seanslar = ISK.Seans.UzmanSeanslariniListele(uzman.No);
            }
            catch (Exception ex)
            {
                Yardimci.HataKaydet(ex);
                MessageBox.Show("Serviste bir hata oluştu.");
            }
            lstSeanslar.DataSource = seanslar;
            lstSeanslar.DisplayMember = "GoruntuMetni";

            if (lstSeanslar.Items.Count > 0 && lstSeanslar.SelectedIndex > -1)
                lnkSeansIptalEt.Enabled = true;
            else
                lnkSeansIptalEt.Enabled = false;
        }

        private void FormSeansYonetimi_Load(object sender, EventArgs e)
        {
            UzmanlariYukle();
        }

        private void cbbUzmanlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.uzman = (VAR.Calisan)cbbUzmanlar.SelectedItem;
            UzmanSeanslariniYukle();
        }


        private void lnkSeansEkle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormYeniSeans formYeniSeans = new FormYeniSeans();
            formYeniSeans.uzman = this.uzman;
            formYeniSeans.ShowDialog();
            UzmanSeanslariniYukle();

        }

        private void lnkSeansIptalEt_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            VAR.Seans seans = (VAR.Seans)lstSeanslar.SelectedItem;
            FormSeansIptalEt formSeansIptalEt = new FormSeansIptalEt();
            formSeansIptalEt.seans = seans;
            formSeansIptalEt.ShowDialog();
            UzmanSeanslariniYukle();
        }

        private void lstSeanslar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
