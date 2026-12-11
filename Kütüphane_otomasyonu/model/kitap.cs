using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace Kütüphane_otomasyonu.model
{
    public class kitap
    {
        private int v1;
        private string text1;
        private string text2;
        private int v2;
        private int v3;

        public int kitapİd { get; set; }
        public string kitapAdi { get; set; }
        public string kitapYazari { get; set; }
        public int Adet { get; set; }
        public int sayfasayisi { get; set; }


        public kitap()
        {

        }
        public kitap(int kitapİd, string kitapAdi, string kitapYazari, string v,  int adet, int sayfaSayisi)
        {
            this.kitapİd = kitapİd;
            this.kitapAdi = kitapAdi;
            this.kitapYazari = kitapYazari;
            this.Adet = adet;
            this.sayfasayisi = sayfaSayisi;
        }

        public kitap(int v1, string text1, string text2, int v2, int v3)
        {
            this.v1 = v1;
            this.text1 = text1;
            this.text2 = text2;
            this.v2 = v2;
            this.v3 = v3;
        }

        public int getkitapİd()
        {
            return this.kitapİd;
        }
        public string getkitapAdi()
        {
            return this.kitapAdi;
        }
        public string getkitapYazari()
        {
            return this.kitapYazari;
        }
        public int getadet()
        {
            return this.Adet;
        }
        public int getsayfaSayisi()
        {
            return this.Adet;
        }

    }

}
