using System;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu
{
    partial class AdminSayfasi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminSayfasi));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.bt_temizle = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.bt_güncelle = new System.Windows.Forms.Button();
            this.bt_sil = new System.Windows.Forms.Button();
            this.bt_ekle = new System.Windows.Forms.Button();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lb_yetki = new System.Windows.Forms.Label();
            this.lb_sifre = new System.Windows.Forms.Label();
            this.lb_kullaniciAdi = new System.Windows.Forms.Label();
            this.lb_olusturmatarihi = new System.Windows.Forms.Label();
            this.soyisim = new System.Windows.Forms.Label();
            this.lb_isim = new System.Windows.Forms.Label();
            this.lb_id = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.İd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.İsim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Soyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OluşturmaTarihi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KullanıcıAdı = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Şifre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Yetki = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox_kitap = new System.Windows.Forms.GroupBox();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.btn_güncelle = new System.Windows.Forms.Button();
            this.btn_sil = new System.Windows.Forms.Button();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.tx_sayfasayisi = new System.Windows.Forms.TextBox();
            this.tx_kitapadeti = new System.Windows.Forms.TextBox();
            this.tx_kitabinyazari = new System.Windows.Forms.TextBox();
            this.tx_kitapismi = new System.Windows.Forms.TextBox();
            this.tx_id = new System.Windows.Forms.TextBox();
            this.Sayfasayisi = new System.Windows.Forms.Label();
            this.kitapAdeti = new System.Windows.Forms.Label();
            this.kitapyazari = new System.Windows.Forms.Label();
            this.kitapismi = new System.Windows.Forms.Label();
            this.kitapİd = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.KİTAPİD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KİTAPİSMİ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KİTAPYAZARİ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KİTAPADETİ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KİTAPSAYFASİ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_ara = new System.Windows.Forms.Button();
            this.text_kullaniciara = new System.Windows.Forms.TextBox();
            this.btn_yenile = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox_kitap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.maskedTextBox1);
            this.groupBox1.Controls.Add(this.bt_temizle);
            this.groupBox1.Controls.Add(this.bt_güncelle);
            this.groupBox1.Controls.Add(this.bt_sil);
            this.groupBox1.Controls.Add(this.bt_ekle);
            this.groupBox1.Controls.Add(this.textBox7);
            this.groupBox1.Controls.Add(this.textBox6);
            this.groupBox1.Controls.Add(this.textBox5);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.lb_yetki);
            this.groupBox1.Controls.Add(this.lb_sifre);
            this.groupBox1.Controls.Add(this.lb_kullaniciAdi);
            this.groupBox1.Controls.Add(this.lb_olusturmatarihi);
            this.groupBox1.Controls.Add(this.soyisim);
            this.groupBox1.Controls.Add(this.lb_isim);
            this.groupBox1.Controls.Add(this.lb_id);
            this.groupBox1.Location = new System.Drawing.Point(18, 549);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(877, 435);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kullanıcı İşlemleri";
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Location = new System.Drawing.Point(182, 222);
            this.maskedTextBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.maskedTextBox1.Mask = "00/00/0000 90:00";
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(190, 26);
            this.maskedTextBox1.TabIndex = 19;
            this.maskedTextBox1.ValidatingType = typeof(System.DateTime);
            // 
            // bt_temizle
            // 
            this.bt_temizle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.bt_temizle.ImageKey = "unnamed.png";
            this.bt_temizle.ImageList = this.ımageList1;
            this.bt_temizle.Location = new System.Drawing.Point(109, 371);
            this.bt_temizle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bt_temizle.Name = "bt_temizle";
            this.bt_temizle.Size = new System.Drawing.Size(348, 35);
            this.bt_temizle.TabIndex = 18;
            this.bt_temizle.Text = "TEMİZLE";
            this.bt_temizle.UseVisualStyleBackColor = true;
            this.bt_temizle.Click += new System.EventHandler(this.bt_temizle_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "images (1).jpg");
            this.ımageList1.Images.SetKeyName(1, "images (2).jpg");
            this.ımageList1.Images.SetKeyName(2, "png-transparent-delete-logo-button-icon-delete-button-love-image-file-formats-tex" +
        "t-thumbnail.png");
            this.ımageList1.Images.SetKeyName(3, "unnamed.png");
            // 
            // bt_güncelle
            // 
            this.bt_güncelle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.bt_güncelle.ImageIndex = 1;
            this.bt_güncelle.ImageList = this.ımageList1;
            this.bt_güncelle.Location = new System.Drawing.Point(109, 337);
            this.bt_güncelle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bt_güncelle.Name = "bt_güncelle";
            this.bt_güncelle.Size = new System.Drawing.Size(348, 35);
            this.bt_güncelle.TabIndex = 17;
            this.bt_güncelle.Text = "GÜNCELLE";
            this.bt_güncelle.UseVisualStyleBackColor = true;
            this.bt_güncelle.Click += new System.EventHandler(this.bt_güncelle_Click);
            // 
            // bt_sil
            // 
            this.bt_sil.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.bt_sil.ImageIndex = 2;
            this.bt_sil.ImageList = this.ımageList1;
            this.bt_sil.Location = new System.Drawing.Point(109, 304);
            this.bt_sil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bt_sil.Name = "bt_sil";
            this.bt_sil.Size = new System.Drawing.Size(348, 35);
            this.bt_sil.TabIndex = 16;
            this.bt_sil.Text = "SİL";
            this.bt_sil.UseVisualStyleBackColor = true;
            this.bt_sil.Click += new System.EventHandler(this.bt_sil_Click);
            // 
            // bt_ekle
            // 
            this.bt_ekle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.bt_ekle.ImageKey = "images (1).jpg";
            this.bt_ekle.ImageList = this.ımageList1;
            this.bt_ekle.Location = new System.Drawing.Point(109, 269);
            this.bt_ekle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bt_ekle.Name = "bt_ekle";
            this.bt_ekle.Size = new System.Drawing.Size(348, 35);
            this.bt_ekle.TabIndex = 15;
            this.bt_ekle.Text = "EKLE";
            this.bt_ekle.UseVisualStyleBackColor = true;
            this.bt_ekle.Click += new System.EventHandler(this.bt_ekle_Click);
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(567, 165);
            this.textBox7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(237, 26);
            this.textBox7.TabIndex = 13;
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(567, 97);
            this.textBox6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(227, 26);
            this.textBox6.TabIndex = 12;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(567, 29);
            this.textBox5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(227, 26);
            this.textBox5.TabIndex = 11;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(109, 166);
            this.textBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(263, 26);
            this.textBox3.TabIndex = 9;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(108, 97);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(264, 26);
            this.textBox2.TabIndex = 8;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(109, 44);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(263, 26);
            this.textBox1.TabIndex = 7;
            // 
            // lb_yetki
            // 
            this.lb_yetki.AutoSize = true;
            this.lb_yetki.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_yetki.Location = new System.Drawing.Point(469, 165);
            this.lb_yetki.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_yetki.Name = "lb_yetki";
            this.lb_yetki.Size = new System.Drawing.Size(66, 25);
            this.lb_yetki.TabIndex = 6;
            this.lb_yetki.Text = "Yetki :";
            this.lb_yetki.Click += new System.EventHandler(this.label7_Click);
            // 
            // lb_sifre
            // 
            this.lb_sifre.AutoSize = true;
            this.lb_sifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_sifre.Location = new System.Drawing.Point(460, 96);
            this.lb_sifre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_sifre.Name = "lb_sifre";
            this.lb_sifre.Size = new System.Drawing.Size(63, 25);
            this.lb_sifre.TabIndex = 5;
            this.lb_sifre.Text = "Şifre :";
            // 
            // lb_kullaniciAdi
            // 
            this.lb_kullaniciAdi.AutoSize = true;
            this.lb_kullaniciAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_kullaniciAdi.Location = new System.Drawing.Point(393, 30);
            this.lb_kullaniciAdi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_kullaniciAdi.Name = "lb_kullaniciAdi";
            this.lb_kullaniciAdi.Size = new System.Drawing.Size(130, 25);
            this.lb_kullaniciAdi.TabIndex = 4;
            this.lb_kullaniciAdi.Text = "Kullanıcı Adı :";
            // 
            // lb_olusturmatarihi
            // 
            this.lb_olusturmatarihi.AutoSize = true;
            this.lb_olusturmatarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_olusturmatarihi.Location = new System.Drawing.Point(-5, 221);
            this.lb_olusturmatarihi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_olusturmatarihi.Name = "lb_olusturmatarihi";
            this.lb_olusturmatarihi.Size = new System.Drawing.Size(162, 25);
            this.lb_olusturmatarihi.TabIndex = 3;
            this.lb_olusturmatarihi.Text = "Oluşturma Tarihi:";
            this.lb_olusturmatarihi.Click += new System.EventHandler(this.label4_Click);
            // 
            // soyisim
            // 
            this.soyisim.AutoSize = true;
            this.soyisim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.soyisim.Location = new System.Drawing.Point(9, 167);
            this.soyisim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.soyisim.Name = "soyisim";
            this.soyisim.Size = new System.Drawing.Size(92, 25);
            this.soyisim.TabIndex = 2;
            this.soyisim.Text = "Soyisim :";
            // 
            // lb_isim
            // 
            this.lb_isim.AutoSize = true;
            this.lb_isim.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_isim.Location = new System.Drawing.Point(33, 98);
            this.lb_isim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_isim.Name = "lb_isim";
            this.lb_isim.Size = new System.Drawing.Size(58, 25);
            this.lb_isim.TabIndex = 1;
            this.lb_isim.Text = "İsim :";
            // 
            // lb_id
            // 
            this.lb_id.AutoSize = true;
            this.lb_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lb_id.Location = new System.Drawing.Point(48, 45);
            this.lb_id.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lb_id.Name = "lb_id";
            this.lb_id.Size = new System.Drawing.Size(34, 25);
            this.lb_id.TabIndex = 0;
            this.lb_id.Text = "İd:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.İd,
            this.İsim,
            this.Soyad,
            this.OluşturmaTarihi,
            this.KullanıcıAdı,
            this.Şifre,
            this.Yetki});
            this.dataGridView1.Location = new System.Drawing.Point(4, 107);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(891, 422);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // İd
            // 
            this.İd.HeaderText = "İD";
            this.İd.MinimumWidth = 8;
            this.İd.Name = "İd";
            this.İd.Width = 150;
            // 
            // İsim
            // 
            this.İsim.HeaderText = "İSİM";
            this.İsim.MinimumWidth = 8;
            this.İsim.Name = "İsim";
            this.İsim.Width = 150;
            // 
            // Soyad
            // 
            this.Soyad.HeaderText = "SOYİSİM";
            this.Soyad.MinimumWidth = 8;
            this.Soyad.Name = "Soyad";
            this.Soyad.Width = 150;
            // 
            // OluşturmaTarihi
            // 
            this.OluşturmaTarihi.HeaderText = "OLUŞTURMA TARİHİ";
            this.OluşturmaTarihi.MinimumWidth = 8;
            this.OluşturmaTarihi.Name = "OluşturmaTarihi";
            this.OluşturmaTarihi.Width = 150;
            // 
            // KullanıcıAdı
            // 
            this.KullanıcıAdı.HeaderText = "KULLANICI ADI";
            this.KullanıcıAdı.MinimumWidth = 8;
            this.KullanıcıAdı.Name = "KullanıcıAdı";
            this.KullanıcıAdı.Width = 150;
            // 
            // Şifre
            // 
            this.Şifre.HeaderText = "ŞİFRE";
            this.Şifre.MinimumWidth = 8;
            this.Şifre.Name = "Şifre";
            this.Şifre.Width = 150;
            // 
            // Yetki
            // 
            this.Yetki.HeaderText = "YETKİ";
            this.Yetki.MinimumWidth = 8;
            this.Yetki.Name = "Yetki";
            this.Yetki.Width = 150;
            // 
            // groupBox_kitap
            // 
            this.groupBox_kitap.Controls.Add(this.btn_temizle);
            this.groupBox_kitap.Controls.Add(this.btn_güncelle);
            this.groupBox_kitap.Controls.Add(this.btn_sil);
            this.groupBox_kitap.Controls.Add(this.btn_ekle);
            this.groupBox_kitap.Controls.Add(this.tx_sayfasayisi);
            this.groupBox_kitap.Controls.Add(this.tx_kitapadeti);
            this.groupBox_kitap.Controls.Add(this.tx_kitabinyazari);
            this.groupBox_kitap.Controls.Add(this.tx_kitapismi);
            this.groupBox_kitap.Controls.Add(this.tx_id);
            this.groupBox_kitap.Controls.Add(this.Sayfasayisi);
            this.groupBox_kitap.Controls.Add(this.kitapAdeti);
            this.groupBox_kitap.Controls.Add(this.kitapyazari);
            this.groupBox_kitap.Controls.Add(this.kitapismi);
            this.groupBox_kitap.Controls.Add(this.kitapİd);
            this.groupBox_kitap.Location = new System.Drawing.Point(903, 549);
            this.groupBox_kitap.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox_kitap.Name = "groupBox_kitap";
            this.groupBox_kitap.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox_kitap.Size = new System.Drawing.Size(850, 442);
            this.groupBox_kitap.TabIndex = 2;
            this.groupBox_kitap.TabStop = false;
            this.groupBox_kitap.Text = "Kitap İşlemleri";
            // 
            // btn_temizle
            // 
            this.btn_temizle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_temizle.ImageKey = "unnamed.png";
            this.btn_temizle.ImageList = this.ımageList1;
            this.btn_temizle.Location = new System.Drawing.Point(314, 371);
            this.btn_temizle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(222, 35);
            this.btn_temizle.TabIndex = 18;
            this.btn_temizle.Text = "TEMİZLE";
            this.btn_temizle.UseVisualStyleBackColor = true;
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);
            // 
            // btn_güncelle
            // 
            this.btn_güncelle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_güncelle.ImageKey = "images (2).jpg";
            this.btn_güncelle.ImageList = this.ımageList1;
            this.btn_güncelle.Location = new System.Drawing.Point(314, 315);
            this.btn_güncelle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_güncelle.Name = "btn_güncelle";
            this.btn_güncelle.Size = new System.Drawing.Size(213, 35);
            this.btn_güncelle.TabIndex = 17;
            this.btn_güncelle.Text = "GÜNCELLE";
            this.btn_güncelle.UseVisualStyleBackColor = true;
            this.btn_güncelle.Click += new System.EventHandler(this.btn_güncelle_Click_1);
            // 
            // btn_sil
            // 
            this.btn_sil.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_sil.ImageKey = "png-transparent-delete-logo-button-icon-delete-button-love-image-file-formats-tex" +
    "t-thumbnail.png";
            this.btn_sil.ImageList = this.ımageList1;
            this.btn_sil.Location = new System.Drawing.Point(50, 360);
            this.btn_sil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(213, 35);
            this.btn_sil.TabIndex = 16;
            this.btn_sil.Text = "SİL";
            this.btn_sil.UseVisualStyleBackColor = true;
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);
            // 
            // btn_ekle
            // 
            this.btn_ekle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_ekle.ImageIndex = 0;
            this.btn_ekle.ImageList = this.ımageList1;
            this.btn_ekle.Location = new System.Drawing.Point(50, 315);
            this.btn_ekle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(222, 35);
            this.btn_ekle.TabIndex = 15;
            this.btn_ekle.Text = "EKLE";
            this.btn_ekle.UseVisualStyleBackColor = true;
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);
            // 
            // tx_sayfasayisi
            // 
            this.tx_sayfasayisi.Location = new System.Drawing.Point(150, 267);
            this.tx_sayfasayisi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tx_sayfasayisi.Name = "tx_sayfasayisi";
            this.tx_sayfasayisi.Size = new System.Drawing.Size(252, 26);
            this.tx_sayfasayisi.TabIndex = 12;
            // 
            // tx_kitapadeti
            // 
            this.tx_kitapadeti.Location = new System.Drawing.Point(149, 212);
            this.tx_kitapadeti.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tx_kitapadeti.Name = "tx_kitapadeti";
            this.tx_kitapadeti.Size = new System.Drawing.Size(253, 26);
            this.tx_kitapadeti.TabIndex = 11;
            // 
            // tx_kitabinyazari
            // 
            this.tx_kitabinyazari.Location = new System.Drawing.Point(150, 164);
            this.tx_kitabinyazari.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tx_kitabinyazari.Name = "tx_kitabinyazari";
            this.tx_kitabinyazari.Size = new System.Drawing.Size(263, 26);
            this.tx_kitabinyazari.TabIndex = 9;
            // 
            // tx_kitapismi
            // 
            this.tx_kitapismi.Location = new System.Drawing.Point(149, 99);
            this.tx_kitapismi.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tx_kitapismi.Name = "tx_kitapismi";
            this.tx_kitapismi.Size = new System.Drawing.Size(264, 26);
            this.tx_kitapismi.TabIndex = 8;
            // 
            // tx_id
            // 
            this.tx_id.Location = new System.Drawing.Point(149, 31);
            this.tx_id.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tx_id.Name = "tx_id";
            this.tx_id.Size = new System.Drawing.Size(263, 26);
            this.tx_id.TabIndex = 7;
            // 
            // Sayfasayisi
            // 
            this.Sayfasayisi.AutoSize = true;
            this.Sayfasayisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Sayfasayisi.Location = new System.Drawing.Point(3, 268);
            this.Sayfasayisi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Sayfasayisi.Name = "Sayfasayisi";
            this.Sayfasayisi.Size = new System.Drawing.Size(127, 25);
            this.Sayfasayisi.TabIndex = 5;
            this.Sayfasayisi.Text = "SayfaSayısı :";
            // 
            // kitapAdeti
            // 
            this.kitapAdeti.AutoSize = true;
            this.kitapAdeti.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapAdeti.Location = new System.Drawing.Point(12, 211);
            this.kitapAdeti.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.kitapAdeti.Name = "kitapAdeti";
            this.kitapAdeti.Size = new System.Drawing.Size(118, 25);
            this.kitapAdeti.TabIndex = 4;
            this.kitapAdeti.Text = "Kitap Adeti :";
            // 
            // kitapyazari
            // 
            this.kitapyazari.AutoSize = true;
            this.kitapyazari.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapyazari.Location = new System.Drawing.Point(9, 167);
            this.kitapyazari.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.kitapyazari.Name = "kitapyazari";
            this.kitapyazari.Size = new System.Drawing.Size(143, 25);
            this.kitapyazari.TabIndex = 2;
            this.kitapyazari.Text = "Kitabın Yazarı :";
            // 
            // kitapismi
            // 
            this.kitapismi.AutoSize = true;
            this.kitapismi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapismi.Location = new System.Drawing.Point(33, 98);
            this.kitapismi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.kitapismi.Name = "kitapismi";
            this.kitapismi.Size = new System.Drawing.Size(109, 25);
            this.kitapismi.TabIndex = 1;
            this.kitapismi.Text = " kitap İsim :";
            // 
            // kitapİd
            // 
            this.kitapİd.AutoSize = true;
            this.kitapİd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kitapİd.Location = new System.Drawing.Point(69, 32);
            this.kitapİd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.kitapİd.Name = "kitapİd";
            this.kitapİd.Size = new System.Drawing.Size(34, 25);
            this.kitapİd.TabIndex = 0;
            this.kitapİd.Text = "İd:";
            this.kitapİd.Click += new System.EventHandler(this.kitapİd_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.KİTAPİD,
            this.KİTAPİSMİ,
            this.KİTAPYAZARİ,
            this.KİTAPADETİ,
            this.KİTAPSAYFASİ});
            this.dataGridView2.Location = new System.Drawing.Point(911, 107);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 62;
            this.dataGridView2.RowTemplate.Height = 28;
            this.dataGridView2.Size = new System.Drawing.Size(753, 434);
            this.dataGridView2.TabIndex = 3;
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
            // 
            // KİTAPİD
            // 
            this.KİTAPİD.HeaderText = "KİTAP İD";
            this.KİTAPİD.MinimumWidth = 8;
            this.KİTAPİD.Name = "KİTAPİD";
            this.KİTAPİD.Width = 150;
            // 
            // KİTAPİSMİ
            // 
            this.KİTAPİSMİ.HeaderText = "KİTAP  İSMİ";
            this.KİTAPİSMİ.MinimumWidth = 8;
            this.KİTAPİSMİ.Name = "KİTAPİSMİ";
            this.KİTAPİSMİ.Width = 150;
            // 
            // KİTAPYAZARİ
            // 
            this.KİTAPYAZARİ.HeaderText = "KİTAP\'IN YAZARI";
            this.KİTAPYAZARİ.MinimumWidth = 8;
            this.KİTAPYAZARİ.Name = "KİTAPYAZARİ";
            this.KİTAPYAZARİ.Width = 150;
            // 
            // KİTAPADETİ
            // 
            this.KİTAPADETİ.HeaderText = "KİTAP ADETİ";
            this.KİTAPADETİ.MinimumWidth = 8;
            this.KİTAPADETİ.Name = "KİTAPADETİ";
            this.KİTAPADETİ.Width = 150;
            // 
            // KİTAPSAYFASİ
            // 
            this.KİTAPSAYFASİ.HeaderText = "SAYFA SAYISI";
            this.KİTAPSAYFASİ.MinimumWidth = 8;
            this.KİTAPSAYFASİ.Name = "KİTAPSAYFASİ";
            this.KİTAPSAYFASİ.Width = 150;
            // 
            // btn_ara
            // 
            this.btn_ara.Location = new System.Drawing.Point(4, 65);
            this.btn_ara.Name = "btn_ara";
            this.btn_ara.Size = new System.Drawing.Size(75, 34);
            this.btn_ara.TabIndex = 4;
            this.btn_ara.Text = "ARA";
            this.btn_ara.UseVisualStyleBackColor = true;
            this.btn_ara.Click += new System.EventHandler(this.btn_ara_Click);
            // 
            // text_kullaniciara
            // 
            this.text_kullaniciara.Location = new System.Drawing.Point(85, 69);
            this.text_kullaniciara.Name = "text_kullaniciara";
            this.text_kullaniciara.Size = new System.Drawing.Size(116, 26);
            this.text_kullaniciara.TabIndex = 5;
            // 
            // btn_yenile
            // 
            this.btn_yenile.Location = new System.Drawing.Point(207, 65);
            this.btn_yenile.Name = "btn_yenile";
            this.btn_yenile.Size = new System.Drawing.Size(97, 34);
            this.btn_yenile.TabIndex = 6;
            this.btn_yenile.Text = "YENİLE";
            this.btn_yenile.UseVisualStyleBackColor = true;
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);
            // 
            // AdminSayfasi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2053, 1068);
            this.Controls.Add(this.btn_yenile);
            this.Controls.Add(this.text_kullaniciara);
            this.Controls.Add(this.btn_ara);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.groupBox_kitap);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AdminSayfasi";
            this.Text = "Admin Sayfasina Hoşgeldiniz :)";
            this.Load += new System.EventHandler(this.AdminSayfasi_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox_kitap.ResumeLayout(false);
            this.groupBox_kitap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void kitapİd_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btn_güncelle_Click_1(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null ||
                dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Önce bir kitap seçin.");
                return;
            }

            dataGridView2.CurrentRow.Cells[0].Value = tx_id.Text;
            dataGridView2.CurrentRow.Cells[1].Value = tx_kitapismi.Text;
            dataGridView2.CurrentRow.Cells[2].Value = tx_kitabinyazari.Text;
            dataGridView2.CurrentRow.Cells[3].Value = tx_kitapadeti.Text;
            dataGridView2.CurrentRow.Cells[4].Value = tx_sayfasayisi.Text;

            MessageBox.Show("Kitap güncellendi.");
        }


        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lb_id;
        private System.Windows.Forms.Label lb_yetki;
        private System.Windows.Forms.Label lb_sifre;
        private System.Windows.Forms.Label lb_kullaniciAdi;
        private System.Windows.Forms.Label lb_olusturmatarihi;
        private System.Windows.Forms.Label soyisim;
        private System.Windows.Forms.Label lb_isim;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button bt_temizle;
        private System.Windows.Forms.Button bt_güncelle;
        private System.Windows.Forms.Button bt_sil;
        private System.Windows.Forms.Button bt_ekle;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn İd;
        private System.Windows.Forms.DataGridViewTextBoxColumn İsim;
        private System.Windows.Forms.DataGridViewTextBoxColumn Soyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn OluşturmaTarihi;
        private System.Windows.Forms.DataGridViewTextBoxColumn KullanıcıAdı;
        private System.Windows.Forms.DataGridViewTextBoxColumn Şifre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Yetki;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.GroupBox groupBox_kitap;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Button btn_güncelle;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.TextBox tx_sayfasayisi;
        private System.Windows.Forms.TextBox tx_kitapadeti;
        private System.Windows.Forms.TextBox tx_kitabinyazari;
        private System.Windows.Forms.TextBox tx_kitapismi;
        private System.Windows.Forms.TextBox tx_id;
        private System.Windows.Forms.Label Sayfasayisi;
        private System.Windows.Forms.Label kitapAdeti;
        private System.Windows.Forms.Label kitapyazari;
        private System.Windows.Forms.Label kitapismi;
        private System.Windows.Forms.Label kitapİd;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn KİTAPİD;
        private System.Windows.Forms.DataGridViewTextBoxColumn KİTAPİSMİ;
        private System.Windows.Forms.DataGridViewTextBoxColumn KİTAPYAZARİ;
        private System.Windows.Forms.DataGridViewTextBoxColumn KİTAPADETİ;
        private System.Windows.Forms.DataGridViewTextBoxColumn KİTAPSAYFASİ;
        private System.Windows.Forms.ImageList ımageList1;
        private Button btn_ara;
        private TextBox text_kullaniciara;
        private Button btn_yenile;
    }
}