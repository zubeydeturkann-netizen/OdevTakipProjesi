namespace OdevTakipSinif
{
    public interface IKullanici
    {
        string KullaniciAdi { get; set; }
        string Yetki { get; set; }

        string PanelBilgisiGetir();
        bool YetkiKontrol(string gerekliYetki);
        string KarsilamaMesajiGetir();
    }
}
