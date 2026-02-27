using System;

namespace UcakRezervasyon.Models
{
    public class Ucak
    {
        public int UcakID { get; set; }
        public string UcakAdi { get; set; }
        public string UcakKodu { get; set; }
        public string Model { get; set; }
        public int Kapasitesi { get; set; }
        public int ToplamKoltukSayisi { get; set; }
        public int EkonomiKoltuk { get; set; }
        public int BusinessKoltuk { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}
