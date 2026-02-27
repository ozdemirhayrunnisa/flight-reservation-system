using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace UcakRezervasyon.Models
{
    #region Rezervasyon Sınıfı

    [Table("Rezervasyonlar")]
    public class Rezervasyon
    {
        [Key]
        public int RezervasyonID { get; set; }
        public string RezervasyonKodu { get; set; }
        public int UcusID { get; set; }
        public int KullaniciID { get; set; }
        public string KoltukNo { get; set; }
        public string YolcuAdSoyad { get; set; }
        public string YolcuTCNo { get; set; }
        public string KoltukTipi { get; set; }
        public decimal ToplamFiyat { get; set; }
        public DateTime RezervasyonTarihi { get; set; }
        public string Durum { get; set; }

        public virtual Ucus Ucus { get; set; }
        public virtual Kullanici Kullanici { get; set; }

        // Rezervasyon kodu oluşturma
        public static string RezervasyonKoduOlustur()
        {
            // Eski kod muhtemelen şuydu: "REZ" + DateTime.Now.ToString("yyyyMMddHHmmssfff"); (20 karakter)

            // YENİ KISA KOD (Örnek: REZ83921) - Toplam 8 Karakter
            Random rnd = new Random();
            return "REZ" + rnd.Next(10000, 99999).ToString();
        }

        //public override string ToString()
        //{
        //    return $"{RezervasyonKodu} | {YolcuAdSoyad} | Koltuk: {KoltukNo} | Fiyat: {ToplamFiyat:C2}";
        //}


    }

    public class RezervasyonConfiguration : EntityTypeConfiguration<Rezervasyon>
    {
        public RezervasyonConfiguration()
        {
            // 🔹 Foreign Key: Rezervasyon.UcusID -> Ucus.UcusID
            HasRequired(r => r.Ucus)
                .WithMany(u => u.Rezervasyonlar)
                .HasForeignKey(r => r.UcusID)
                .WillCascadeOnDelete(false);

            // 🔹 Foreign Key: Rezervasyon.KullaniciID -> Kullanici.KullaniciID
            HasRequired(r => r.Kullanici)
                .WithMany(k => k.Rezervasyonlar)
                .HasForeignKey(r => r.KullaniciID)
                .WillCascadeOnDelete(false);
        }
        #endregion
    }
}
