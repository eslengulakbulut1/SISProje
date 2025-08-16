namespace SISVarliklar;

public class Hasta : Kisi
{
    public DateTime DogumTarihi { get; set; } = DateTime.MinValue;

    /// <summary>
    /// E:Erkek, K:Kadın
    /// </summary>
    public string Cinsiyeti { get; set; } = string.Empty;

    public string Adres { get; set; } = string.Empty;

    public override string GoruntuMetni =>
        $"{Ad}   {Soyad} ({EvTel})";
}
