using System;
using System.Windows.Forms;
using OdevTakipSinif;

namespace OdevTakipUI
{
    public partial class YoneticiForm : Form
    {
        public YoneticiForm()
        {
            InitializeComponent();
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            listBox1.Items.Clear();
            listBox2.Items.Clear();

            int ogrenciSayisi = 0;
            foreach (var kullanici in VeriDeposu.Kullanicilar)
            {
                if (kullanici.YetkiKontrol("Öğrenci"))
                {
                    listBox1.Items.Add(kullanici.KullaniciAdi);
                    ogrenciSayisi++;
                }
            }

            string filtre = comboBox1.SelectedItem != null ? comboBox1.SelectedItem.ToString() : "Tümü";
            int toplamOdev = 0;
            int teslimEdilen = 0;
            int bekleyen = 0;

            foreach (var odev in VeriDeposu.Odevler)
            {
                toplamOdev++;
                if (odev.TeslimDurumu == "Teslim Edildi" || odev.TeslimDurumu == "Onaylandı")
                    teslimEdilen++;
                else if (odev.TeslimDurumu == "Bekliyor")
                    bekleyen++;

                if (filtre == "Tümü" || odev.TeslimDurumu == filtre)
                {
                    listBox2.Items.Add(odev);
                }
            }

            label4.Text = $"Öğrenci: {ogrenciSayisi}  |  Toplam Ödev: {toplamOdev}  |  Teslim/Onay: {teslimEdilen}  |  Bekleyen: {bekleyen}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string yeniAd = textBox1.Text.Trim();
            string yeniSifre = textBox2.Text;

            if (string.IsNullOrWhiteSpace(yeniAd) || string.IsNullOrWhiteSpace(yeniSifre))
            {
                MessageBox.Show("Öğrenci kullanıcı adı ve şifre boş olamaz.");
                return;
            }

            bool varMi = VeriDeposu.Kullanicilar.Exists(
                k => string.Equals(k.KullaniciAdi, yeniAd, StringComparison.OrdinalIgnoreCase)
            );

            if (varMi)
            {
                MessageBox.Show("Bu kullanıcı adı zaten kayıtlı.");
                return;
            }

            VeriDeposu.Kullanicilar.Add(new Kullanici(yeniAd, yeniSifre, "Öğrenci"));
            textBox1.Clear();
            textBox2.Clear();
            VerileriYukle();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem is Odev seciliOdev)
            {
                seciliOdev.DurumGuncelle("Onaylandı");
                VerileriYukle();
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir ödev seçin.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem is Odev seciliOdev)
            {
                seciliOdev.DurumGuncelle("Revize Gerekli");
                VerileriYukle();
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir ödev seçin.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem is Odev seciliOdev)
            {
                VeriDeposu.Odevler.Remove(seciliOdev);
                VerileriYukle();
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir ödev seçin.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 giris = new Form1();
            giris.Show();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem is Odev seciliOdev)
            {
                if (string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Lütfen bir geri bildirim notu yazın.");
                    return;
                }

                seciliOdev.GeriBildirimEkle(textBox3.Text);
                textBox3.Clear();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show("Lütfen not eklemek için bir ödev seçin.");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void YoneticiForm_Load(object sender, EventArgs e)
        {

        }
    }
}
