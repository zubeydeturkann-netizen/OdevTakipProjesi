namespace OdevTakipUI
{
    partial class YoneticiForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            button1 = new Button();
            label2 = new Label();
            comboBox1 = new ComboBox();
            listBox2 = new ListBox();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(20, 18);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 0;
            label1.Text = "Kayıtlı Öğrenciler";
            // 
            // listBox1
            // 
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(20, 40);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(195, 214);
            listBox1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(20, 295);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Kullanıcı adı";
            textBox1.Size = new Size(95, 23);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(120, 295);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Şifre";
            textBox2.Size = new Size(95, 23);
            textBox2.TabIndex = 4;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(235, 267);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Seçili ödeve not yaz...";
            textBox3.Size = new Size(319, 23);
            textBox3.TabIndex = 10;
            // 
            // button1
            // 
            button1.Location = new Point(20, 325);
            button1.Name = "button1";
            button1.Size = new Size(195, 30);
            button1.TabIndex = 5;
            button1.Text = "Öğrenci Ekle";
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(235, 18);
            label2.Name = "label2";
            label2.Size = new Size(126, 15);
            label2.TabIndex = 6;
            label2.Text = "Ödev Denetim Listesi";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Devam Ediyor", "Teslim Edildi", "Onaylandı", "Revize Gerekli" });
            comboBox1.Location = new Point(475, 14);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(165, 23);
            comboBox1.TabIndex = 7;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // listBox2
            // 
            listBox2.ItemHeight = 15;
            listBox2.Location = new Point(235, 40);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(455, 199);
            listBox2.TabIndex = 8;
            // 
            // button2
            // 
            button2.Location = new Point(245, 298);
            button2.Name = "button2";
            button2.Size = new Size(130, 28);
            button2.TabIndex = 12;
            button2.Text = "Onayla";
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(405, 298);
            button3.Name = "button3";
            button3.Size = new Size(130, 28);
            button3.TabIndex = 13;
            button3.Text = "Revize İste";
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(560, 297);
            button4.Name = "button4";
            button4.Size = new Size(130, 28);
            button4.TabIndex = 14;
            button4.Text = "Ödevi Sil";
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(560, 329);
            button5.Name = "button5";
            button5.Size = new Size(130, 25);
            button5.TabIndex = 15;
            button5.Text = "Çıkış Yap";
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(560, 264);
            button6.Name = "button6";
            button6.Size = new Size(130, 26);
            button6.TabIndex = 11;
            button6.Text = "Not Ekle";
            button6.Click += button6_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 275);
            label3.Name = "label3";
            label3.Size = new Size(137, 15);
            label3.TabIndex = 2;
            label3.Text = "Yeni Öğrenci (Ad / Şifre):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(235, 335);
            label4.Name = "label4";
            label4.Size = new Size(152, 15);
            label4.TabIndex = 16;
            label4.Text = "Öğrenci: 0 | Toplam Ödev: 0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(235, 248);
            label5.Name = "label5";
            label5.Size = new Size(140, 15);
            label5.TabIndex = 9;
            label5.Text = "Ödev Geri Bildirimi / Not:";
            // 
            // YoneticiForm
            // 
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(702, 390);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(listBox2);
            Controls.Add(label5);
            Controls.Add(textBox3);
            Controls.Add(button6);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(label4);
            Name = "YoneticiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yönetici Denetim Paneli";
            Load += YoneticiForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
