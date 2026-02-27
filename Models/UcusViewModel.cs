using System;
using System.ComponentModel;

namespace UcakRezervasyon.Models
{
    public class UcusViewModel
    {
        [Browsable(false)]
        public int UcusID { get; set; }

        [DisplayName("Uçuş No")]
        public string UcusNo { get; set; }

        [Browsable(false)]
        public int UcakID { get; set; }

        [DisplayName("Kalkış Yeri")]
        public string KalkisYeri { get; set; }

        [DisplayName("Varış Yeri")]
        public string VarisYeri { get; set; }

        [DisplayName("Tarih")]
        public DateTime KalkisTarihi { get; set; }

        [DisplayName("Kalkış Saati")]
        public TimeSpan KalkisSaati { get; set; }

        [DisplayName("Varış Saati")]
        public TimeSpan VarisSaati { get; set; }

        [DisplayName("Fiyat")]
        public decimal TemelFiyat { get; set; }

        [DisplayName("Boş Koltuk")]
        public int BosKoltukSayisi { get; set; }

        [DisplayName("Durum")]
        public string Durum { get; set; }
    }
}