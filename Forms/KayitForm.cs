using UcakRezervasyon.Managers;
using System;
using System.Windows.Forms;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Forms
{
    public partial class KayitForm : Form
    {
        private KullaniciManager kullaniciManager;

        public KayitForm()
        {
            InitializeComponent();
            kullaniciManager = new KullaniciManager();
        }

        private void KayitForm_Load(object sender, EventArgs e)
        {
            // Yükleme anında özel bir işlem yok.
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Önce formun düzgün doldurulduğundan emin oluyoruz.
                if (!ValidasyonKontrol())
                    return;

                Musteri musteri = new Musteri
                {
                    KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                    Sifre = txtSifre.Text.Trim(),
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    TcNo = txtTCNo.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    TelefonNo = txtTelefon.Text.Trim()
                };

                if (kullaniciManager.MusteriKaydet(musteri))
                {
                    MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Kayıt başarılıysa formu OK koduyla kapatıyoruz ki ana form bunu anlasın.
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Kayıt sırasında bir hata oluştu. Bu kullanıcı adı veya TC No kullanılıyor olabilir.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Alanların boş olup olmadığını ve formatları burada denetliyoruz.
        private bool ValidasyonKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Kullanıcı adı boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Şifre boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Focus();
                return false;
            }

            // Kullanıcı şifresini yanlış yazmasın diye çift kontrol
            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler uyuşmuyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifreTekrar.Focus();
                return false;
            }

            if (txtSifre.Text.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad alanları boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // TC No basit validasyon
            if (string.IsNullOrWhiteSpace(txtTCNo.Text) || txtTCNo.Text.Length != 11)
            {
                MessageBox.Show("TC No 11 haneli olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTCNo.Focus();
                return false;
            }

            if (!long.TryParse(txtTCNo.Text, out _))
            {
                MessageBox.Show("TC No sadece rakamlardan oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTCNo.Focus();
                return false;
            }

            return true;
        }
    }
}