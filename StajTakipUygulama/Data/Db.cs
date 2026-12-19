using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StajTakipUygulama.Data
{
    public static class Db
    {
        private static string BaglantiCumlesiGetir()
        {
            ConnectionStringSettings? ayar = ConfigurationManager.ConnectionStrings["StajTakipBaglanti"];
            if (ayar == null || string.IsNullOrWhiteSpace(ayar.ConnectionString))
            {
                throw new InvalidOperationException("App.config icinde StajTakipBaglanti bulunamadi.");
            }
            return ayar.ConnectionString;
        }

        private static SqlConnection BaglantiOlustur()
        {
            return new SqlConnection(BaglantiCumlesiGetir());
        }

        // Baglanti testi (7.1 iskelet dogrulamasi icin)
        public static bool BaglantiTestEt()
        {
            using var conn = BaglantiOlustur();
            conn.Open();
            return conn.State == ConnectionState.Open;
        }

        // Parametreli SELECT veya stored procedure icin DataTable dondurur
        public static DataTable TabloGetir(string sqlOrSp, CommandType tip, SqlParameter? parametre = null)
        {
            using var conn = BaglantiOlustur();
            using var cmd = new SqlCommand(sqlOrSp, conn);
            cmd.CommandType = tip;
            if (parametre != null)
            {
                cmd.Parameters.Add(parametre);
            }

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // sp_StajListele
        public static DataTable StajListele(string? durum)
        {
            var pDurum = new SqlParameter("@Durum", SqlDbType.NVarChar, 20);
            if (string.IsNullOrWhiteSpace(durum) || durum == "Tümü")
            {
                pDurum.Value = DBNull.Value;
            }
            else
            {
                pDurum.Value = durum;
            }
            return TabloGetir("sp_StajListele", CommandType.StoredProcedure, pDurum);
        }

        // sp_StajDurumGuncelle
        public static void StajDurumGuncelle(int stajId, string yeniDurum)
        {
            using var conn = BaglantiOlustur();
            using var cmd = new SqlCommand("sp_StajDurumGuncelle", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@StajID", SqlDbType.Int).Value = stajId;
            cmd.Parameters.Add("@YeniDurum", SqlDbType.NVarChar, 20).Value = yeniDurum;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // sp_StajBasvurusuOlustur (OUTPUT parametre ile yeni StajID doner)
        public static int StajBasvurusuOlustur(int ogrenciId, int firmaId, int danismanId, DateTime baslangic, DateTime bitis)
        {
            using var conn = BaglantiOlustur();
            using var cmd = new SqlCommand("sp_StajBasvurusuOlustur", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;
            cmd.Parameters.Add("@FirmaID", SqlDbType.Int).Value = firmaId;
            cmd.Parameters.Add("@DanismanID", SqlDbType.Int).Value = danismanId;
            cmd.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangic.Date;
            cmd.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitis.Date;

            var outParam = new SqlParameter("@YeniStajID", SqlDbType.Int);
            outParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outParam);

            conn.Open();
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(outParam.Value);
        }

        // ComboBox doldurma sorgulari
        public static DataTable OgrencileriGetir()
        {
            return TabloGetir(
                "SELECT OgrenciID, Ad + N' ' + Soyad + N' (' + RTRIM(OgrenciNo) + N')' AS GorunenAd FROM Ogrenciler ORDER BY Ad, Soyad",
                CommandType.Text);
        }

        public static DataTable AktifFirmalariGetir()
        {
            return TabloGetir(
                "SELECT FirmaID, FirmaAdi + N' - ' + Sehir + N' (Kontenjan: ' + CAST(Kontenjan AS NVARCHAR(10)) + N')' AS GorunenAd FROM Firmalar WHERE AktifMi = 1 ORDER BY FirmaAdi",
                CommandType.Text);
        }

        public static DataTable DanismanlariGetir()
        {
            return TabloGetir(
                "SELECT d.DanismanID, d.Ad + N' ' + d.Soyad + N' (' + b.BolumAdi + N')' AS GorunenAd FROM Danismanlar d INNER JOIN Bolumler b ON d.BolumID = b.BolumID ORDER BY d.Ad, d.Soyad",
                CommandType.Text);
        }

        // Secili ogrencinin staj gecmisi (fn_OgrenciStajGecmisi)
        public static DataTable OgrenciGecmisiGetir(int ogrenciId)
        {
            var p = new SqlParameter("@OgrenciID", SqlDbType.Int);
            p.Value = ogrenciId;
            return TabloGetir("SELECT * FROM dbo.fn_OgrenciStajGecmisi(@OgrenciID)", CommandType.Text, p);
        }

        // Rapor ve Log sekmesi sorgulari
        public static DataTable AktifStajlarViewGetir()
        {
            return TabloGetir("SELECT * FROM vw_AktifStajlar", CommandType.Text);
        }

        public static DataTable BolumRaporuGetir()
        {
            return TabloGetir(
                "SELECT b.BolumAdi, COUNT(s.StajID) AS ToplamStaj, COUNT(CASE WHEN s.Durum = N'Onaylandı' THEN 1 END) AS OnayliStaj FROM Bolumler b LEFT JOIN Ogrenciler o ON b.BolumID = o.BolumID LEFT JOIN Stajlar s ON o.OgrenciID = s.OgrenciID GROUP BY b.BolumAdi",
                CommandType.Text);
        }

        public static DataTable StajLogGetir()
        {
            return TabloGetir("SELECT TOP 50 * FROM StajLog ORDER BY LogID DESC", CommandType.Text);
        }

        public static DataTable BolumleriGetir()
        {
            return TabloGetir("SELECT BolumID, BolumAdi FROM Bolumler ORDER BY BolumAdi", CommandType.Text);
        }

        public static void OgrenciEkle(string ogrenciNo, string ad, string soyad, int bolumId)
        {
            using var conn = BaglantiOlustur();
            using var cmd = new SqlCommand(
                "INSERT INTO Ogrenciler (OgrenciNo, Ad, Soyad, BolumID) VALUES (@No, @Ad, @Soyad, @BolumID)", conn);
            cmd.Parameters.Add("@No", SqlDbType.Char, 10).Value = ogrenciNo;
            cmd.Parameters.Add("@Ad", SqlDbType.NVarChar, 50).Value = ad;
            cmd.Parameters.Add("@Soyad", SqlDbType.NVarChar, 50).Value = soyad;
            cmd.Parameters.Add("@BolumID", SqlDbType.Int).Value = bolumId;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static void FirmaEkle(string firmaAdi, string sehir, int kontenjan)
        {
            using var conn = BaglantiOlustur();
            using var cmd = new SqlCommand(
                "INSERT INTO Firmalar (FirmaAdi, Sehir, Kontenjan, AktifMi) VALUES (@Ad, @Sehir, @Kontenjan, 1)", conn);
            cmd.Parameters.Add("@Ad", SqlDbType.NVarChar, 100).Value = firmaAdi;
            cmd.Parameters.Add("@Sehir", SqlDbType.NVarChar, 50).Value = sehir;
            cmd.Parameters.Add("@Kontenjan", SqlDbType.Int).Value = kontenjan;

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
