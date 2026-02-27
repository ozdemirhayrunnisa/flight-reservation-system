using UcakRezervasyon.Managers;
using System;
using System.Data;
using System.Data.SqlClient;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Managers
{
    public class FiyatlandirmaManager
    {
        private DatabaseManager db = DatabaseManager.Instance;
        private UcusManager UcusManager = new UcusManager();

        public FiyatlandirmaSonucu FiyatHesapla(Ucus ucus, string koltukTipi, string kuponKodu = null)
        {
            FiyatlandirmaSonucu sonuc = new FiyatlandirmaSonucu();
            sonuc.TemelFiyat = ucus.TemelFiyat;

            int toplamKapasite = GetToplamKapasite(ucus.UcakID);
            decimal dolulukOrani = UcusManager.DolulukOrani(toplamKapasite, ucus.UcusID);

            if (dolulukOrani < 30)
            {
                sonuc.DolulukCarpani = 0.9m;
                sonuc.FiyatAciklamalari.Add($"Doluluk: %{dolulukOrani:F1} (Az dolu - %10 indirim)");
            }
            else if (dolulukOrani < 50)
            {
                sonuc.DolulukCarpani = 1.0m;
                sonuc.FiyatAciklamalari.Add($"Doluluk: %{dolulukOrani:F1} (Normal)");
            }
            else if (dolulukOrani < 70)
            {
                sonuc.DolulukCarpani = 1.15m;
                sonuc.FiyatAciklamalari.Add($"Doluluk: %{dolulukOrani:F1} (Orta - %15 artış)");
            }
            else if (dolulukOrani < 90)
            {
                sonuc.DolulukCarpani = 1.30m;
                sonuc.FiyatAciklamalari.Add($"Doluluk: %{dolulukOrani:F1} (Yüksek - %30 artış)");
            }
            else
            {
                sonuc.DolulukCarpani = 1.50m;
                sonuc.FiyatAciklamalari.Add($"Doluluk: %{dolulukOrani:F1} (Çok yüksek - %50 artış)");
            }

            TimeSpan kalanSure = ucus.KalkisTarihi.Date - DateTime.Now.Date;
            int kalanGun = kalanSure.Days;

            if (kalanGun <= 1)
            {
                sonuc.GunCarpani = 1.40m;
                sonuc.FiyatAciklamalari.Add($"Kalan Süre: {kalanGun} gün (Son dakika - %40 artış)");
            }
            else if (kalanGun <= 3)
            {
                sonuc.GunCarpani = 1.25m;
                sonuc.FiyatAciklamalari.Add($"Kalan Süre: {kalanGun} gün (%25 artış)");
            }
            else if (kalanGun <= 30)
            {
                sonuc.GunCarpani = 1.0m;
                sonuc.FiyatAciklamalari.Add($"Kalan Süre: {kalanGun} gün (Normal)");
            }
            else
            {
                sonuc.GunCarpani = 0.85m;
                sonuc.FiyatAciklamalari.Add($"Kalan Süre: {kalanGun} gün (Erken rezervasyon - %15 indirim)");
            }

            if (koltukTipi == "Business")
            {
                sonuc.KoltukTipiCarpani = 2.0m;
                sonuc.FiyatAciklamalari.Add("Koltuk: Business Sınıfı (2x fiyat)");
            }
            else
            {
                sonuc.KoltukTipiCarpani = 1.0m;
                sonuc.FiyatAciklamalari.Add("Koltuk: Ekonomi Sınıfı (Normal)");
            }

            int ay = ucus.KalkisTarihi.Month;
            if (ay >= 6 && ay <= 9)
            {
                sonuc.SezonCarpani = 1.20m;
                sonuc.FiyatAciklamalari.Add("Sezon: Yaz Sezonu (%20 artış)");
            }
            else if (ay == 12 || ay == 1)
            {
                sonuc.SezonCarpani = 1.15m;
                sonuc.FiyatAciklamalari.Add("Sezon: Kış Tatili (%15 artış)");
            }
            else
            {
                sonuc.SezonCarpani = 1.0m;
                sonuc.FiyatAciklamalari.Add("Sezon: Normal Dönem");
            }

            if (!string.IsNullOrEmpty(kuponKodu))
            {
                Kupon kupon = KuponGetir(kuponKodu);
                if (kupon != null && kupon.GecerliMi())
                {
                    sonuc.KuponIndirimYuzdesi = kupon.IndirimYuzdesi;
                    sonuc.FiyatAciklamalari.Add($"Kupon: {kuponKodu} (%{kupon.IndirimYuzdesi} indirim)");
                }
                else
                {
                    sonuc.FiyatAciklamalari.Add("Kupon: Geçersiz veya süresi dolmuş");
                }
            }

            decimal araFiyat = sonuc.TemelFiyat * sonuc.DolulukCarpani * sonuc.GunCarpani
                             * sonuc.KoltukTipiCarpani * sonuc.SezonCarpani;

            if (sonuc.KuponIndirimYuzdesi > 0)
            {
                decimal indirim = araFiyat * (sonuc.KuponIndirimYuzdesi / 100m);
                sonuc.ToplamFiyat = araFiyat - indirim;
                sonuc.FiyatAciklamalari.Add($"İndirim: -₺{indirim:N2}");
            }
            else
            {
                sonuc.ToplamFiyat = araFiyat;
            }

            sonuc.FiyatAciklamalari.Add("");
            sonuc.FiyatAciklamalari.Add($"---------------------------");
            sonuc.FiyatAciklamalari.Add($"TOPLAM FİYAT: ₺{sonuc.ToplamFiyat:N2}");
            sonuc.FiyatAciklamalari.Add($"---------------------------");

            decimal fark = sonuc.ToplamFiyat - sonuc.TemelFiyat;
            if (fark < 0)
                sonuc.FiyatAciklamalari.Add($"Temel fiyata göre ₺{Math.Abs(fark):N2} tasarruf!");
            else if (fark > 0)
                sonuc.FiyatAciklamalari.Add($"Temel fiyata göre ₺{fark:N2} artış");

            return sonuc;
        }

        private int GetToplamKapasite(int ucakID)
        {
            string query = "SELECT ToplamKoltukSayisi FROM Ucaklar WHERE UcakID = @UcakID";
            object result = db.ExecuteScalar(query, new SqlParameter[] {
                new SqlParameter("@UcakID", ucakID)
            });
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private Kupon KuponGetir(string kuponKodu)
        {
            try
            {
                string query = "SELECT * FROM Kuponlar WHERE KuponKodu = @KuponKodu";
                DataTable dt = db.ExecuteQuery(query, new SqlParameter[] {
                    new SqlParameter("@KuponKodu", kuponKodu)
                });

                if (dt.Rows.Count == 0) return null;

                DataRow row = dt.Rows[0];
                return new Kupon
                {
                    KuponID = Convert.ToInt32(row["KuponID"]),
                    KuponKodu = row["KuponKodu"].ToString(),
                    IndirimYuzdesi = Convert.ToDecimal(row["IndirimYuzdesi"]),
                    BaslangicTarihi = Convert.ToDateTime(row["BaslangicTarihi"]),
                    BitisTarihi = Convert.ToDateTime(row["BitisTarihi"]),
                    Aktif = Convert.ToBoolean(row["Aktif"])
                };
            }
            catch
            {
                return null;
            }
        }

        public System.Collections.Generic.List<Kupon> AktifKuponlariGetir()
        {
            string query = @"SELECT * FROM Kuponlar 
                           WHERE Aktif = 1 
                           AND GETDATE() BETWEEN BaslangicTarihi AND BitisTarihi
                           ORDER BY IndirimYuzdesi DESC";

            DataTable dt = db.ExecuteQuery(query);
            System.Collections.Generic.List<Kupon> kuponlar = new System.Collections.Generic.List<Kupon>();

            foreach (DataRow row in dt.Rows)
            {
                kuponlar.Add(new Kupon
                {
                    KuponID = Convert.ToInt32(row["KuponID"]),
                    KuponKodu = row["KuponKodu"].ToString(),
                    IndirimYuzdesi = Convert.ToDecimal(row["IndirimYuzdesi"]),
                    BaslangicTarihi = Convert.ToDateTime(row["BaslangicTarihi"]),
                    BitisTarihi = Convert.ToDateTime(row["BitisTarihi"]),
                    Aktif = Convert.ToBoolean(row["Aktif"])
                });
            }

            return kuponlar;
        }

        public decimal BasitFiyatHesapla(decimal temelFiyat, string koltukTipi)
        {
            decimal carpan = koltukTipi == "Business" ? 2.0m : 1.0m;
            return temelFiyat * carpan;
        }
    }
}