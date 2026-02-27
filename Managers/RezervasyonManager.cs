using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Managers
{
    // Rezervasyon ile ilgili tüm işlemleri burada yönetiyoruz
    public class RezervasyonManager
    {
        private DatabaseManager db = DatabaseManager.Instance;

        // Yeni rezervasyon oluşturma işlemi
        // Transaction kullandım çünkü bir hata olursa koltuk dolu kalmasın, her şeyi geri alabilelim.
        public bool RezervasyonOlustur(Rezervasyon rezervasyon)
        {
            SqlConnection conn = db.GetConnection();
            SqlTransaction transaction = null;

            try
            {
                conn.Open();
                transaction = conn.BeginTransaction(); // İşlemi başlatıyoruz

                // Önce koltuk gerçekten boş mu diye bir daha bakıyoruz.
                // Arayüzde boş görünse bile o an başkası kapmış olabilir.
                string kontrolQuery = @"SELECT Durum FROM Koltuklar 
                                     WHERE UcusID = @UcusID AND KoltukNo = @KoltukNo";
                SqlCommand kontrolCmd = new SqlCommand(kontrolQuery, conn, transaction);
                kontrolCmd.Parameters.AddWithValue("@UcusID", rezervasyon.UcusID);
                kontrolCmd.Parameters.AddWithValue("@KoltukNo", rezervasyon.KoltukNo);

                object durumObj = kontrolCmd.ExecuteScalar();

                // Eğer koltuk doluysa işlemi burada kesiyoruz
                if (durumObj == null || durumObj.ToString() != "Bos")
                {
                    transaction.Rollback();
                    throw new Exception("Seçilen koltuk maalesef müsait değil!");
                }

                // Sorun yoksa rezervasyonu tabloya ekle
                string rezervasyonQuery = @"INSERT INTO Rezervasyonlar 
                    (RezervasyonKodu, UcusID, KullaniciID, KoltukNo, KoltukTipi, 
                     ToplamFiyat, RezervasyonTarihi, Durum, YolcuTCNo, YolcuAdSoyad)
                    VALUES (@RezervasyonKodu, @UcusID, @KullaniciID, @KoltukNo, 
                            @KoltukTipi, @ToplamFiyat, @RezervasyonTarihi, 'Aktif', @YolcuTCNo, @YolcuAdSoyad)";

                SqlCommand cmd1 = new SqlCommand(rezervasyonQuery, conn, transaction);
                cmd1.Parameters.AddWithValue("@RezervasyonKodu", rezervasyon.RezervasyonKodu);
                cmd1.Parameters.AddWithValue("@UcusID", rezervasyon.UcusID);
                cmd1.Parameters.AddWithValue("@KullaniciID", rezervasyon.KullaniciID);
                cmd1.Parameters.AddWithValue("@KoltukNo", rezervasyon.KoltukNo);
                cmd1.Parameters.AddWithValue("@KoltukTipi", rezervasyon.KoltukTipi);
                cmd1.Parameters.AddWithValue("@ToplamFiyat", rezervasyon.ToplamFiyat);
                cmd1.Parameters.AddWithValue("@YolcuTCNo", rezervasyon.YolcuTCNo);
                cmd1.Parameters.AddWithValue("@YolcuAdSoyad", rezervasyon.YolcuAdSoyad);
                cmd1.Parameters.AddWithValue("@RezervasyonTarihi", rezervasyon.RezervasyonTarihi);
                cmd1.ExecuteNonQuery();

                // Rezervasyon tamam, şimdi koltuğu 'Dolu' yapalım
                string koltukQuery = @"UPDATE Koltuklar 
                    SET Durum = 'Dolu' 
                    WHERE UcusID = @UcusID AND KoltukNo = @KoltukNo";

                SqlCommand cmd2 = new SqlCommand(koltukQuery, conn, transaction);
                cmd2.Parameters.AddWithValue("@UcusID", rezervasyon.UcusID);
                cmd2.Parameters.AddWithValue("@KoltukNo", rezervasyon.KoltukNo);
                cmd2.ExecuteNonQuery();

                // Son olarak uçaktaki boş koltuk sayısını düşüyoruz
                string ucusQuery = @"UPDATE Ucuslar 
                    SET BosKoltukSayisi = BosKoltukSayisi - 1 
                    WHERE UcusID = @UcusID";

                SqlCommand cmd3 = new SqlCommand(ucusQuery, conn, transaction);
                cmd3.Parameters.AddWithValue("@UcusID", rezervasyon.UcusID);
                cmd3.ExecuteNonQuery();

                // Her şey yolunda gittiyse onayla
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Bir hata çıktıysa yapılan tüm değişiklikleri geri al (Rollback)
                transaction?.Rollback();
                throw new Exception("Rezervasyon sırasında hata oluştu: " + ex.Message);
            }
            finally
            {
                conn?.Close();
            }
        }

        // Kullanıcının geçmiş rezervasyonlarını listeler
        public List<RezervasyonViewModel> KullaniciRezervasyonlari(int kullaniciID)
        {
            try
            {
      
                string query = @"
                SELECT 
                    r.RezervasyonID, r.RezervasyonKodu, r.UcusID, r.KullaniciID, 
                    r.KoltukNo, r.KoltukTipi, r.ToplamFiyat, r.RezervasyonTarihi, 
                    r.Durum, r.YolcuAdSoyad, r.YolcuTCNo,
                    u.UcusNo,
                    u.KalkisYeri,
                    u.VarisYeri,  
                    k.KullaniciAdi    
                FROM Rezervasyonlar r
                INNER JOIN Ucuslar u ON r.UcusID = u.UcusID
                INNER JOIN Kullanicilar k ON r.KullaniciID = k.KullaniciID
                WHERE r.KullaniciID = @KullaniciID
                ORDER BY r.RezervasyonTarihi DESC";

                SqlParameter[] parameters = {
                    new SqlParameter("@KullaniciID", kullaniciID)
                };

                DataTable dt = db.ExecuteQuery(query, parameters);

         
                return DataTableToViewModelList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Listeleme hatası: " + ex.Message);
            }
        }

        // Rezervasyon iptal işlemi
        public bool RezervasyonIptalEt(string rezervasyonID)
        {
            SqlConnection conn = db.GetConnection();
            SqlTransaction transaction = null;

            try
            {
                if (conn.State != ConnectionState.Open) conn.Open();
                transaction = conn.BeginTransaction();

                int ucusID = 0;
                string koltukNo = "";

  
                string getRezQuery = @"SELECT UcusID, KoltukNo FROM Rezervasyonlar 
                             WHERE RezervasyonID = @RezervasyonID AND Durum = 'Aktif'";

                using (SqlCommand cmdGet = new SqlCommand(getRezQuery, conn, transaction))
                {
                    cmdGet.Parameters.AddWithValue("@RezervasyonID", rezervasyonID);
                    using (SqlDataReader reader = cmdGet.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ucusID = Convert.ToInt32(reader["UcusID"]);
                            koltukNo = reader["KoltukNo"].ToString();
                        }
                        else
                        {
                            // Kayıt bulunamadıysa reader'ı kapatıp işlemi durdur
                            reader.Close();
                            transaction.Rollback();
                            return false;
                        }
                    } // Reader burada otomatik kapanır
                }

                //Durumu 'Iptal'e çek
                string updateRezQuery = "UPDATE Rezervasyonlar SET Durum = 'Iptal' WHERE RezervasyonID = @RezervasyonID";
                using (SqlCommand cmd1 = new SqlCommand(updateRezQuery, conn, transaction))
                {
                    cmd1.Parameters.AddWithValue("@RezervasyonID", rezervasyonID);
                    cmd1.ExecuteNonQuery();
                }

                //Koltuğu boşa çıkar
                string updateKoltukQuery = "UPDATE Koltuklar SET Durum = 'Bos' WHERE UcusID = @UcusID AND KoltukNo = @KoltukNo";
                using (SqlCommand cmd2 = new SqlCommand(updateKoltukQuery, conn, transaction))
                {
                    cmd2.Parameters.AddWithValue("@UcusID", ucusID);
                    cmd2.Parameters.AddWithValue("@KoltukNo", koltukNo);
                    cmd2.ExecuteNonQuery();
                }

                //Boş koltuk sayısını artır
                string updateUcusQuery = "UPDATE Ucuslar SET BosKoltukSayisi = BosKoltukSayisi + 1 WHERE UcusID = @UcusID";
                using (SqlCommand cmd3 = new SqlCommand(updateUcusQuery, conn, transaction))
                {
                    cmd3.Parameters.AddWithValue("@UcusID", ucusID);
                    cmd3.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Eğer transaction canlıysa geri al
                if (transaction != null && transaction.Connection != null)
                {
                    transaction.Rollback();
                }
                throw new Exception("İptal işlemi sırasında teknik hata: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // Rezervasyon koduna göre detay getirme
        public Rezervasyon RezervasyonGetir(string rezervasyonKodu)
        {
            try
            {
                string query = @"SELECT * FROM Rezervasyonlar WHERE RezervasyonKodu = @RezervasyonKodu";

                SqlParameter[] parameters = {
                    new SqlParameter("@RezervasyonKodu", rezervasyonKodu)
                };

                DataTable dt = db.ExecuteQuery(query, parameters);

                if (dt.Rows.Count == 0)
                    return null;

                List<Rezervasyon> liste = DataTableToRezervasyonList(dt);
                return liste[0];
            }
            catch
            {
                return null;
            }
        }

        // Admin paneli için tüm kayıtları getiriyoruz.
        // Admin paneli için tüm kayıtları getiriyoruz.
        public List<RezervasyonViewModel> TumRezervasyonlariGetir()
        {
            try
            {
                string query = @"
            SELECT 
                r.*, 
                u.UcusNo, 
                u.KalkisYeri, 
                u.VarisYeri,  
                k.KullaniciAdi 
            FROM Rezervasyonlar r
            INNER JOIN Ucuslar u ON r.UcusID = u.UcusID
            INNER JOIN Kullanicilar k ON r.KullaniciID = k.KullaniciID
            ORDER BY r.RezervasyonTarihi DESC";

                DataTable dt = db.ExecuteQuery(query);

                return DataTableToViewModelList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Rezervasyonlar yüklenirken hata oldu: " + ex.Message);
            }
        }

        // Veritabanından gelen veriyi ViewModel'e çeviren yardımcı metot
        private List<RezervasyonViewModel> DataTableToViewModelList(DataTable dt)
        {
            List<RezervasyonViewModel> list = new List<RezervasyonViewModel>();

            foreach (DataRow row in dt.Rows)
            {
                var model = new RezervasyonViewModel
                {
                    RezervasyonID = Convert.ToInt32(row["RezervasyonID"]),
                    RezervasyonKodu = row["RezervasyonKodu"].ToString(),

                    // Eğer sorguda UcusNo varsa al, yoksa boş geç
                    UcusNo = dt.Columns.Contains("UcusNo") ? row["UcusNo"].ToString() : "",
                    KalkisYeri = dt.Columns.Contains("KalkisYeri") ? row["KalkisYeri"].ToString() : "",
                    VarisYeri = dt.Columns.Contains("VarisYeri") ? row["VarisYeri"].ToString() : "",
                    KullaniciAdi = dt.Columns.Contains("KullaniciAdi") ? row["KullaniciAdi"].ToString() : "",

                    KoltukNo = row["KoltukNo"].ToString(),
                    YolcuAdSoyad = row["YolcuAdSoyad"] != DBNull.Value ? row["YolcuAdSoyad"].ToString() : "",
                    YolcuTCNo = row["YolcuTCNo"] != DBNull.Value ? row["YolcuTCNo"].ToString() : "",
                    KoltukTipi = row["KoltukTipi"].ToString(),
                    ToplamFiyat = Convert.ToDecimal(row["ToplamFiyat"]),
                    RezervasyonTarihi = Convert.ToDateTime(row["RezervasyonTarihi"]),
                    Durum = row["Durum"].ToString()
                };

                list.Add(model);
            }
            return list;
        }

        // Bu da normal entity listesine çeviren metot
        private List<Rezervasyon> DataTableToRezervasyonList(DataTable dt)
        {
            List<Rezervasyon> list = new List<Rezervasyon>();

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Rezervasyon
                {
                    RezervasyonID = Convert.ToInt32(row["RezervasyonID"]),
                    RezervasyonKodu = row["RezervasyonKodu"].ToString(),
                    UcusID = Convert.ToInt32(row["UcusID"]),
                    KullaniciID = Convert.ToInt32(row["KullaniciID"]),
                    KoltukNo = row["KoltukNo"].ToString(),

                    YolcuAdSoyad = row["YolcuAdSoyad"] != DBNull.Value ? row["YolcuAdSoyad"].ToString() : "",
                    YolcuTCNo = row["YolcuTCNo"] != DBNull.Value ? row["YolcuTCNo"].ToString() : "",
                    KoltukTipi = row["KoltukTipi"].ToString(),
                    ToplamFiyat = Convert.ToDecimal(row["ToplamFiyat"]),
                    RezervasyonTarihi = Convert.ToDateTime(row["RezervasyonTarihi"]),
                    Durum = row["Durum"].ToString()
                });
            }
            return list;
        }
    }
}