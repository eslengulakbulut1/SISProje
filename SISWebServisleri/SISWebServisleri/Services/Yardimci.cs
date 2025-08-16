namespace SISWebServisleri.Services
{
    public class Yardimci
    {
        public static void HataKaydet(Exception ex)
        {
            string dosyaAdi = Environment.CurrentDirectory + "\\SISWebServisleri_Hatalar_" + Guid.NewGuid() +".txt";
            File.WriteAllText(dosyaAdi, ex.ToString());
        }
    }
}
