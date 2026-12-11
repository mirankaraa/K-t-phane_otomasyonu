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
    public partial class ÜyeSayfasi : Form
    {
        private string secilenkitap;
        private IEnumerable<object> kitaplar;
        private object secilen;

        public ÜyeSayfasi()
        {
            InitializeComponent();
        }


        


        private void btn_üyekaydet_Click(object sender, EventArgs e)
        {
            Uye yeniUye = new Uye();

            yeniUye.üyeid = Convert.ToInt32(text_üyeid.Text);
            yeniUye.üyead = text_üyead.Text;
            yeniUye.Telefon = text_telefon.Text;
            yeniUye.Eposta = text_eposta.Text;
            radioButton1.Checked = true;
            radioButton2.Checked = false;

            MessageBox.Show("Üye bilgileri başarıyla kaydedildi!");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       

      
    }
    }

