using VAR = SISVarliklar;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SISVeriErisimKatmani;

public class Hasta
{
    public static bool Kaydet(VAR.Hasta hasta)
    {
        string spAdi = "prHastaYeniKaydet";
        int etkilenen = 0;

        Komut k = new Komut(spAdi);
        k.ParametreEkle("@tCKimlikNo", hasta.TCKimlikNo);
        k.ParametreEkle("@ad", hasta.Ad);
        k.ParametreEkle("@soyad", hasta.Soyad);
        k.ParametreEkle("@dogumTarihi", hasta.DogumTarihi);
        k.ParametreEkle("@cepTel", hasta.CepTel);
        k.ParametreEkle("@ePosta", hasta.Eposta);
        k.ParametreEkle("@adres", hasta.Adres);
        k.ParametreEkle("@cinsiyeti", hasta.Cinsiyeti);
        k.ParametreEkle("@evTel", hasta.EvTel);
        k.ParametreEkleOut("@hastaNo", SqlDbType.Int, 0);

        etkilenen = k.Islet();
        if (etkilenen > 0)
            hasta.No = k.OutparametreDegeriGetir("@hastaNo");

        k.Temizle();
        return etkilenen > 0;
    }

    public static bool Guncelle(VAR.Hasta hasta)
    {
        string spAdi = "prHastaGuncelle";
        int etkilenen = 0;

        Komut k = new Komut(spAdi);
        k.ParametreEkle("@hastaNo", hasta.No);
        k.ParametreEkle("@tCKimlikNo", hasta.TCKimlikNo);
        k.ParametreEkle("@ad", hasta.Ad);
        k.ParametreEkle("@soyad", hasta.Soyad);
        k.ParametreEkle("@dogumTarihi", hasta.DogumTarihi);
        k.ParametreEkle("@cepTel", hasta.CepTel);
        k.ParametreEkle("@ePosta", hasta.Eposta);
        k.ParametreEkle("@adres", hasta.Adres);
        k.ParametreEkle("@cinsiyeti", hasta.Cinsiyeti);
        k.ParametreEkle("@evTel", hasta.EvTel);

        etkilenen = k.Islet();
        k.Temizle();
        return etkilenen > 0;
    }
    public static VAR.Hasta[] HastalariListele(string ad, string soyad)
    {
        string spAdi = "prHastalariListele";
        List<VAR.Hasta> hastalar = new List<VAR.Hasta>(); 

        Komut k = new Komut(spAdi);
        k.ParametreEkle("@ad", ad); 
        k.ParametreEkle("@soyad", soyad);

        SqlDataReader sdr = k.IsletReader();

        while (sdr.Read())
        {
            VAR.Hasta hasta = HastaBilgileriYukle(sdr);
            hastalar.Add(hasta);
        }
        sdr.Close();
        k.Temizle();

        return hastalar.ToArray();
    }
    public static VAR.Hasta HastaGetir(int hastaNo)
    {
        string spAdi = "prHastaGetir";
        VAR.Hasta hasta = null;
        Komut k = new Komut(spAdi);
        k.ParametreEkle("@hastaNo", hastaNo);
        SqlDataReader sdr = k.IsletReader();
        while (sdr.Read())
        {
            hasta = HastaBilgileriYukle(sdr);
        }
        sdr.Close();
        k.Temizle();
        return hasta;
    }   
    private static VAR.Hasta HastaBilgileriYukle(SqlDataReader sdr)
    {
        VAR.Hasta hasta = new VAR.Hasta();
        hasta.No = Komut.Int32Getir(sdr, "HastaNo");
        hasta.TCKimlikNo = Komut.StringGetir(sdr, "TCKimlikNo");
        hasta.Ad = Komut.StringGetir(sdr, "Ad");
        hasta.Soyad = Komut.StringGetir(sdr, "Soyad");
        hasta.DogumTarihi = Komut.DateTimeGetir(sdr, "DogumTarihi");
        hasta.CepTel = Komut.StringGetir(sdr, "CepTel");
        hasta.Eposta = Komut.StringGetir(sdr, "Eposta");
        hasta.Adres = Komut.StringGetir(sdr, "Adres");
        hasta.Cinsiyeti = Komut.StringGetir(sdr, "Cinsiyeti");
        hasta.EvTel = Komut.StringGetir(sdr, "EvTel");
        return hasta;
    }
    
}