using System;

namespace OdevTakipSinif
{
    public class Odev : IOdev
    {
        private string odevBasligi;
        private string dersAdi;
        private string teslimDurumu;
        private string geriBildirim;
        private DateTime sonTeslimTarihi;

        public string OgrenciAdi { get; set; }

        public string OdevBasligi
        {
            get { return odevBasligi; }
            set { odevBasligi = string.IsNullOrWhiteSpace(value) ? "Başlıksız Ödev" : value.Trim(); }
        }

        public string DersAdi
        {
            get { return dersAdi; }
            set { dersAdi = string.IsNullOrWhiteSpace(value) ? "Genel" : value.Trim(); }
        }

        public string TeslimDurumu
        {
            get { return teslimDurumu; }
            set { teslimDurumu = value; }
        }

        public string GeriBildirim
        {
            get { return geriBildirim; }
            set { geriBildirim = string.IsNullOrWhiteSpace(value) ? "" : value.Trim(); }
        }

        public DateTime SonTeslimTarihi
        {
            get { return sonTeslimTarihi; }
            set { sonTeslimTarihi = value; }
        }

        public Odev(string ogrenciAdi, string odevBasligi, string dersAdi, DateTime sonTeslimTarihi)
        {
            OgrenciAdi = ogrenciAdi;
            OdevBasligi = odevBasligi;
            DersAdi = dersAdi;
            SonTeslimTarihi = sonTeslimTarihi;
            TeslimDurumu = "Bekliyor";
            GeriBildirim = "";
        }

        public virtual void DurumGuncelle(string yeniDurum)
        {
            TeslimDurumu = yeniDurum;
        }

        public virtual void GeriBildirimEkle(string not)
        {
            GeriBildirim = not;
        }

        public virtual string OzetGetir()
        {
            string notMetni = string.IsNullOrWhiteSpace(GeriBildirim) ? "" : $" | Not: {GeriBildirim}";
            return $"{OgrenciAdi} | {DersAdi} - {OdevBasligi} | Son Tarih: {SonTeslimTarihi:dd.MM.yyyy} | Durum: {TeslimDurumu}{notMetni}";
        }

        public override string ToString()
        {
            return OzetGetir();
        }
    }
}
