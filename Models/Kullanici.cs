using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UcakRezervasyon.Models
{
    // Abstract Kullanıcı Sınıfı

    [Table("Kullanicilar")]
    public abstract class Kullanici
    {
        [Key]
        public int KullaniciID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string KullaniciAdi { get; set; }
        public string TcNo { get; set; }
        public string Sifre { get; set; }
        public string Email { get; set; }
        public string TelefonNo { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public virtual ICollection<Rezervasyon> Rezervasyonlar { get; set; }

        public abstract void KullaniciIslemleri();
    }
}
