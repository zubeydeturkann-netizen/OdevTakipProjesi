namespace OdevTakipSinif
{
    public interface IOdev
    {
        string OdevBasligi { get; set; }
        string DersAdi { get; set; }
        string TeslimDurumu { get; set; }
        string GeriBildirim { get; set; }

        void DurumGuncelle(string yeniDurum);
        void GeriBildirimEkle(string not);
        string OzetGetir();
    }
}
