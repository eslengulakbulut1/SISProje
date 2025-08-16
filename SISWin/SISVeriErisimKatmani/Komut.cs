namespace SISVeriErisimKatmani;

using System;
using System.Data;
using Microsoft.Data.SqlClient;

public class Komut
{
    private SqlConnection cnn;
    private SqlCommand cmd;

    internal Komut(string spAdi)
    {
        cnn = Baglanti.BaglantiGetir();
        KomutOlustur(spAdi);
    }

    internal Komut(string spAdi, SqlConnection baglanti)
    {
        cnn = baglanti;
        KomutOlustur(spAdi);
    }

    private void KomutOlustur(string spAdi)
    {
        try
        {
            cmd = cnn.CreateCommand();
            cmd.CommandText = spAdi;
            cmd.CommandType = CommandType.StoredProcedure;
        }
        catch (SqlException se)
        {
            throw new Exception("Komut oluşturulurken hata oluştu.", se);
        }
    }

    /// <summary>
    /// Parametre ekler.
    /// </summary>
    internal SqlParameter ParametreEkle(string ad, object deger)
    {
        var prm = new SqlParameter(ad, deger);
        cmd.Parameters.Add(prm);
        return prm;
    }

    /// <summary>
    /// OUT parametre ekler.
    /// </summary>
    internal SqlParameter ParametreEkleOut(string ad, SqlDbType tip, int uzunluk = 0)
    {
        var prm = new SqlParameter
        {
            ParameterName = ad,
            SqlDbType = tip,
            Direction = ParameterDirection.Output
        };

        if (uzunluk > 0)
            prm.Size = uzunluk;

        cmd.Parameters.Add(prm);
        return prm;
    }

    /// <summary>
    /// ExecuteScalar ile bool değer döner.
    /// </summary>
    internal bool IsletBool()
    {
        object sonuc = IsletSkaler();
        return sonuc != null && (bool)sonuc;
    }

    private object IsletSkaler()
    {
        try
        {
            cnn.Open();
            return cmd.ExecuteScalar();
        }
        catch (SqlException se)
        {
            Yardimci.HataKaydet(se);
            return null;
        }
        finally
        {
            cnn.Close();
        }
    }

    /// <summary>
    /// Kaynakları temizler.
    /// </summary>
    internal void Temizle()
    {
        Baglanti.BaglantiSonlandir(cnn);
        cmd.Dispose();
    }

    /// <summary>
    /// ExecuteScalar ile int değer döner.
    /// </summary>
    internal int IsletInt32()
    {
        object sonuc = IsletSkaler();
        return sonuc != null ? (int)sonuc : 0;
    }

    /// <summary>
    /// ExecuteReader ile veri okuma başlatır.
    /// </summary>
    internal SqlDataReader IsletReader()
    {
        try
        {
            cnn.Open();
            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
        catch (SqlException se)
        {
            throw new Exception("Veritabanı işlem hatası!", se);
        }
    }

    /// <summary>
    /// ExecuteNonQuery ile çalıştırır.
    /// </summary>
    internal int Islet()
    {
        try
        {
            cnn.Open();
            return cmd.ExecuteNonQuery();
        }
        catch (SqlException se)
        {
            throw new Exception("Veritabanı işlem hatası!", se);
        }
        finally
        {
            cnn.Close();
        }
    }

    internal int OutparametreDegeriGetir(string parametreAdi)
    {
        var deger = cmd.Parameters[parametreAdi].Value;
        return deger != null ? (int)deger : 0;
    }

    // Yardımcı reader metotları
    internal static string StringGetir(SqlDataReader sdr, string alan)
    {
        for (int i = 0; i < sdr.FieldCount; i++)
        {
            if (sdr.GetName(i).Equals(alan, StringComparison.OrdinalIgnoreCase))
            {
                return !sdr.IsDBNull(i) ? sdr.GetString(i) : string.Empty;
            }
        }

        // Alan hiç bulunamazsa boş dön
        return string.Empty;
    }


    internal static int Int32Getir(SqlDataReader sdr, string alan)
    {
        int index = sdr.GetOrdinal(alan);
        return !sdr.IsDBNull(index) ? sdr.GetInt32(index) : -1;
    }

    internal static int Int16Getir(SqlDataReader sdr, string alan)
    {
        int index = sdr.GetOrdinal(alan);
        return !sdr.IsDBNull(index) ? sdr.GetInt16(index) : -1;
    }

    internal static DateTime DateTimeGetir(SqlDataReader sdr, string alan)
    {
        int index = sdr.GetOrdinal(alan);
        return !sdr.IsDBNull(index) ? sdr.GetDateTime(index) : DateTime.MinValue;
    }

    internal static bool BoolGetir(SqlDataReader sdr, string alan)
    {
        int index = sdr.GetOrdinal(alan);
        return !sdr.IsDBNull(index) && sdr.GetBoolean(index);
    }
}
