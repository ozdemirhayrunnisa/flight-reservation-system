using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UcakRezervasyon.Models
{
    public class Yolcu
    {
        public int YolcuID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TcNo { get; set; }
        public DateTime DogumTarihi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }

}
