using UcakRezervasyon.Managers;
using System;
using System.Drawing;
using System.Windows.Forms;
using UcakRezervasyon.Models;
using System.Collections.Generic;

namespace UcakRezervasyon.Forms
{
    public partial class OdemeForm : Form
    {
        private Ucus ucus;
        private Musteri musteri;
        private Koltuk secilenKoltuk;
        private FiyatlandirmaSonucu fiyatSonucu;

        private RezervasyonManager rezervasyonManager;
        private KuponManager kuponManager;

        private string yolcuAdSoyad;
        private string yolcuTCNo;
        private decimal odenecekTutar;

        public OdemeForm(Ucus ucus, Musteri musteri, Koltuk koltuk, FiyatlandirmaSonucu fiyat, string yolcuAd, string yolcuTC)
        {
            InitializeComponent();

            this.ucus = ucus;
            this.musteri = musteri;
            this.secilenKoltuk = koltuk;
            this.fiyatSonucu = fiyat;
            this.yolcuAdSoyad = yolcuAd;
            this.yolcuTCNo = yolcuTC;

            this.odenecekTutar = fiyatSonucu.ToplamFiyat;

            rezervasyonManager = new RezervasyonManager();
            kuponManager = new KuponManager();
        }

        private void OdemeForm_Load(object sender, EventArgs e)
        {
 
            lblGuzergah.Text = $"{ucus.KalkisYeri} -> {ucus.VarisYeri}";
            lblTarih.Text = $"{ucus.KalkisTarihi:dd.MM.yyyy} - {ucus.KalkisSaati}";

            lblKoltuk.Text = $"Koltuk: {secilenKoltuk.KoltukNo}";

            txtKartSahibi.Text = yolcuAdSoyad.ToUpper();


            if (fiyatSonucu.FiyatAciklamalari != null && fiyatSonucu.FiyatAciklamalari.Count >= 4)
            {
                lblDolulukDetay.Text = fiyatSonucu.FiyatAciklamalari[0];
                lblSureDetay.Text = fiyatSonucu.FiyatAciklamalari[1];
                lblSinfDetay.Text = fiyatSonucu.FiyatAciklamalari[2];
                lblSezonDetay.Text = fiyatSonucu.FiyatAciklamalari[3];
            }

            FiyatiGuncelle();
        }


        private void FiyatiGuncelle()
        {
            lblTutar.Text = $"Toplam: {odenecekTutar:N2} ₺";
        }

        private void btnKuponUygula_Click(object sender, EventArgs e)
        {
            string girilenKod = txtKuponKodu.Text.Trim();
            if (string.IsNullOrEmpty(girilenKod))
            {
                MessageBox.Show("Lütfen bir kupon kodu giriniz.");
                return;
            }

            try
            {
                Kupon kupon = kuponManager.KuponGetir(girilenKod);
                if (kupon != null && kupon.GecerliMi())
                {
                    decimal indirimMiktari = (fiyatSonucu.ToplamFiyat * kupon.IndirimYuzdesi) / 100;
                    odenecekTutar = fiyatSonucu.ToplamFiyat - indirimMiktari;

                    lblIndirimDetay.Text = $"Kupon İndirimi: -{indirimMiktari:N2} TL (%{kupon.IndirimYuzdesi})";
                    lblIndirimDetay.Visible = true;

                    lblKuponDurum.Text = "Kupon Uygulandı!";
                    lblKuponDurum.ForeColor = Color.Green;

                    FiyatiGuncelle();
                    btnKuponUygula.Enabled = false;
                    txtKuponKodu.Enabled = false;
                }
                else
                {
                    lblKuponDurum.Text = "Geçersiz Kupon!";
                    lblKuponDurum.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnOdeme_Click(object sender, EventArgs e)
        {
            string kartNo = mskKartNo.Text.Replace(" ", "");

            if (string.IsNullOrEmpty(txtKartSahibi.Text) || kartNo.Length < 16)
            {
                MessageBox.Show("Lütfen kart bilgilerini eksiksiz giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Rezervasyon yeniRezervasyon = new Rezervasyon
                {
                    RezervasyonKodu = Rezervasyon.RezervasyonKoduOlustur(),
                    UcusID = ucus.UcusID,
                    KullaniciID = musteri.KullaniciID,
                    KoltukNo = secilenKoltuk.KoltukNo,
                    KoltukTipi = secilenKoltuk.KoltukTipi,
                    ToplamFiyat = odenecekTutar,
                    RezervasyonTarihi = DateTime.Now,
                    YolcuAdSoyad = yolcuAdSoyad,
                    YolcuTCNo = yolcuTCNo,
                    Durum = "Aktif"
                };

                if (rezervasyonManager.RezervasyonOlustur(yeniRezervasyon))
                {
                    string başarıMesajı = $"Ödeme Başarılı!\nPNR Kodunuz: {yeniRezervasyon.RezervasyonKodu}\nİyi uçuşlar!";
                    MessageBox.Show(başarıMesajı, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rezervasyon sırasında hata oluştu: {ex.Message}");
            }
        }
    }
}