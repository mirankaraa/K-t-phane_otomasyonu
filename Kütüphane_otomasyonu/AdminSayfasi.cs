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
    public partial class AdminSayfasi : Form
    {
        private List<kisi> kisiler;
        private List<kitap> kitaplar;
        private List<kisi> kisis;

        // Windows Forms Designer requires a parameterless constructor.
        public AdminSayfasi() : this(new List<kisi>())
        {
        }

        public AdminSayfasi(List<model.kisi> kisiler, List<kitap> kitaplar)
        {
            InitializeComponent();
            this.kisiler = kisiler ?? new List<kisi>();
            this.kitaplar = kitaplar ?? new List<kitap>();
            textBox1.ReadOnly = false;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = false;
            maskedTextBox1.ReadOnly = false;
            textBox5.ReadOnly = false;
            textBox6.ReadOnly = false;
            textBox7.ReadOnly = false;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        public AdminSayfasi(List<kisi> kisis)
        {
            InitializeComponent();
            this.kisis = kisis;

            var kitapIslemleri = new Button
            {
                Name = "bt_kitapIslemleri",
                Text = "KİTAP İŞLEMLERİ",
                Width = 232,
                Height = 30,
                Left = groupBox1.Right + 20,
                Top = groupBox1.Top + 20
            };
            kitapIslemleri.Click += (sender, e) =>
            {
                using (var kitapSayfasi = new KitapSayfasi())
                {
                    kitapSayfasi.ShowDialog(this);
                }
            };
            Controls.Add(kitapIslemleri);
            ClientSize = new Size(Math.Max(ClientSize.Width, kitapIslemleri.Right + 20), ClientSize.Height);
        }

        private void label4_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }

        private void AdminSayfasi_Load(object sender, EventArgs e)
        {
            foreach (kisi kisi in kisiler)
            {
                dataGridView1.Rows.Add(kisi.getid(), kisi.getisim(), kisi.getsoyisim(),
                    kisi.getolusturmatarihi(), kisi.getkullaniciAdi(), kisi.getsifre(), kisi.getyetki());
            }
            foreach (kitap kitap in kitaplar)
            {
                dataGridView2.Rows.Add(kitap.getkitapİd(), kitap.getkitapAdi(), kitap.getkitapYazari(), kitap.getadet(), kitap.getsayfaSayisi());
            }
        }

        private void bt_ekle_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(textBox1.Text, textBox2.Text, textBox3.Text,
                maskedTextBox1.Text, textBox5.Text, textBox6.Text, textBox7.Text);
        }

        private void bt_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
        }

        public void textleridoldur()
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
                return;

            textBox1.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[0].Value);
            textBox2.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[1].Value);
            textBox3.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[2].Value);
            maskedTextBox1.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[3].Value);
            textBox5.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[4].Value);
            textBox6.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[5].Value);
            textBox7.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[6].Value);
        }

        private void bt_güncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen bir kişi seçin.");
                return;
            }

            dataGridView1.CurrentRow.Cells[0].Value = textBox1.Text;
            dataGridView1.CurrentRow.Cells[1].Value = textBox2.Text;
            dataGridView1.CurrentRow.Cells[2].Value = textBox3.Text;
            dataGridView1.CurrentRow.Cells[3].Value = maskedTextBox1.Text;
            dataGridView1.CurrentRow.Cells[4].Value = textBox5.Text;
            dataGridView1.CurrentRow.Cells[5].Value = textBox6.Text;
            dataGridView1.CurrentRow.Cells[6].Value = textBox7.Text;
            MessageBox.Show("Kişi güncellendi.");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textleridoldur();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count &&
                !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[0];
                textleridoldur();
            }
        }

        private void bt_temizle_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            maskedTextBox1.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            dataGridView1.ClearSelection();
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            kitap yeniKitap = new kitap(
Convert.ToInt32(tx_id.Text),
tx_kitapismi.Text,
tx_kitabinyazari.Text,
Convert.ToInt32(tx_kitapadeti.Text),
Convert.ToInt32(tx_sayfasayisi.Text);

            MessageBox.Show("Kitap bilgileri başarıyla kaydedildi!");
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {

            if (dataGridView2.CurrentRow == null ||
                dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Önce bir kitap seçin.");
                return;
            }

            dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
        }



        private void btn_temizle_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < groupBox_kitap.Controls.Count; i++)
            {
                if (groupBox_kitap.Controls[i] is TextBox)
                {
                    groupBox_kitap.Controls[i].Text = string.Empty;
                }
            }
        }



        public class KitapSayfasi : Form
        {
            private readonly DataGridView kitaplar = new DataGridView();
            private readonly TextBox txtKitapAdi = new TextBox();
            private readonly TextBox txtYazar = new TextBox();
            private readonly TextBox txtYayinEvi = new TextBox();

            public KitapSayfasi()
            {
                Text = "Kitap İşlemleri";
                StartPosition = FormStartPosition.CenterParent;
                Size = new Size(800, 500);

                var panel = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(8) };
                panel.Controls.Add(new Label { Text = "Kitap adı", Left = 8, Top = 8, AutoSize = true });
                txtKitapAdi.SetBounds(8, 28, 180, 23);
                panel.Controls.Add(txtKitapAdi);
                panel.Controls.Add(new Label { Text = "Yazar", Left = 200, Top = 8, AutoSize = true });
                txtYazar.SetBounds(200, 28, 180, 23);
                panel.Controls.Add(txtYazar);
                panel.Controls.Add(new Label { Text = "Yayın evi", Left = 392, Top = 8, AutoSize = true });
                txtYayinEvi.SetBounds(392, 28, 180, 23);
                panel.Controls.Add(txtYayinEvi);

                var ekle = new Button { Text = "EKLE", Left = 585, Top = 27, Width = 85 };
                ekle.Click += (sender, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtKitapAdi.Text))
                    {
                        MessageBox.Show("Kitap adını girin.");
                        return;
                    }
                    kitaplar.Rows.Add(txtKitapAdi.Text.Trim(), txtYazar.Text.Trim(), txtYayinEvi.Text.Trim());
                    txtKitapAdi.Clear();
                    txtYazar.Clear();
                    txtYayinEvi.Clear();
                };
                panel.Controls.Add(ekle);

                var sil = new Button { Text = "SİL", Left = 680, Top = 27, Width = 85 };
                sil.Click += (sender, e) =>
                {
                    if (kitaplar.CurrentRow != null && !kitaplar.CurrentRow.IsNewRow)
                        kitaplar.Rows.Remove(kitaplar.CurrentRow);
                };
                panel.Controls.Add(sil);

                kitaplar.Dock = DockStyle.Fill;
                kitaplar.AllowUserToAddRows = false;
                kitaplar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                kitaplar.Columns.Add("KitapAdi", "Kitap Adı");
                kitaplar.Columns.Add("Yazar", "Yazar");
                kitaplar.Columns.Add("YayinEvi", "Yayın Evi");
                Controls.Add(kitaplar);
                Controls.Add(panel);
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            MessageBox.Show("Satır seçildi!");

            DataGridViewRow satir = dataGridView2.Rows[e.RowIndex];

            tx_id.Text = Convert.ToString(satir.Cells[0].Value);
            tx_kitapismi.Text = Convert.ToString(satir.Cells[1].Value);
            tx_kitabinyazari.Text = Convert.ToString(satir.Cells[2].Value);
            tx_kitapadeti.Text = Convert.ToString(satir.Cells[3].Value);
            tx_sayfasayisi.Text = Convert.ToString(satir.Cells[4].Value);
        }

        private void btn_ara_Click(object sender, EventArgs e)
        {
            kisi Hedefkisi = new kisi();
            int secilenkisi = Convert.ToInt32(text_kullaniciara.Text);
            foreach (kisi kisi in kisiler)
            {
                if (kisi.getid() == secilenkisi)
                {
                    Hedefkisi = kisi;
                    break;
                }
            }
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(Hedefkisi.getid(), Hedefkisi.getisim(), Hedefkisi.getsoyisim(), Hedefkisi.getolusturmatarihi(), Hedefkisi.getkullaniciAdi(), Hedefkisi.getsifre(), Hedefkisi.getyetki());
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            foreach (kisi Hedefkisi in kisiler)
            {
                dataGridView1.Rows.Add(Hedefkisi.getid(), Hedefkisi.getisim(), Hedefkisi.getsoyisim(), Hedefkisi.getolusturmatarihi(), Hedefkisi.getkullaniciAdi(), Hedefkisi.getsifre(), Hedefkisi.getyetki());
            }

        }

        private void btn_kitapara_Click(object sender, EventArgs e)
        {
            kitap hedefkitap = null;
            int kitapid = Convert.ToInt32(tx_id.Text);
            foreach (kitap kitap in kitaplar)
            {
                if (kitap.getkitapİd() == kitapid)
                {
                    hedefkitap = kitap;
                    break;
                }
            }
            dataGridView2.Rows.Clear();
            dataGridView2.Rows.Add(hedefkitap.getkitapİd(), hedefkitap.getkitapAdi(), hedefkitap.getkitapYazari(), hedefkitap.getadet(), hedefkitap.getsayfaSayisi());

        }



        private void btn_kitapyenile_Click(object sender, EventArgs e)
        {
            dataGridView2.Rows.Clear();

            foreach (kitap secilenkitap in kitaplar)
            {
                dataGridView2.Rows.Add(
                    secilenkitap.getkitapİd(),
                    secilenkitap.getkitapAdi(),
                    secilenkitap.getkitapYazari(),
                    secilenkitap.getadet(),
                    secilenkitap.getsayfaSayisi()
                );
            }
        }
    }
}
