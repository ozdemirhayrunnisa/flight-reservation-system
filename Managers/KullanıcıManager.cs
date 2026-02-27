using System;
using System.Data;
using System.Data.SqlClient;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Managers
{
    public class KullaniciManager
    {
        private DatabaseManager db = DatabaseManager.Instance;

        // Kullanıcı Adı ve Şifre kontrolü
        public Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            string query = @"SELECT * FROM Kullanicilar 
                            WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre";

            SqlParameter[] parameters = {
                new SqlParameter("@KullaniciAdi", kullaniciAdi),
                new SqlParameter("@Sifre", sifre)
            };

            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            string rol = row["Rol"].ToString();

            // Gelen role göre doğru nesneyi üretiyoruz (Factory mantığı)
            Kullanici kullanici;
            if (rol == "Admin")
            {
                kullanici = new Admin();
            }
            else
            {
                kullanici = new Musteri();
            }

            // Ortak alanları doldur
            kullanici.KullaniciID = Convert.ToInt32(row["KullaniciID"]);
            kullanici.KullaniciAdi = row["KullaniciAdi"].ToString();
            kullanici.Sifre = row["Sifre"].ToString();
            kullanici.Ad = row["Ad"].ToString();
            kullanici.Soyad = row["Soyad"].ToString();
            kullanici.Email = row["Email"].ToString();
            kullanici.TelefonNo = row["Telefon"] != DBNull.Value ? row["Telefon"].ToString() : "";
            kullanici.TcNo = row["TcNo"] != DBNull.Value ? row["TcNo"].ToString() : "";
            kullanici.OlusturmaTarihi = Convert.ToDateTime(row["KayitTarihi"]);

            return kullanici;
        }

        // Yeni müşteri kaydı
        public bool MusteriKaydet(Musteri musteri)
        {
            try
            {
                // Varsayılan rol 'Musteri' olarak atanır
                string query = @"INSERT INTO Kullanicilar 
                       (KullaniciAdi, Sifre, Ad, Soyad, Email, Telefon, TCNo, Rol, KayitTarihi)
                       VALUES (@KullaniciAdi, @Sifre, @Ad, @Soyad, @Email, @Telefon, @TCNo, 'Musteri', @KayitTarihi)";

                SqlParameter[] parameters = {
                    new SqlParameter("@KullaniciAdi", musteri.KullaniciAdi),
                    new SqlParameter("@Sifre", musteri.Sifre),
                    new SqlParameter("@Ad", musteri.Ad),
                    new SqlParameter("@Soyad", musteri.Soyad),
                    new SqlParameter("@Email", musteri.Email ?? ""),
                    new SqlParameter("@Telefon", musteri.TelefonNo ?? ""),
                    new SqlParameter("@TCNo", musteri.TcNo),
                    new SqlParameter("@KayitTarihi", DateTime.Now)
                };

                return db.ExecuteNonQuery(query, parameters) > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}