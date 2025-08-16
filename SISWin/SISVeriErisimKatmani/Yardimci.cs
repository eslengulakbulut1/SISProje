namespace SISVeriErisimKatmani;

public class Yardimci
{
    public static void HataKaydet(Exception ex)
    {
        // hata işletim sistemi olay günlüğüne kaydedilir
        string dosyaAdi = Environment.CurrentDirectory + "\\SISVeriErisimKatmani_Hata_" + Guid.NewGuid() + ".txt";
        File.WriteAllText(dosyaAdi, ex.ToString());
    }
}