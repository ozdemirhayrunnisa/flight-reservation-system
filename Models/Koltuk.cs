using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UcakRezervasyon.Models
{
    public class Koltuk
    {
        public int KoltukID { get; set; }
        public int UcusID { get; set; }
        public string KoltukNo { get; set; }
        public string KoltukTipi { get; set; } // Ekonomi veya Business
        public string Durum { get; set; } // Bos veya Dolu

        public bool MusaitMi()
        {
            return Durum == "Bos";
        }

        public override string ToString()
        {
            return $"{KoltukNo} ({KoltukTipi}) - {Durum}";
        }
    }
}
