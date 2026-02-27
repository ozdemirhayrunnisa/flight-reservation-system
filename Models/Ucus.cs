using UcakRezervasyon.Managers;
using System;
using System.Collections.Generic;

namespace UcakRezervasyon.Models
{
    // Uçuş Sınıfı
    public class Ucus
    {
        public int UcusID { get; set; }
        public string UcusNo { get; set; }
        public int UcakID { get; set; }
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public DateTime KalkisTarihi { get; set; }
        public TimeSpan KalkisSaati { get; set; }
        public TimeSpan VarisSaati { get; set; }
        public decimal TemelFiyat { get; set; }
        public int BosKoltukSayisi { get; set; }
        public string Durum { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public virtual ICollection<Rezervasyon> Rezervasyonlar { get; set; }

        public Rezervasyon Rezervasyon
        {
            get => default;
            set
            {
            }
        }

        public Ucak Ucak
        {
            get => default;
            set
            {
            }
        }


        // Dinamik Fiyatlandırma
        public decimal HesaplaFiyat(string koltukTipi, decimal koltukCarpani)
        {
            int gunkalan = (int)(KalkisTarihi - DateTime.Now).TotalDays;
            decimal fiyat = TemelFiyat * koltukCarpani;

            // Doluluk Oranı Etkisi
            decimal dolulukorani = (decimal)(UcakID - BosKoltukSayisi) / UcakID;
            fiyat *= (1 + (dolulukorani * 0.3m)); // %30'a kadar artış

            // Zamana Göre Fiyatlandırma
            if (gunkalan < 3)
                fiyat *= 1.5m; // Son 3 gün %50 artış
            else if (gunkalan < 7)
                fiyat *= 1.2m; // Son 7 gün %20 artış
            else if (gunkalan > 30)
                fiyat *= 0.8m; // 30 gün sonra %20 indirim

            return Math.Round(fiyat, 2);
        }
    }
}
