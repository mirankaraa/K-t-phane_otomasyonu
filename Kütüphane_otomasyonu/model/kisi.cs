using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kütüphane_otomasyonu.model
{
    
    public class kisi
    {
    
        public int id { get; set; }
        public string isim { get; set; }
        public string soyisim { get; set; }
        public DateTime olusturmatarihi { get; set; }
        public string kullaniciAdi { get; set; }
        public string sifre { get; set; }
        public string yetki { get; set; }

        public kisi()
        {

        }
        public kisi(int id, string isim, string soyisim, DateTime olusturmatarihi, string kullaniciAdi, string sifre, string yetki)
        {
            this.id = id;
            this.isim = isim;
            this.soyisim = soyisim;
            this.olusturmatarihi = olusturmatarihi;
            this.kullaniciAdi = kullaniciAdi;
            this.sifre = sifre;
            this.yetki = yetki;
        }
        public void Setid(int id)
        {
            this.id = id;
        }
        public int getid()

        {
            return this.id;
        }
        public void setisim(string sisim)
        {
            this.isim = isim;
        }
        public string getisim()
        {
            return this.isim;
        }
        public void setsoyisim(string soyisim)
        {
            this.soyisim = soyisim;

        }
        public string getsoyisim()
        {
            return this.soyisim;
        }
        public void setolusturmatarihi(DateTime olusturmatarihi)
        {
            this.olusturmatarihi = olusturmatarihi;
        }
        public DateTime getolusturmatarihi()
        {
            return this.olusturmatarihi;
        }
        public void setkullaniciAdi(string kullaniciAdi)
        {
            this.kullaniciAdi = kullaniciAdi;
        }
        public string getkullaniciAdi()
        {
            return this.kullaniciAdi;
        }
        public void setsifre(string sifre)
        {
            this.sifre = sifre;
        }
        public string getsifre()
        {
            return this.sifre;
        }
        public void setyetki(string yetki)
        {
            this.yetki = yetki;
        }
        public string getyetki()
        {
            return this.yetki;
        }
        public override string ToString()
        {
            return "id: " + this.id + "isim: " + this.isim + "soyisim: ";
        }
    }
}
