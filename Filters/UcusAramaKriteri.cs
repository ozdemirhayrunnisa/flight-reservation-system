using System;

namespace UcakRezervasyon.Filters
{
    // Kullanıcının arama ekranında girdiği filtreleri taşıyan basit bir kutu.
    public class UcusAramaKriteri
    {
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public DateTime KalkisTarihi { get; set; }
        public int? YolcuSayisi { get; set; }

        public UcusAramaKriteri()
        {
            // Varsayılan olarak bugüne ve tek kişiye ayarlıyoruz, boş kalmasın.
            KalkisTarihi = DateTime.Now.Date;
            YolcuSayisi = 1;
        }

        // Arama yapmadan önce saçma bir durum var mı diye kontrol ediyoruz.
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(KalkisYeri) || string.IsNullOrWhiteSpace(VarisYeri))
                return false;

            // İstanbul'dan İstanbul'a uçamayacağı için bu kontrol şart.
            if (KalkisYeri.Equals(VarisYeri, StringComparison.OrdinalIgnoreCase))
                return false;

            // Geçmişe yolculuk henüz icat edilmedi :)
            if (KalkisTarihi < DateTime.Now.Date)
                return false;

            return true;
        }

        public override string ToString()
        {
            return $"{KalkisYeri} → {VarisYeri} | {KalkisTarihi:dd.MM.yyyy}";
        }
    }
}