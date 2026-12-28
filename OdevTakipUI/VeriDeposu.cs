using System.Collections.Generic;
using OdevTakipSinif;

namespace OdevTakipUI
{
    public static class VeriDeposu
    {
        public static List<Kullanici> Kullanicilar = new List<Kullanici>()
        {
            new Kullanici("ogrenci1", "1234", "Öğrenci"),
            new YoneticiKullanici("admin", "1234", "Akademik Koordinatörlük")
        };

        public static List<Odev> Odevler = new List<Odev>();
        public static Kullanici AktifKullanici;
    }
}
