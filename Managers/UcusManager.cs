using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using UcakRezervasyon.Filters;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Managers
{
    public class UcusManager
    {
        private DatabaseManager db = DatabaseManager.Instance;

        // Müşteri ekranında yapılan detaylı arama
        public List<UcusViewModel> UcusAra(UcusAramaKriteri kriter)
        {
            try
            {
                // Tarih ve lokasyona göre filtreliyoruz
                string query = @"SELECT * FROM Ucuslar 
                               WHERE KalkisYeri = @KalkisYeri 
                               AND VarisYeri = @VarisYeri 
                               AND CAST(KalkisTarihi AS DATE) = @KalkisTarihi
                               AND Durum = 'Aktif'
                               AND BosKoltukSayisi > 0";

                SqlParameter[] parameters = {
                    new SqlParameter("@KalkisYeri", kriter.KalkisYeri),
                    new SqlParameter("@VarisYeri", kriter.VarisYeri),
                    new SqlParameter("@KalkisTarihi", kriter.KalkisTarihi.Date)
                };

                DataTable dt = db.ExecuteQuery(query, parameters);
                List<UcusViewModel> tumUcuslar = DataTableToViewModelList(dt);

                // Ekstra Saat Kontrolü: 
                // Eğer uçuş bugünse, saatinin geçip geçmediğini kontrol ediyoruz.
                List<UcusViewModel> uygunUcuslar = new List<UcusViewModel>();
                TimeSpan suankiSaat = DateTime.Now.TimeOfDay;
                DateTime bugun = DateTime.Today;

                foreach (var ucus in tumUcuslar)
                {
                    if (kriter.KalkisTarihi.Date == bugun)
                    {
                        if (ucus.KalkisSaati > suankiSaat) uygunUcuslar.Add(ucus);
                    }
                    else
                    {
                        uygunUcuslar.Add(ucus);
                    }
                }
                return uygunUcuslar;
            }
            catch (Exception ex)
            {
                throw new Exception("Uçuş arama hatası: " + ex.Message);
            }
        }

        public List <UcusViewModel> TumUcuslariGetir()
        {
            string query = "SELECT * FROM Ucuslar ORDER BY KalkisTarihi DESC, KalkisSaati";
            DataTable dt = db.ExecuteQuery(query);
            return DataTableToViewModelList(dt);
        }

        // Uçuşu eklerken koltukları da otomatik oluşturuyoruz (Transaction ile)
        public bool UcusEkle(Ucus ucus)
        {
            SqlConnection conn = db.GetConnection();
            SqlTransaction transaction = null;

            try
            {
                conn.Open();
                transaction = conn.BeginTransaction();

                // 1. Uçağın koltuk sayılarını çek (Kaç Business, Kaç Ekonomi?)
                string ucakQuery = "SELECT BusinessKoltuk, EkonomiKoltuk FROM Ucaklar WHERE UcakID = @UcakID";
                SqlCommand cmdUcak = new SqlCommand(ucakQuery, conn, transaction);
                cmdUcak.Parameters.AddWithValue("@UcakID", ucus.UcakID);

                SqlDataReader reader = cmdUcak.ExecuteReader();
                if (!reader.Read()) throw new Exception("Seçilen uçak bulunamadı!");

                int businessSayisi = Convert.ToInt32(reader["BusinessKoltuk"]);
                int ekonomiSayisi = Convert.ToInt32(reader["EkonomiKoltuk"]);
                reader.Close();

                // 2. Uçuşu Kaydet
                string ucusInsert = @"INSERT INTO Ucuslar 
                                    (UcusNo, UcakID, KalkisYeri, VarisYeri, KalkisTarihi, KalkisSaati, VarisSaati, TemelFiyat, BosKoltukSayisi, Durum) 
                                    VALUES 
                                    (@UcusNo, @UcakID, @KalkisYeri, @VarisYeri, @KalkisTarihi, @KalkisSaati, @VarisSaati, @TemelFiyat, @BosKoltukSayisi, 'Aktif');
                                    SELECT SCOPE_IDENTITY();"; // Eklenen ID'yi geri al

                SqlCommand cmdInsert = new SqlCommand(ucusInsert, conn, transaction);
                cmdInsert.Parameters.AddWithValue("@UcusNo", ucus.UcusNo);
                cmdInsert.Parameters.AddWithValue("@UcakID", ucus.UcakID);
                cmdInsert.Parameters.AddWithValue("@KalkisYeri", ucus.KalkisYeri);
                cmdInsert.Parameters.AddWithValue("@VarisYeri", ucus.VarisYeri);
                cmdInsert.Parameters.AddWithValue("@KalkisTarihi", ucus.KalkisTarihi);
                cmdInsert.Parameters.AddWithValue("@KalkisSaati", ucus.KalkisSaati);
                cmdInsert.Parameters.AddWithValue("@VarisSaati", ucus.VarisSaati);
                cmdInsert.Parameters.AddWithValue("@TemelFiyat", ucus.TemelFiyat);
                cmdInsert.Parameters.AddWithValue("@BosKoltukSayisi", businessSayisi + ekonomiSayisi);

                int yeniUcusID = Convert.ToInt32(cmdInsert.ExecuteScalar());

                // 3. Koltukları tek tek veritabanına ekle
                KoltuklariOlustur(yeniUcusID, businessSayisi, ekonomiSayisi, conn, transaction);

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                throw new Exception("Uçuş eklenirken hata: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        
        private void KoltuklariOlustur(int ucusID, int businessSayisi, int ekonomiSayisi, SqlConnection conn, SqlTransaction trans)
        {
            int suankiSiraNo = 1; 
            char[] harfler = { 'A', 'B', 'C', 'D', 'E', 'F' };

      
          
            int yerlestirilenBusiness = 0;

            while (yerlestirilenBusiness < businessSayisi)
            {
                for (int i = 0; i < 4; i++)
                {
               
                    if (yerlestirilenBusiness >= businessSayisi) break;

                    string harf = harfler[i].ToString();
                    string koltukNo = $"{suankiSiraNo}{harf}"; 

                    TekKoltukEkle(ucusID, koltukNo, "Business", conn, trans);

                    yerlestirilenBusiness++;
                }

                suankiSiraNo++;
            }

   
            int yerlestirilenEkonomi = 0;

            while (yerlestirilenEkonomi < ekonomiSayisi)
            {
              
                for (int i = 0; i < 6; i++)
                {
                    if (yerlestirilenEkonomi >= ekonomiSayisi) break;

                    string harf = harfler[i].ToString();
                    string koltukNo = $"{suankiSiraNo}{harf}"; 

                    TekKoltukEkle(ucusID, koltukNo, "Ekonomi", conn, trans);

                    yerlestirilenEkonomi++;
                }
              
                suankiSiraNo++;
            }
        }

        private void TekKoltukEkle(int ucusID, string no, string tip, SqlConnection conn, SqlTransaction trans)
        {
            string query = "INSERT INTO Koltuklar (UcusID, KoltukNo, KoltukTipi, Durum) VALUES (@UcusID, @No, @Tip, 'Bos')";
            SqlCommand cmd = new SqlCommand(query, conn, trans);
            cmd.Parameters.AddWithValue("@UcusID", ucusID);
            cmd.Parameters.AddWithValue("@No", no);
            cmd.Parameters.AddWithValue("@Tip", tip);
            cmd.ExecuteNonQuery();
        }

        // --- Dönüştürücü Metodlar ---
        private List<Ucus> DataTableToUcusList(DataTable dt)
        {
            List<Ucus> liste = new List<Ucus>();
            foreach (DataRow row in dt.Rows)
            {
                liste.Add(new Ucus
                {
                    UcusID = Convert.ToInt32(row["UcusID"]),
                    UcusNo = row["UcusNo"].ToString(),
                    UcakID = Convert.ToInt32(row["UcakID"]),
                    KalkisYeri = row["KalkisYeri"].ToString(),
                    VarisYeri = row["VarisYeri"].ToString(),
                    KalkisTarihi = Convert.ToDateTime(row["KalkisTarihi"]),
                    KalkisSaati = (TimeSpan)row["KalkisSaati"],
                    VarisSaati = (TimeSpan)row["VarisSaati"],
                    TemelFiyat = Convert.ToDecimal(row["TemelFiyat"]),
                    BosKoltukSayisi = Convert.ToInt32(row["BosKoltukSayisi"]),
                    Durum = row["Durum"].ToString()
                });
            }
            return liste;
        }

        private List<UcusViewModel> DataTableToViewModelList(DataTable dt)
        {
            List<UcusViewModel> liste = new List<UcusViewModel>();
            foreach (DataRow row in dt.Rows)
            {
                liste.Add(new UcusViewModel
                {
                    UcusID = Convert.ToInt32(row["UcusID"]),
                    UcusNo = row["UcusNo"].ToString(),
                    UcakID = Convert.ToInt32(row["UcakID"]),
                    KalkisYeri = row["KalkisYeri"].ToString(),
                    VarisYeri = row["VarisYeri"].ToString(),
                    KalkisTarihi = Convert.ToDateTime(row["KalkisTarihi"]),
                    KalkisSaati = (TimeSpan)row["KalkisSaati"],
                    VarisSaati = (TimeSpan)row["VarisSaati"],
                    TemelFiyat = Convert.ToDecimal(row["TemelFiyat"]),
                    BosKoltukSayisi = Convert.ToInt32(row["BosKoltukSayisi"]),
                    Durum = row["Durum"].ToString()
                });
            }
            return liste;
        }

        // Doluluk oranını yüzdesel olarak hesaplar (Fiyatlandırma için lazım)
        public decimal DolulukOrani(int toplamKapasite, int ucusID)
        {
            if (toplamKapasite == 0) return 0;

            try
            {
                string query = @"SELECT COUNT(*) FROM Rezervasyonlar 
                          WHERE UcusID = @UcusID AND Durum = 'Aktif'";

                SqlParameter[] parameters = {
                    new SqlParameter("@UcusID", ucusID)
                };

                object result = db.ExecuteScalar(query, parameters);
                int doluKoltuk = result != null ? Convert.ToInt32(result) : 0;

                decimal oran = ((decimal)doluKoltuk / toplamKapasite) * 100;
                return Math.Round(oran, 2);
            }
            catch
            {
                return 0;
            }
        }
    }
}