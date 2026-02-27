using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Managers
{
    public class KoltukManager
    {
        private DatabaseManager db = DatabaseManager.Instance;

        public List<Koltuk> UcusKoltuklariniGetir(int ucusID)
        {
            try
            {
                // Hem BOŞ hem DOLU koltukları getiriyoruz ki arayüzde hepsini çizebilelim.
                // Sıralama Önemli: Ekranda düzgün dursun diye önce Business, sonra Ekonomi.
                string query = @"SELECT * FROM Koltuklar 
                               WHERE UcusID = @UcusID 
                               ORDER BY 
                               CASE WHEN KoltukTipi = 'Business' THEN 1 ELSE 2 END, 
                               KoltukNo";

                SqlParameter[] parameters = {
                    new SqlParameter("@UcusID", ucusID)
                };

                DataTable dt = db.ExecuteQuery(query, parameters);
                return DataTableToKoltukList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Koltuklar listelenirken hata: " + ex.Message);
            }
        }

        public bool KoltukDurumGuncelle(int ucusID, string koltukNo, string durum)
        {
            try
            {
                string query = @"UPDATE Koltuklar 
                               SET Durum = @Durum 
                               WHERE UcusID = @UcusID AND KoltukNo = @KoltukNo";

                SqlParameter[] parameters = {
                    new SqlParameter("@Durum", durum),
                    new SqlParameter("@UcusID", ucusID),
                    new SqlParameter("@KoltukNo", koltukNo)
                };

                return db.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Koltuk durumu güncellenemedi: " + ex.Message);
            }
        }

        public Koltuk KoltukGetir(int ucusID, string koltukNo)
        {
            string query = @"SELECT * FROM Koltuklar 
                           WHERE UcusID = @UcusID AND KoltukNo = @KoltukNo";

            SqlParameter[] parameters = {
                new SqlParameter("@UcusID", ucusID),
                new SqlParameter("@KoltukNo", koltukNo)
            };

            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
                return null;

            return DataRowToKoltuk(dt.Rows[0]);
        }

        // DataTable'dan gelen satırları nesneye çeviren yardımcılar
        private List<Koltuk> DataTableToKoltukList(DataTable dt)
        {
            List<Koltuk> koltuklar = new List<Koltuk>();
            foreach (DataRow row in dt.Rows)
            {
                koltuklar.Add(DataRowToKoltuk(row));
            }
            return koltuklar;
        }

        private Koltuk DataRowToKoltuk(DataRow row)
        {
            return new Koltuk
            {
                KoltukID = Convert.ToInt32(row["KoltukID"]),
                UcusID = Convert.ToInt32(row["UcusID"]),
                KoltukNo = row["KoltukNo"].ToString(),
                KoltukTipi = row["KoltukTipi"].ToString(),
                Durum = row["Durum"].ToString()
            };
        }
    }
}