namespace OdevTakipUI
{
    partial class OgrenciForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;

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
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            listBox1 = new ListBox();
            comboBox1 = new ComboBox();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 25);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "Ders Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 60);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 2;
            label2.Text = "Ödev Başlığı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 95);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 4;
            label3.Text = "Son Teslim:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(120, 22);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 23);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(120, 57);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 23);
            textBox2.TabIndex = 3;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(120, 92);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(345, 22);
            button1.Name = "button1";
            button1.Size = new Size(120, 93);
            button1.TabIndex = 6;
            button1.Text = "Ödev Ekle";
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(25, 135);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(440, 169);
            listBox1.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.AddRange(new object[] { "Bekliyor", "Devam Ediyor", "Teslim Edildi" });
            comboBox1.Location = new Point(25, 325);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(160, 23);
            comboBox1.TabIndex = 8;
            // 
            // button2
            // 
            button2.Location = new Point(200, 323);
            button2.Name = "button2";
            button2.Size = new Size(140, 27);
            button2.TabIndex = 9;
            button2.Text = "Durum Güncelle";
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(365, 323);
            button3.Name = "button3";
            button3.Size = new Size(100, 27);
            button3.TabIndex = 10;
            button3.Text = "Çıkış Yap";
            button3.Click += button3_Click;
            // 
            // OgrenciForm
            // 
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(487, 369);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(dateTimePicker1);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(button2);
            Controls.Add(button3);
            Name = "OgrenciForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Öğrenci Ödev Paneli";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
