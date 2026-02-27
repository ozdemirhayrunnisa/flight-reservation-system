using System;
using System.Collections.Generic;

namespace UcakRezervasyon.Models
{
 
    /// Müşteri sınıfı - Kullanici sınıfından türetilmiş (Inheritance)
    /// Ad ve Soyad bilgileri Kullanici base class'ından kalıtım yoluyla alınır

    public class Musteri : Kullanici
    {
        // Müşteriye özel özellikler
        public List<Rezervasyon> Rezervasyonlar { get; set; }

        /// Constructor - Rezervasyon listesi başlatılır

        public Musteri()
        {
            Rezervasyonlar = new List<Rezervasyon>();
        }

        /// Polymorphism - Override edilen method
        /// Base class'tan gelen abstract/virtual metodu implement eder
   
        public override void KullaniciIslemleri()
        {
            Console.WriteLine("\n=== MÜŞTERİ İŞLEMLERİ ===");
            Console.WriteLine("1. Uçuş Ara");
            Console.WriteLine("2. Rezervasyon Yap");
            Console.WriteLine("3. Rezervasyonlarım");
            Console.WriteLine("4. Rezervasyon İptal Et");
            Console.WriteLine("5. Profil Bilgilerim");
            Console.WriteLine("0. Çıkış");
        }

  
        /// Müşterinin tam adını döndürür (Base class'tan gelen Ad ve Soyad kullanılarak)
   
        public string GetTamAd()
        {
            return $"{Ad} {Soyad}";
        }

       
        /// Müşteri bilgilerini görüntüler
 
        public void BilgileriGoster()
        {
            Console.WriteLine($"\n--- Müşteri Bilgileri ---");
            Console.WriteLine($"Ad Soyad: {GetTamAd()}");
            Console.WriteLine($"TC No: {TcNo}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Telefon: {TelefonNo}");
            Console.WriteLine($"Toplam Rezervasyon: {Rezervasyonlar.Count}");
        }

        
        /// Yeni rezervasyon ekler
      
        public void RezervasyonEkle(Rezervasyon rezervasyon)
        {
            if (rezervasyon != null)
            {
                Rezervasyonlar.Add(rezervasyon);
                Console.WriteLine("Rezervasyon başarıyla eklendi.");
            }
        }


        /// Rezervasyon iptal eder
 
        public bool RezervasyonIptal(int rezervasyonId)
        {
            var rezervasyon = Rezervasyonlar.Find(r => r.RezervasyonID == rezervasyonId);
            if (rezervasyon != null)
            {
                rezervasyon.Durum = "İptal Edildi";
                Console.WriteLine("Rezervasyon iptal edildi.");
                return true;
            }
            Console.WriteLine("Rezervasyon bulunamadı.");
            return false;
        }

        /// Müşterinin aktif rezervasyonlarını listeler
        
        public void RezervasyonlariListele()
        {
            Console.WriteLine($"\n=== {GetTamAd()} - Rezervasyonlar ===");

            if (Rezervasyonlar.Count == 0)
            {
                Console.WriteLine("Henüz rezervasyonunuz bulunmamaktadır.");
                return;
            }

            foreach (var rez in Rezervasyonlar)
            {
                Console.WriteLine($"\n--- Rezervasyon Detayı ---");
                Console.WriteLine($"Rezervasyon ID: {rez.RezervasyonID}");
                Console.WriteLine($"Rezervasyon Kodu: {rez.RezervasyonKodu}");

                // Ucus navigation property üzerinden uçuş bilgilerine erişim
                if (rez.Ucus != null)
                {
                    Console.WriteLine($"Uçuş No: {rez.Ucus.UcusNo}");
                    Console.WriteLine($"Kalkış: {rez.Ucus.KalkisYeri} → Varış: {rez.Ucus.VarisYeri}");
                    Console.WriteLine($"Tarih: {rez.Ucus.KalkisTarihi:dd.MM.yyyy HH:mm}");
                }

                Console.WriteLine($"Koltuk No: {rez.KoltukNo}");
                Console.WriteLine($"Koltuk Tipi: {rez.KoltukTipi}");
                Console.WriteLine($"Toplam Fiyat: {rez.ToplamFiyat:C2}");
                Console.WriteLine($"Rezervasyon Tarihi: {rez.RezervasyonTarihi:dd.MM.yyyy}");
                Console.WriteLine($"Durum: {rez.Durum}");
            }
        }
    }
}