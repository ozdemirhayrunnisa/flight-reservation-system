using UcakRezervasyon.Managers;
using System;
using System.Windows.Forms;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Forms
{
    public partial class LoginForm : Form
    {
        private KullaniciManager kullaniciManager;
        public LoginForm()
        {
            InitializeComponent();
            kullaniciManager = new KullaniciManager();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                string kullaniciAdi = txtKullaniciAdi.Text.Trim();
                string sifre = txtSifre.Text.Trim();

                if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
                {
                    MessageBox.Show("Kullanıcı adı ve şifre boş olamaz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Veritabanından kullanıcıyı sorguluyoruz
                Kullanici kullanici = kullaniciManager.GirisYap(kullaniciAdi, sifre);

                if (kullanici == null)
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show($"Hoş geldiniz, {kullanici.Ad} {kullanici.Soyad}!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Gelen nesnenin tipine göre (Admin mi Müşteri mi) ilgili formu açıyoruz
                if (kullanici is Admin)
                {
                    AdminForm adminForm = new AdminForm(kullanici as Admin);
                    adminForm.Show();
                }
                else if (kullanici is Musteri)
                {
                    MusteriForm musteriForm = new MusteriForm(kullanici as Musteri);
                    musteriForm.Show();
                }

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            KayitForm kayitForm = new KayitForm();
            kayitForm.ShowDialog();
        }

        // Şifre kutusunda Enter'a basınca direkt giriş yapsın diye.
        private void txtSifre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnGiris_Click(sender, e);
            }
        }

        private void lblBaslik_Click(object sender, EventArgs e)
        {

        }
    }
}