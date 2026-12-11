using Kütüphane_otomasyonu.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane_otomasyonu
{
    public partial class Form1 : Form
    {
        List<kisi>kisiler=new List<kisi>();
        List<kitap> kitaplar = new List<kitap>();
        public Form1()
        {
            InitializeComponent();
        }

        private void temizle_Click(object sender, EventArgs e)
        {
            kullanici_adi.Text=string.Empty;
            sifre.Text = string.Empty;
        }

        private void giris_Click(object sender, EventArgs e)
        {
            bool kontrol = false;
            string kullanici_adi = textBox1.Text;
            string sifre = textBox2.Text;
            foreach (kisi kisi in kisiler)
            {
                if (kullanici_adi.ToLower() == kisi.getkullaniciAdi() && sifre.ToLower() == kisi.getsifre() && kisi.getyetki() == "admin")
                {
                    AdminSayfasi adminSayfasi = new AdminSayfasi(kisiler,kitaplar);
                    adminSayfasi.Show();
                    this.Hide();
                    kontrol = true;
                    break;

                }
                else if (kullanici_adi == kisi.getkullaniciAdi() && sifre.ToLower() == kisi.getsifre() && kisi.getyetki() == "user")
                {
                    ÜyeSayfasi üyeSayfasi = new ÜyeSayfasi();
                    üyeSayfasi.Show();
                    this.Hide();
                    kontrol = true;
                    break;

                }
                else
                {
                    MessageBox.Show("Bir hata oluştu.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            if (!kontrol)
            {
                MessageBox.Show("Hatalı Giriş", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            kisiler.Add(new kisi(1, "Ali", "Yılmaz", DateTime.Now, "ali", "1", "admin"));
            kisiler.Add(new kisi(2, "Miran", "Kara", DateTime.Now, "miroş", "2", "user"));
            kisiler.Add(new kisi(3, "Mehmet", "Kaya", DateTime.Now, "mehmet", "3", "user"));
            kisiler.Add(new kisi(4, "Talha", "Yılmaz", DateTime.Now, "talha", "4", "user"));

            kitaplar.Add(new kitap(1, "Sefiller", "Victor Hugo", "Roman", 1862, 5));
            kitaplar.Add(new kitap(2, "Suç ve Ceza", "Fyodor Dostoyevski", "Roman", 1866, 3));
            kitaplar.Add(new kitap(3, "1984", "George Orwell", "Distopya", 1949, 7));
            kitaplar.Add(new kitap(4, "Küçük Prens", "Antoine de Saint-Exupéry", "Masal", 1943, 10));
        }
    }
}
