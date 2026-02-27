using System;
using System.Collections.Generic;

namespace UcakRezervasyon.Models
{
    // Dinamik fiyat hesaplaması bittiğinde elimizde kalan sonuç paketi bu.
    // Kullanıcıya "Neden bu fiyat çıktı?" sorusunun cevabını burada tutuyoruz.
    public class FiyatlandirmaSonucu
    {
        public decimal TemelFiyat { get; set; }
        public decimal DolulukCarpani { get; set; } // Uçak doldukça fiyatı artıran çarpan
        public decimal GunCarpani { get; set; }     // Son güne kaldıkça bindirilen zam oranı
        public decimal KoltukTipiCarpani { get; set; } // Business mı Ekonomi mi?
        public decimal SezonCarpani { get; set; }      // Yaz sezonu vb. etkisi
        public decimal KuponIndirimYuzdesi { get; set; }
        public decimal ToplamFiyat { get; set; }
        public List<string> FiyatAciklamalari { get; set; }

        public FiyatlandirmaSonucu()
        {
            FiyatAciklamalari = new List<string>();

            // Başlangıçta kimseye zam veya indirim yapmıyoruz, her şey nötr (1.0) başlıyor.
            DolulukCarpani = 1.0m;
            GunCarpani = 1.0m;
            KoltukTipiCarpani = 1.0m;
            SezonCarpani = 1.0m;
            KuponIndirimYuzdesi = 0m;
        }

        public string GetAciklamalar()
        {
            return string.Join(Environment.NewLine, FiyatAciklamalari);
        }

        // Asıl hesaplama motoru burası. Tüm çarpanları birleştirip son fiyatı çıkarıyoruz.
        public void HesaplaToplamFiyat()
        {
            // Önce zamları/çarpanları uyguluyoruz
            decimal araFiyat = TemelFiyat * DolulukCarpani * GunCarpani * KoltukTipiCarpani * SezonCarpani;

            // Varsa kupon indirimini en son düşüyoruz
            if (KuponIndirimYuzdesi > 0)
            {
                decimal indirimMiktari = araFiyat * (KuponIndirimYuzdesi / 100m);
                ToplamFiyat = araFiyat - indirimMiktari;
            }
            else
            {
                ToplamFiyat = araFiyat;
            }
        }

        public override string ToString()
        {
            return $"Toplam Fiyat: {ToplamFiyat:C2} (Temel: {TemelFiyat:C2}, Çarpanlar: {DolulukCarpani:F2}×{GunCarpani:F2}×{KoltukTipiCarpani:F2}×{SezonCarpani:F2})";
        }

        // Fiyatın ilk haline göre ne kadar değiştiğini (zam mı geldi indirim mi oldu) yüzdesel gösterir.
        public decimal GetDegisimYuzdesi()
        {
            if (TemelFiyat == 0) return 0;

            decimal fark = ToplamFiyat - TemelFiyat;
            return (fark / TemelFiyat) * 100m;
        }
    }
}