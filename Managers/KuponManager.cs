using System;
using System.Data;
using System.Data.SqlClient;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Managers
{
    public class KuponManager
    {
        private DatabaseManager db = DatabaseManager.Instance;

        // Admin panelinden yeni kupon tanımlarken bunu kullanıyoruz
        public bool KuponEkle(Kupon kupon)
        {
            try
            {
                string query = @"INSERT INTO Kuponlar 
                                (KuponKodu, IndirimYuzdesi, BaslangicTarihi, BitisTarihi, Aktif) 
                                VALUES 
                                (@KuponKodu, @IndirimYuzdesi, @BaslangicTarihi, @BitisTarihi, @Aktif)";

                SqlParameter[] parameters = {
                    new SqlParameter("@KuponKodu", kupon.KuponKodu),
                    new SqlParameter("@IndirimYuzdesi", kupon.IndirimYuzdesi),
                    new SqlParameter("@BaslangicTarihi", kupon.BaslangicTarihi.Date),
                    new SqlParameter("@BitisTarihi", kupon.BitisTarihi.Date),
                    new SqlParameter("@Aktif", kupon.Aktif)
                };

                return db.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                // Aynı kupon kodundan varsa SQL hata verecektir
                throw new Exception("Kupon eklenirken hata: " + ex.Message);
            }
        }

        // Ödeme ekranında kullanıcı kodu girdiğinde çalışır
        public Kupon KuponGetir(string kuponKodu)
        {
            try
            {
                // Sadece AKTİF olan kuponları sorguluyoruz, pasifleri görmezden gel.
                string query = "SELECT * FROM Kuponlar WHERE KuponKodu = @KuponKodu AND Aktif = 1";

                SqlParameter[] parameters = {
                    new SqlParameter("@KuponKodu", kuponKodu)
                };

                DataTable dt = db.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    return new Kupon
                    {
                        KuponID = Convert.ToInt32(row["KuponID"]),
                        KuponKodu = row["KuponKodu"].ToString(),
                        IndirimYuzdesi = Convert.ToDecimal(row["IndirimYuzdesi"]),
                        BaslangicTarihi = Convert.ToDateTime(row["BaslangicTarihi"]),
                        BitisTarihi = Convert.ToDateTime(row["BitisTarihi"]),
                        Aktif = row["Aktif"] != DBNull.Value && Convert.ToBoolean(row["Aktif"])
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Kupon sorgulanırken hata: " + ex.Message);
            }
        }
    }
}