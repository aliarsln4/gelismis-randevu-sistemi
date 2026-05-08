using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gelişmiş_Randevu_Sistemi
{

    internal class Hasta
    {
        public string HastaAdi { get; private set; }
        public string HastaSoyadi { get; private set; }
        public string HastaKimlik { get; private set; }
        public string HastaTelefon { get; private set; }

        public List<Randevu> Randevular { get; private set; }
        public Hasta(string hastaAdi, string hastaSoyadi, string hastaKimlik, string hastaTelefon)
        {
            HastaAdi = hastaAdi;
            HastaSoyadi = hastaSoyadi;
            HastaKimlik = hastaKimlik;
            HastaTelefon = hastaTelefon;
            Randevular = new List<Randevu>();
        }

            public void RandevuEkle(Randevu randevu)
        {
            Randevular.Add(randevu);
        }
        public override string ToString()
        {
            return HastaAdi + " " + HastaSoyadi + " (TC: " + HastaKimlik + ")";
        }
        //public override string ToString()
        //{
        //    return
        //}
    }

}



