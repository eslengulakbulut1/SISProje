namespace SISVarliklar;

public class Calisan : Kisi
{
    public string Unvan { get; set; } = string.Empty;
    public string Parola { get; set; } = string.Empty;

    /// <summary>
    /// 0: Sekreter, 1: Uzman
    /// </summary>
    public CalisanTipleri CalisanTipi { get; set; }

    public override string GoruntuMetni =>
        CalisanTipi == CalisanTipleri.Uzman
            ? $"{Ad} {Soyad} ({Unvan})"
            : base.GoruntuMetni;
}

public enum CalisanTipleri
{
    SistemYoneticisi,
    Sekreter,
    Uzman
}
