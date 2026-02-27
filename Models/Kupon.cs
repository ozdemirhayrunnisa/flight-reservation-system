using System;

namespace UcakRezervasyon.Models
{
    public class Kupon
    {
        public int KuponID { get; set; }
        public string KuponKodu { get; set; } 
        public decimal IndirimYuzdesi { get; set; } 
        public DateTime BaslangicTarihi { get; set; } 
        public DateTime BitisTarihi { get; set; } 
        public bool Aktif { get; set; }

        // Kupon aktif mi?
        // Başlangıç tarihi geçti mi?
        // Bitiş tarihi henüz gelmedi mi?
        public bool GecerliMi()
        {
            DateTime bugun = DateTime.Now.Date;
            return Aktif && bugun >= BaslangicTarihi && bugun <= BitisTarihi;
        }
        public override string ToString()
        {
            return $"{KuponKodu} (%{IndirimYuzdesi})";
        }
    }
}