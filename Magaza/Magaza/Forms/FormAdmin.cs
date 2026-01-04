using Magaza.Data;
using Magaza.Models;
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
    public partial class FormAdmin : Form
    {
        private readonly Kullanici _aktifKullanici;

        private DataGridView dgv = new DataGridView();
        private TextBox txtId = new TextBox();
        private TextBox txtAd = new TextBox();
        private TextBox txtFiyat = new TextBox();
        private TextBox txtStok = new TextBox();

        private Button btnEkle = new Button();
        private Button btnGuncelle = new Button();
        private Button btnSil = new Button();
        private Button btnSatisEkrani = new Button();

        private Label lblYetki = new Label();

        public FormAdmin(Kullanici aktifKullanici)
        {
            _aktifKullanici = aktifKullanici;

            Text = "Admin Panel - Ürün Yönetimi";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 520);

            InitializeUi();
            Listele();
        }

        private void InitializeUi()
        {
            lblYetki.Text = $"Aktif: {_aktifKullanici.Ad} ({_aktifKullanici.YetkiDuzeyiGetir()})";
            lblYetki.Location = new Point(20, 15);
            lblYetki.AutoSize = true;

            dgv.Location = new Point(20, 45);
            dgv.Size = new Size(540, 400);
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.CellClick += Dgv_CellClick;

            int x = 590;
            int y = 60;

            Controls.Add(new Label { Text = "ID:", Location = new Point(x, y), AutoSize = true });
            txtId.Location = new Point(x + 80, y - 3);
            txtId.Width = 180;

            y += 40;
            Controls.Add(new Label { Text = "Ad:", Location = new Point(x, y), AutoSize = true });
            txtAd.Location = new Point(x + 80, y - 3);
            txtAd.Width = 180;

            y += 40;
            Controls.Add(new Label { Text = "Fiyat:", Location = new Point(x, y), AutoSize = true });
            txtFiyat.Location = new Point(x + 80, y - 3);
            txtFiyat.Width = 180;

            y += 40;
            Controls.Add(new Label { Text = "Stok:", Location = new Point(x, y), AutoSize = true });
            txtStok.Location = new Point(x + 80, y - 3);
            txtStok.Width = 180;

            y += 50;
            btnEkle.Text = "Ekle";
            btnEkle.Location = new Point(x, y);
            btnEkle.Width = 260;
            btnEkle.Click += BtnEkle_Click;

            y += 45;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.Location = new Point(x, y);
            btnGuncelle.Width = 260;
            btnGuncelle.Click += BtnGuncelle_Click;

            y += 45;
            btnSil.Text = "Sil";
            btnSil.Location = new Point(x, y);
            btnSil.Width = 260;
            btnSil.Click += BtnSil_Click;

            y += 60;
            btnSatisEkrani.Text = "Satış Ekranını Aç";
            btnSatisEkrani.Location = new Point(x, y);
            btnSatisEkrani.Width = 260;
            btnSatisEkrani.Click += (s, e) => new FormSatis(_aktifKullanici).Show();

            Controls.AddRange(new Control []{ lblYetki, dgv, txtId, txtAd, txtFiyat, txtStok, btnEkle, btnGuncelle, btnSil, btnSatisEkrani});
        }

        private void Listele()
        {
            dgv.DataSource = null;
            dgv.DataSource = DataStore.Urunler
                .Select(u => new { u.Id, u.Ad, u.Fiyat, u.Stok })
                .ToList();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgv.Rows[e.RowIndex];
            txtId.Text = row.Cells["Id"].Value?.ToString();
            txtAd.Text = row.Cells["Ad"].Value?.ToString();
            txtFiyat.Text = row.Cells["Fiyat"].Value?.ToString();
            txtStok.Text = row.Cells["Stok"].Value?.ToString();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var urun = new Urun
                {
                    Id = int.Parse(txtId.Text),
                    Ad = txtAd.Text,
                    Fiyat = decimal.Parse(txtFiyat.Text),
                    Stok = int.Parse(txtStok.Text)
                };

                if (DataStore.Urunler.Any(u => u.Id == urun.Id))
                {
                    MessageBox.Show("Bu ID zaten var!", "Uyarı");
                    return;
                }

                DataStore.Urunler.Add(urun);
                Listele();
                MessageBox.Show("Ürün eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata");
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                var urun = DataStore.Urunler.FirstOrDefault(u => u.Id == id);
                if (urun == null)
                {
                    MessageBox.Show("Ürün bulunamadı!");
                    return;
                }

                urun.Ad = txtAd.Text;
                urun.Fiyat = decimal.Parse(txtFiyat.Text);
                urun.Stok = int.Parse(txtStok.Text);

                Listele();
                MessageBox.Show("Ürün güncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);
                var urun = DataStore.Urunler.FirstOrDefault(u => u.Id == id);
                if (urun == null)
                {
                    MessageBox.Show("Ürün bulunamadı!");
                    return;
                }

                DataStore.Urunler.Remove(urun);
                Listele();
                MessageBox.Show("Ürün silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata");
            }
        }
    }
}
