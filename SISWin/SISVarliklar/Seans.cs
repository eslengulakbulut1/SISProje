using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISVarliklar;

public class Seans
{
    public int No { get; set; }
    public int UzmanNo { get; set; }
    public int HastaNo { get; set; }
    public DateTime Tarih { get; set; }
    public string BaslangicSaati { get; set; } = string.Empty;
    public string BitisSaati { get; set; } = string.Empty;
    public string SeansNotu { get; set; } = string.Empty;
    public int IptalEdenNo { get; set; }
    public string IptalNotu { get; set; } = string.Empty;
    public string HastaBilgisi { get; set; } = string.Empty;
    public string UzmanBilgisi { get; set; } = string.Empty;
    public bool SeansYapildi { get; set; } = false; // Seans yapıldı mı?
    public bool HastaIptalEtti { get; set; } = true; // Hasta seansı iptal etti mi? (true ise hasta iptal etti, false ise uzman iptal etti)
    public string GoruntuMetni =>
    $"{Tarih.ToShortDateString()} / {BaslangicSaati} - {BitisSaati}"
    + (string.IsNullOrEmpty(HastaBilgisi) ? "" : $"({HastaBilgisi})")
    + (IptalEdenNo > 0 ? "[ipt]" : "");


}
