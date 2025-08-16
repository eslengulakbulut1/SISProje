using System;
using System.IO;

namespace SISWin
{
    public class Yardimci
    {
        public static int KullaniciNo = 0;  
        public static void HataKaydet(Exception ex)
        {
            // hata işletim sistemi olay günlüğüne kaydedilir
            string dosyaAdi = Environment.CurrentDirectory + "\\SISVeriErisimKatmani_Hata_" + Guid.NewGuid() + ".txt";
            File.WriteAllText(dosyaAdi, ex.ToString());
        }

    }
}
