using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gelişmiş_Randevu_Sistemi
{


    internal class Randevu
    {
        public enum RandevuTipi
        {
            Dis = 1,
            Goz = 2,
            Dahiliye = 3,
            KBB = 4
        }
        public RandevuTipi RandevuTuru { get;  set; }
        public DateTime Randevuaslangic { get;  set; }
        public DateTime RandevuBitis { get;  set; }

        public Hasta RandevuSahibi { get; private set; }

        public Randevu(RandevuTipi randevuTuru , DateTime randevuBaslangic, DateTime dateTime, Hasta randevuSahibi)
        {
            RandevuTuru = randevuTuru;
            Randevuaslangic = randevuBaslangic;   
            RandevuSahibi = randevuSahibi;

            this.RandevuBitis = randevuBaslangic.AddMinutes(30);
        }
    }

    }
