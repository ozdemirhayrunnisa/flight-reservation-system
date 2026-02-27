using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.ComponentModel; // DisplayName için gerekli

namespace UcakRezervasyon.Models // veya ViewModels
{
    public class RezervasyonViewModel
    {
        
        [Browsable(false)]
        public int RezervasyonID { get; set; }

        [DisplayName("Rezervasyon Kodu")]
        public string RezervasyonKodu { get; set; }

        [DisplayName("Uçuş No")]
        public string UcusNo { get; set; }

        [DisplayName("Kalkış")]
        public string KalkisYeri { get; set; }

        [DisplayName("Varış")]
        public string VarisYeri { get; set; }

        [DisplayName("Hesap Sahibi (Kullanıcı)")]
        public string KullaniciAdi { get; set; }

        [DisplayName("Koltuk No")]
        public string KoltukNo { get; set; }

        [DisplayName("Yolcu Adı Soyadı")]
        public string YolcuAdSoyad { get; set; }

        [DisplayName("TC Kimlik No")]
        public string YolcuTCNo { get; set; }

        [DisplayName("Koltuk Tipi")]
        public string KoltukTipi { get; set; }

        [DisplayName("Toplam Fiyat")]
        public decimal ToplamFiyat { get; set; }

        [DisplayName("Rezervasyon Tarihi")]
        public DateTime RezervasyonTarihi { get; set; }

        [DisplayName("Durum")]
        public string Durum { get; set; }

    }
}