using System;
using System.Windows.Forms;
using OdevTakipSinif;

namespace OdevTakipUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string girilenAd = textBox1.Text.Trim();
            string girilenSifre = textBox2.Text;

            Kullanici bulunan = VeriDeposu.Kullanicilar.Find(
                k => string.Equals(k.KullaniciAdi, girilenAd, StringComparison.OrdinalIgnoreCase)
                     && k.Sifre == girilenSifre
            );

            if (bulunan == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            VeriDeposu.AktifKullanici = bulunan;

            MessageBox.Show(
                bulunan.KarsilamaMesajiGetir() + "\n" + bulunan.PanelBilgisiGetir(),
                "Giriş Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            if (bulunan.YetkiKontrol("Yönetici"))
            {
                YoneticiForm yoneticiForm = new YoneticiForm();
                yoneticiForm.Show();
            }
            else
            {
                OgrenciForm ogrenciForm = new OgrenciForm();
                ogrenciForm.Show();
            }

            this.Hide();
        }
    }
}
