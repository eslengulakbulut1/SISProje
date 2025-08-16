namespace SISVarliklar;

public class Kisi
{
    public int No { get; set; }

    private string _tcKimlikNo = string.Empty;
    public string TCKimlikNo
    {
        get => _tcKimlikNo;
        set => _tcKimlikNo = value.Trim();
    }

    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string CepTel { get; set; } = string.Empty;
    public string EvTel { get; set; } = string.Empty;

    public virtual string GoruntuMetni => $"{Ad} {Soyad}";
}
