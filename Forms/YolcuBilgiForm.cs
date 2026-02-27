using System;
using System.Windows.Forms;
using System.Drawing;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Forms
{
    public partial class YolcuBilgiForm : Form
    {
        // Bu property'ler sayesinde verileri diğer forma taşıyacağız
        public string YolcuAdSoyad { get; private set; }
        public string YolcuTCNo { get; private set; }
        private Musteri musteri;

        public YolcuBilgiForm(Musteri musteri)
        {
            this.musteri = musteri;
            InitializeComponent();
        }

        private void YolcuBilgiForm_Load(object sender, EventArgs e)
        {
        }

        // "Yolcu Benim" kutucuğu işaretlenirse bilgileri otomatik doldur
        private void ChkKendim_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKendim.Checked)
            {
                txtAdSoyad.Text = $"{musteri.Ad} {musteri.Soyad}";
                txtTCNo.Text = musteri.TcNo;
            }
            else
            {
                txtAdSoyad.Clear();
                txtTCNo.Clear();
            }
        }

        private void BtnDevam_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen ad soyad giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdSoyad.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTCNo.Text) || txtTCNo.Text.Length != 11)
            {
                MessageBox.Show("TC Kimlik No 11 haneli olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTCNo.Focus();
                return;
            }

            if (!long.TryParse(txtTCNo.Text, out _))
            {
                MessageBox.Show("TC Kimlik No sadece rakamlardan oluşmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTCNo.Focus();
                return;
            }

            // Validasyon tamamsa bilgileri property'lere atayıp formu kapatıyoruz
            YolcuAdSoyad = txtAdSoyad.Text.Trim();
            YolcuTCNo = txtTCNo.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}