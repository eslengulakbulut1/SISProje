using VAR = SISVarliklar;
using System.Data;
using VEK = SISVeriErisimKatmani;

namespace SISIsKatmani;

public class Hasta
{
    public static int Kaydet(VAR.Hasta hasta)
    {
        bool sonuc = false;
        if (hasta.No > 0)
            sonuc = VEK.Hasta.Guncelle(hasta);

        else
            sonuc = VEK.Hasta.Kaydet(hasta);

        if (sonuc)
            return hasta.No;
        else
            return 0;
    }
    public static VAR.Hasta[] HastalariListele(string ad, string soyad)
    {
        VAR.Hasta[]? hastalar = null;

        // Veri erişim katmanından hasta bilgileri alınıyor.
        hastalar = VEK.Hasta.HastalariListele(ad, soyad);
        return hastalar;
    }
    public static VAR.Hasta HastaGetir(int hastaNo)
    {
        VAR.Hasta? hasta = null;

        // Veri erişim katmanından hasta bilgisi alınıyor.
        hasta = VEK.Hasta.HastaGetir(hastaNo);
        return hasta;
    }
    
}
