using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Managers
{
    public class UcakManager
    {
        private DatabaseManager db = DatabaseManager.Instance;

        // Yeni uçak filoya ekleniyor
        public bool UcakEkle(Ucak ucak)
        {
            try
            {

                string checkQuery = "SELECT COUNT(*) FROM Ucaklar WHERE UcakKodu = @UcakKodu";

                SqlParameter[] checkParams = {
                    new SqlParameter("@UcakKodu", ucak.UcakKodu)
                };

                int mevcutSayi = Convert.ToInt32(db.ExecuteScalar(checkQuery, checkParams));

                // Eğer 0'dan büyükse, demek ki böyle bir uçak zaten var.
                if (mevcutSayi > 0)
                {
                    throw new Exception($"'{ucak.UcakKodu}' koduna sahip bir uçak zaten filoda mevcut!");
                }
                string query = @"INSERT INTO Ucaklar 
                               (UcakKodu, Model, ToplamKoltukSayisi, EkonomiKoltuk, BusinessKoltuk) 
                               VALUES 
                               (@UcakKodu, @Model, @ToplamKoltuk, @Ekonomi, @Business)";

                SqlParameter[] parameters = {
                    new SqlParameter("@UcakKodu", ucak.UcakKodu),
                    new SqlParameter("@Model", ucak.Model),
                    new SqlParameter("@ToplamKoltuk", ucak.ToplamKoltukSayisi),
                    new SqlParameter("@Ekonomi", ucak.EkonomiKoltuk),
                    new SqlParameter("@Business", ucak.BusinessKoltuk)
                };

                return db.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Uçak kaydedilirken hata oluştu: " + ex.Message);
            }
        }

        // Admin panelinde combobox doldurmak için kullanıyoruz
        public List<Ucak> TumUcaklariGetir()
        {
            List<Ucak> ucaklar = new List<Ucak>();
            try
            {
                string query = "SELECT * FROM Ucaklar ORDER BY UcakKodu";
                DataTable dt = db.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    ucaklar.Add(new Ucak
                    {
                        UcakID = Convert.ToInt32(row["UcakID"]),
                        UcakKodu = row["UcakKodu"].ToString(),
                        Model = row["Model"].ToString(),
                        ToplamKoltukSayisi = Convert.ToInt32(row["ToplamKoltukSayisi"]),
                        EkonomiKoltuk = Convert.ToInt32(row["EkonomiKoltuk"]),
                        BusinessKoltuk = Convert.ToInt32(row["BusinessKoltuk"])
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Uçaklar listelenirken hata: " + ex.Message);
            }
            return ucaklar;
        }
    }
}