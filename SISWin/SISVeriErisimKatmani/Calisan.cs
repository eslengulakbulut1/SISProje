using Microsoft.Data.SqlClient;
using System.ComponentModel.Design.Serialization;
using System.Data;
using VAR = SISVarliklar;

namespace SISVeriErisimKatmani;
public class Calisan
{
    public static int KullaniciGirisiniDogrula(string ePosta, string parola)
    {
        string spAdi = "prCalisanGirisiniDogrula";
        Komut k = new Komut(spAdi);

        k.ParametreEkle("@ePosta", ePosta);
        k.ParametreEkle("@parola", parola);

        // ✅ Zaten var olan ParametreEkleOut metodunu kullan
        SqlParameter pSonuc = k.ParametreEkleOut("@CalisanNo", SqlDbType.Int);

        k.Islet(); // prosedürü çalıştır

        int sonuc = (int)pSonuc.Value; // out parametresinden sonucu al ve dön 

        k.Temizle();
        return sonuc;

        //string spAdi = "prCalisanGirisiniDogrula";
        //Komut k = new Komut(spAdi);

        //k.ParametreEkle("@ePosta", ePosta);
        //k.ParametreEkle("@parola", parola);

        //int sonuc = k.IsletInt32();
        //k.Temizle();

        //return sonuc;

    }


    public static SISVarliklar.Calisan? CalisanGetir(int calisanNo)
    {
        string spAdi = "prCalisanGetir";
        VAR.Calisan? calisan = null;
        Komut k = new Komut(spAdi);
        SqlParameter sqlParameter = k.ParametreEkle("@calisanNo", calisanNo);

        SqlDataReader sdr = k.IsletReader();

        while (sdr.Read())
        {
            calisan = CalisanBilgileriYukle(sdr);
        }
        sdr.Close();
        k.Temizle();

        return calisan;
    }

    private static VAR.Calisan? CalisanBilgileriYukle(SqlDataReader sdr)
    {
        VAR.Calisan? calisan = new VAR.Calisan();
        try
        {
            calisan.No = Komut.Int32Getir(sdr, "CalisanNo");
            calisan.Ad = Komut.StringGetir(sdr, "Ad");
            calisan.Soyad = Komut.StringGetir(sdr, "Soyad");
            calisan.Eposta = Komut.StringGetir(sdr, "EPosta");
            calisan.CepTel = Komut.StringGetir(sdr, "CepTel");
            calisan.EvTel = Komut.StringGetir(sdr, "EvTel");
            calisan.Unvan = Komut.StringGetir(sdr, "Unvan");
            calisan.TCKimlikNo = Komut.StringGetir(sdr, "TCKimlikNo");
            calisan.Parola = Komut.StringGetir(sdr, "Parola");

            int calisanTipi = Komut.Int16Getir(sdr, "CalisanTipi");

            calisan.CalisanTipi = (VAR.CalisanTipleri)calisanTipi;
        }
        catch (Exception ex)
        {
            Yardimci.HataKaydet(ex);
            calisan = null;
        }
        return calisan;
    }

    public static bool Kaydet(VAR.Calisan calisan)
    {
        string spAdi = "prCalisanYeniKaydet";
        int etkilenen = 0;

        Komut k = new Komut(spAdi);

        k.ParametreEkleOut("@calisanNo", SqlDbType.Int);

        k.ParametreEkle("@ad", calisan.Ad);
        k.ParametreEkle("@soyad", calisan.Soyad);
        k.ParametreEkle("@eposta", calisan.Eposta);
        k.ParametreEkle("@cepTel", calisan.CepTel);
        k.ParametreEkle("@evTel", calisan.EvTel);
        k.ParametreEkle("@unvan", calisan.Unvan);
        k.ParametreEkle("@tckimlikNo", calisan.TCKimlikNo);
        k.ParametreEkle("@calisanTipi", calisan.CalisanTipi);
        k.ParametreEkle("@parola", calisan.Parola);

        etkilenen = k.Islet();

        if (etkilenen > 0)
            calisan.No = k.OutparametreDegeriGetir("@calisanNo");

        k.Temizle();
        return etkilenen > 0;
    }

    public static bool Guncelle(VAR.Calisan calisan)
    {
        string spAdi = "prCalisanGuncelle";
        int etkilenen = 0;

        Komut k = new Komut(spAdi);
        k.ParametreEkle("@calisanNo", calisan.No);
        k.ParametreEkle("@ad", calisan.Ad);
        k.ParametreEkle("@soyad", calisan.Soyad);
        k.ParametreEkle("@eposta", calisan.Eposta);
        k.ParametreEkle("@cepTel", calisan.CepTel);
        k.ParametreEkle("@evTel", calisan.EvTel);
        k.ParametreEkle("@unvan", calisan.Unvan);
        k.ParametreEkle("@tckimlikNo", calisan.TCKimlikNo);
        k.ParametreEkle("@calisanTipi", calisan.CalisanTipi);
        k.ParametreEkle("@parola", calisan.Parola);

        etkilenen = k.Islet();

        k.Temizle();
        return etkilenen > 0;
    }

    public static VAR.Calisan[] CalisanlariListele(string ad, string soyad)
    {
        string spAdi = "prCalisanlariListele";
        List<VAR.Calisan> calisans = new List<VAR.Calisan>();
        Komut k = new Komut(spAdi);
        k.ParametreEkle("@ad", ad);
        k.ParametreEkle("@soyad", soyad);
        SqlDataReader sdr = k.IsletReader();
        while (sdr.Read())
        {
            VAR.Calisan? calisan = CalisanBilgileriYukle(sdr);
            if (calisan != null)
                calisans.Add(calisan);
        }

        sdr.Close();
        k.Temizle();
        return calisans.ToArray();

    }

    public static bool ParolaDegistir(int calisanNo, string yeniParola)
    {
        string spAdi = "prCalisanParolaDegistir";
        bool sonuc = false;

        Komut k = new Komut(spAdi);
        k.ParametreEkle("@calisanNo", calisanNo);
        k.ParametreEkle("@yeniParola", yeniParola);
        sonuc = k.IsletBool();
        k.Temizle();

        return sonuc;
    }

    public static bool ParolaSifirla(string ePosta, string parola)
    {
        string spAdi = "prCalisanParolaSifirla";
        bool sonuc = false;

        Komut k = new Komut(spAdi);
        k.ParametreEkle("@ePosta", ePosta);
        k.ParametreEkle("@parola", parola);
        sonuc = k.IsletBool();
        k.Temizle();
        return sonuc;
    }
    public static VAR.Calisan[] UzmanlariListele()
    {
        string spAdi = "prCalisanUzmanlariListele";
        List<VAR.Calisan> calisanlar = new List<VAR.Calisan>();
        Komut k = new Komut(spAdi);
        SqlDataReader sdr = k.IsletReader();
        while (sdr.Read())
        {
           VAR.Calisan? calisan = CalisanBilgileriYukle(sdr);
            calisanlar.Add(calisan);
        }
        sdr.Close();
        k.Temizle();
        return calisanlar.ToArray();
    }
}
