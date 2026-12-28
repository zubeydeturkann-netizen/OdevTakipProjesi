using System;

namespace OdevTakipSinif
{
    public class Kullanici : IKullanici
    {
        private string kullaniciAdi;
        private string sifre;
        private string yetki;

        public string KullaniciAdi
        {
            get { return kullaniciAdi; }
            set { kullaniciAdi = string.IsNullOrWhiteSpace(value) ? "Bilinmeyen" : value.Trim(); }
        }

        public string Sifre
        {
            get { return sifre; }
            set { sifre = value; }
        }

        public string Yetki
        {
            get { return yetki; }
            set { yetki = value; }
        }

        public Kullanici(string kullaniciAdi, string sifre, string yetki)
        {
            KullaniciAdi = kullaniciAdi;
            Sifre = sifre;
            Yetki = yetki;
        }

        public virtual string PanelBilgisiGetir()
        {
            return "Standart Öğrenci Ödev Paneli";
        }

        public virtual bool YetkiKontrol(string gerekliYetki)
        {
            return string.Equals(Yetki, gerekliYetki, StringComparison.OrdinalIgnoreCase);
        }

        public virtual string KarsilamaMesajiGetir()
        {
            return $"Hoş geldiniz, {KullaniciAdi} ({Yetki}).";
        }
    }

    public class YoneticiKullanici : Kullanici
    {
        public string Departman { get; set; }

        public YoneticiKullanici(string kullaniciAdi, string sifre, string departman)
            : base(kullaniciAdi, sifre, "Yönetici")
        {
            Departman = departman;
        }

        public override string PanelBilgisiGetir()
        {
            return $"Yönetici Denetim Paneli - {Departman}";
        }

        public override string KarsilamaMesajiGetir()
        {
            return $"Hoş geldiniz Sayın {KullaniciAdi}, tüm öğrenci ve ödev kayıtlarını denetleyebilirsiniz.";
        }
    }
}
