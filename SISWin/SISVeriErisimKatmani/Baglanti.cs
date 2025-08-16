using System.Data;
using Microsoft.Data.SqlClient;


namespace SISVeriErisimKatmani;

public class Baglanti
{
    static string baglantiMetni = "Server=DESKTOP-BIUD2UP\\MSSQLSERVER01;Database=SIS;User Id=sa;Password=eslen1905;TrustServerCertificate=True;";
    // bu veri tabanı bağlantısı 

    ///<summary>
    ///Yeni bir bağlantı oluşturularak yollanıyor.
    ///</summary>
    ///<returns>Yeni bağlantı.</returns>
    public static SqlConnection BaglantiGetir()
    {
        SqlConnection baglanti= new SqlConnection(baglantiMetni);
        return baglanti;
    }

    ///<summary>
    ///Mevcut bağlantıyı sonlandırır.
    ///</summary>
    ///<param name="baglanti">Sonlandırılacak bağlantı.</param>
    
    public static void BaglantiSonlandir(SqlConnection baglanti)
    {
        if (baglanti != null)
        {
            return;
        }
        if (baglanti.State != ConnectionState.Closed && baglanti.State != ConnectionState.Broken)
        {
            baglanti.Close();
        }
        baglanti.Dispose(); 
    }
}
