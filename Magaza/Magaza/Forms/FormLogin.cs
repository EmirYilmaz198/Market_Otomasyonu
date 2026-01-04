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
    public partial class FormLogin : Form
    {
        private TextBox txtKadi = new TextBox();
        private TextBox txtSifre = new TextBox();
        private Button btnGiris = new Button();
        private Label lblInfo = new Label();

        public FormLogin()
        {
            Text = "MagazaOtomasyonu - Giriş";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(420, 260);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            InitializeUi();
        }

        private void InitializeUi()
        {
            var lbl1 = new Label { Text = "Kullanıcı Adı:", Location = new Point(30, 30), AutoSize = true };
            txtKadi.Location = new Point(150, 27);
            txtKadi.Width = 200;

            var lbl2 = new Label { Text = "Şifre:", Location = new Point(30, 70), AutoSize = true };
            txtSifre.Location = new Point(150, 67);
            txtSifre.Width = 200;
            txtSifre.UseSystemPasswordChar = true;

            btnGiris.Text = "Giriş Yap";
            btnGiris.Location = new Point(150, 110);
            btnGiris.Width = 200;
            btnGiris.Click += BtnGiris_Click;

            lblInfo.Text = "Demo:\nadmin / 1234  (Admin)\nkasa / 1234   (Kasiyer)";
            lblInfo.Location = new Point(30, 150);
            lblInfo.AutoSize = true;

            Controls.AddRange(new Control []{ lbl1, txtKadi, lbl2, txtSifre, btnGiris, lblInfo});
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            var giris = new GirisServisi(DataStore.Kullanicilar);
            Kullanici user = giris.GirisYap(txtKadi.Text.Trim(), txtSifre.Text);

            if (user == null)
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (user is Admin)
            {
                new FormAdmin(user).Show();
            }
            else
            {
                new FormSatis(user).Show();
            }

            Hide();
        }
    }
}
