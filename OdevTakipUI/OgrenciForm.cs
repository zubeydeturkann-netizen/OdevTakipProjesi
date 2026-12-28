using System;
using System.Windows.Forms;
using OdevTakipSinif;

namespace OdevTakipUI
{
    public partial class OgrenciForm : Form
    {
        public OgrenciForm()
        {
            InitializeComponent();
            OdevleriListele();
        }

        private void OdevleriListele()
        {
            listBox1.Items.Clear();
            foreach (var odev in VeriDeposu.Odevler)
            {
                if (odev.OgrenciAdi == VeriDeposu.AktifKullanici.KullaniciAdi)
                {
                    listBox1.Items.Add(odev);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Odev yeniOdev = new Odev(
                VeriDeposu.AktifKullanici.KullaniciAdi,
                textBox2.Text,
                textBox1.Text,
                dateTimePicker1.Value
            );

            VeriDeposu.Odevler.Add(yeniOdev);
            OdevleriListele();

            textBox1.Clear();
            textBox2.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Odev seciliOdev && comboBox1.SelectedItem != null)
            {
                seciliOdev.DurumGuncelle(comboBox1.SelectedItem.ToString());
                OdevleriListele();
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir ödev ve yeni durum seçin.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 giris = new Form1();
            giris.Show();
            this.Close();
        }
    }
}
