using Magaza.Data;
using Magaza.Models;
using Magaza.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Magaza.Forms
{
    public partial class FormSatis : Form
    {
        private readonly Kullanici _aktifKullanici;
        private readonly IndirimServisi _indirim = new IndirimServisi();

        private ComboBox cmbUrun = new ComboBox();
        private NumericUpDown nudAdet = new NumericUpDown();
        private Button btnSepeteEkle = new Button();
        private Button btnSatisiTamamla = new Button();

        private ListBox lstSepet = new ListBox();
        private Label lblToplam = new Label();
        private Label lblIndirimli = new Label();
        private Label lblAktif = new Label();

        private readonly System.Collections.Generic.List<SepetKalemi> _sepet = new List<SepetKalemi>();

        public FormSatis(Kullanici aktifKullanici)
        {
            _aktifKullanici = aktifKullanici;

            Text = "Satış Ekranı";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 520);

            InitializeUi();
            UrunleriYukle();
            SepetiGuncelle();
        }

        private void InitializeUi()
        {
            lblAktif.Text = $"Aktif: {_aktifKullanici.Ad} ({_aktifKullanici.YetkiDuzeyiGetir()}) | İndirim Oranı: %{_aktifKullanici.IndirimOraniGetir() * 100:0}";
            lblAktif.Location = new Point(20, 15);
            lblAktif.AutoSize = true;

            Controls.Add(lblAktif);

            Controls.Add(new Label { Text = "Ürün:", Location = new Point(20, 55), AutoSize = true });
            cmbUrun.Location = new Point(70, 52);
            cmbUrun.Width = 260;

            Controls.Add(new Label { Text = "Adet:", Location = new Point(350, 55), AutoSize = true });
            nudAdet.Location = new Point(400, 52);
            nudAdet.Width = 80;
            nudAdet.Minimum = 1;
            nudAdet.Maximum = 999;

            btnSepeteEkle.Text = "Sepete Ekle";
            btnSepeteEkle.Location = new Point(500, 50);
            btnSepeteEkle.Width = 140;
            btnSepeteEkle.Click += BtnSepeteEkle_Click;

            lstSepet.Location = new Point(20, 95);
            lstSepet.Size = new Size(620, 300);

            btnSatisiTamamla.Text = "Satışı Tamamla";
            btnSatisiTamamla.Location = new Point(20, 410);
            btnSatisiTamamla.Width = 620;
            btnSatisiTamamla.Height = 40;
            btnSatisiTamamla.Click += BtnSatisiTamamla_Click;

            lblToplam.Location = new Point(670, 120);
            lblToplam.AutoSize = true;
            lblToplam.Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold);

            lblIndirimli.Location = new Point(670, 160);
            lblIndirimli.AutoSize = true;
            lblIndirimli.Font = new Font(FontFamily.GenericSansSerif, 11, FontStyle.Bold);

            // Sağ tarafta stok düşük ürünleri gösteren mini liste (LINQ örnek)
            var lblStokAz = new Label { Text = "Stoku Azalanlar (<=10):", Location = new Point(670, 220), AutoSize = true };
            var lstStokAz = new ListBox { Location = new Point(670, 245), Size = new Size(200, 150) };
            lstStokAz.Tag = "stokaz"; // sadece işaret

            Controls.AddRange(new Control []{ cmbUrun, nudAdet, btnSepeteEkle, lstSepet, btnSatisiTamamla, lblToplam, lblIndirimli, lblStokAz, lstStokAz});

            // İlk doldurma
            StokAzListeGuncelle();
        }

        private void UrunleriYukle()
        {
            cmbUrun.DataSource = null;
            cmbUrun.DataSource = DataStore.Urunler.Where(u => u.Stok > 0).ToList();
            cmbUrun.DisplayMember = "Ad";
        }

        private void BtnSepeteEkle_Click(object sender, EventArgs e)
        {
            Urun urun = cmbUrun.SelectedItem as Urun;
            if (urun == null) return;

            int adet = (int)nudAdet.Value;
            if (urun.Stok < adet)
            {
                MessageBox.Show("Yeterli stok yok!");
                return;
            }

            var sepetKalemi = _sepet.FirstOrDefault(k => k.Urun.Id == urun.Id);
            if (sepetKalemi != null) sepetKalemi.Adet += adet;
            else _sepet.Add(new SepetKalemi { Urun = urun, Adet = adet });

            SepetiGuncelle();
        }

        private void SepetiGuncelle()
        {
            lstSepet.DataSource = null;
            lstSepet.DataSource = _sepet.ToList();

            decimal toplam = _sepet.Sum(k => k.AraToplam);
            lblToplam.Text = $"Toplam: {toplam:C}";

            decimal indirimli = _indirim.IndirimliTutar(toplam, _aktifKullanici);
            lblIndirimli.Text = $"İndirimli: {indirimli:C}";

            StokAzListeGuncelle();
        }

        private void BtnSatisiTamamla_Click(object sender, EventArgs e)
        {
            if (_sepet.Count == 0)
            {
                MessageBox.Show("Sepet boş!");
                return;
            }

            // stok düş
            foreach (var kalem in _sepet)
                kalem.Urun.Stok -= kalem.Adet;

            var satis = new Satis { Kalemler = _sepet.ToList() };
            DataStore.Satislar.Add(satis);

            MessageBox.Show("Satış tamamlandı!");

            _sepet.Clear();
            UrunleriYukle();
            SepetiGuncelle();
        }

        private void StokAzListeGuncelle()
        {
            // Tag’i "stokaz" olan listbox'u bul
            var stokAzList = Controls.OfType<ListBox>().FirstOrDefault(lb => (lb.Tag?.ToString() ?? "") == "stokaz");
            if (stokAzList == null) return;

            var stokAz = DataStore.Urunler
                .Where(u => u.Stok <= 10)
                .OrderBy(u => u.Stok)
                .Select(u => $"{u.Ad} (Stok: {u.Stok})")
                .ToList();

            stokAzList.DataSource = null;
            stokAzList.DataSource = stokAz;
        }
    }
}
