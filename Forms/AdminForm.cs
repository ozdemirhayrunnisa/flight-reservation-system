using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UcakRezervasyon.Managers;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Forms
{
    public partial class AdminForm : Form
    {
        private Admin admin;
        private UcusManager ucusManager;
        private RezervasyonManager rezervasyonManager;
        private KuponManager kuponManager;
        private UcakManager ucakManager;
        private bool cikisYapiliyor = false;

        public AdminForm(Admin admin)
        {
            InitializeComponent();
            this.admin = admin;
            ucusManager = new UcusManager();
            rezervasyonManager = new RezervasyonManager();
            kuponManager = new KuponManager();
            ucakManager = new UcakManager();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
     
            LoadData();
            LoadUcaklar();
            LoadRezervasyonlar();

            if (admin != null)
            {
                lblTitle.Text = $"  Admin Paneli - Hoşgeldin {admin.KullaniciAdi}";
            }

            // Tarih seçiminde geçmiş günleri engelliyruz
            dtpTarih.MinDate = DateTime.Today;
            dtpTarih.Value = DateTime.Today;
        }

        private void LoadRezervasyonlar()
        {
            try
            {
                List<RezervasyonViewModel> rezervasyonlar = rezervasyonManager.TumRezervasyonlariGetir();

                if (rezervasyonlar == null)
                {
                    MessageBox.Show("Rezervasyon listesi boş geldi.");
                    return;
                }

        

                dgvRezervasyonlar.DataSource = null;

                dgvRezervasyonlar.AutoGenerateColumns = true;
                dgvRezervasyonlar.DataSource = rezervasyonlar;

                dgvRezervasyonlar.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                // ID sütununu gizliyoruz.
                if (dgvRezervasyonlar.Columns.Contains("RezervasyonID"))
                {
                    dgvRezervasyonlar.Columns["RezervasyonID"].Visible = false;
                }

                dgvRezervasyonlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;//datagridview üzerinde sütun genişliklerini otomatik ayarlamayı sağlar
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rezervasyonlar listelenirken hata: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                // Veriyi çekelim
                List<UcusViewModel> ucuslar = ucusManager.TumUcuslariGetir();

          
                dgvUcuslar.DataSource = null;
                dgvUcuslar.DataSource = ucuslar;

                if (dgvUcuslar.Columns.Count > 0)
                {
                    //gizlenecek sutünlar
                    if (dgvUcuslar.Columns.Contains("UcusID"))
                    {
                        dgvUcuslar.Columns["UcusID"].Visible = false;
                    }

                    if (dgvUcuslar.Columns.Contains("UcakID"))
                    {
                        dgvUcuslar.Columns["UcakID"].Visible = false;
                    }

                    if (dgvUcuslar.Columns.Contains("UcusNo")) dgvUcuslar.Columns["UcusNo"].HeaderText = "Uçuş No";
                    if (dgvUcuslar.Columns.Contains("KalkisYeri")) dgvUcuslar.Columns["KalkisYeri"].HeaderText = "Kalkış";
                    if (dgvUcuslar.Columns.Contains("VarisYeri")) dgvUcuslar.Columns["VarisYeri"].HeaderText = "Varış";
                    if (dgvUcuslar.Columns.Contains("KalkisTarihi")) dgvUcuslar.Columns["KalkisTarihi"].HeaderText = "Tarih";
                    if (dgvUcuslar.Columns.Contains("KalkisSaati")) dgvUcuslar.Columns["KalkisSaati"].HeaderText = "Kalkış Saati";
                    if (dgvUcuslar.Columns.Contains("VarisSaati")) dgvUcuslar.Columns["VarisSaati"].HeaderText = "Varış Saati";
                    if (dgvUcuslar.Columns.Contains("TemelFiyat")) dgvUcuslar.Columns["TemelFiyat"].HeaderText = "Fiyat";
                    if (dgvUcuslar.Columns.Contains("BosKoltukSayisi")) dgvUcuslar.Columns["BosKoltukSayisi"].HeaderText = "Boş Koltuk";
                    if (dgvUcuslar.Columns.Contains("Durum")) dgvUcuslar.Columns["Durum"].HeaderText = "Durum";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yükleme hatası: " + ex.Message);
            }
        }

        private void LoadUcaklar()
        {
            try
            {
              
                List<Ucak> ucaklar = ucakManager.TumUcaklariGetir();

                cmbUcak.DataSource = ucaklar;
                cmbUcak.DisplayMember = "UcakKodu";
                cmbUcak.ValueMember = "UcakID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uçaklar yüklenemedi: " + ex.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // tarih ve saat bilgisini birleştirip tam zaman kontrolü yapıyoruz
                DateTime tamUcusZamani = dtpTarih.Value.Date.Add(dtpSaat.Value.TimeOfDay);

                //geçmiş saate uçuş eklenemesin
                if (tamUcusZamani < DateTime.Now)
                {
                    MessageBox.Show("Geçmiş zamana uçuş ekleyemezsiniz!\nLütfen ileri bir saat seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (dtpVarisSaat.Value.TimeOfDay <= dtpSaat.Value.TimeOfDay)
                {
                    MessageBox.Show("Varış saati, kalkış saatinden ileri bir zaman olmalıdır!\n(Aynı gün içindeki uçuşlar için)",
                                    "Hatalı Saat Seçimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtUcusNo.Text) || cmbUcak.SelectedItem == null ||
                    string.IsNullOrEmpty(cmbKalkis.Text) || string.IsNullOrEmpty(cmbVaris.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Mantıksız rota kontrolü
                if (cmbKalkis.Text == cmbVaris.Text)
                {
                    MessageBox.Show("Kalkış ve varış yeri aynı olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Ucak ucak = (Ucak)cmbUcak.SelectedItem;

                Ucus ucus = new Ucus();
                ucus.UcusNo = txtUcusNo.Text.Trim().ToUpper();
                ucus.UcakID = ucak.UcakID;
                ucus.KalkisYeri = cmbKalkis.Text;
                ucus.VarisYeri = cmbVaris.Text;
                ucus.KalkisTarihi = dtpTarih.Value.Date;
                ucus.KalkisSaati = dtpSaat.Value.TimeOfDay;
                ucus.VarisSaati = dtpVarisSaat.Value.TimeOfDay;
                ucus.TemelFiyat = numFiyat.Value;
                ucus.BosKoltukSayisi = ucak.ToplamKoltukSayisi;

                if (ucusManager.UcusEkle(ucus))
                {
                    MessageBox.Show("Uçuş başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    txtUcusNo.Clear();
                }
                else
                {
                    MessageBox.Show("Uçuş eklenirken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadData();
            LoadRezervasyonlar();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            // Programı komple kapatmıyoruz, sadece login ekranına dönüyoruz.
            cikisYapiliyor = true;
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!cikisYapiliyor)
            {
                Application.Exit();
            }
        }

        private void btnKuponKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string girilenKod = txtKuponKodu.Text.Trim().ToUpper();

                if (string.IsNullOrEmpty(girilenKod))
                {
                    MessageBox.Show("Lütfen bir kupon kodu giriniz (Örn: YAZ2025).");
                    return;
                }

                if (girilenKod.Length > 20)
                {
                    MessageBox.Show("Kupon kodu en fazla 20 karakter olabilir!");
                    return;
                }

                if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
                {
                    MessageBox.Show("Başlangıç tarihi bitiş tarihinden sonra olamaz!");
                    return;
                }

                Kupon yeniKupon = new Kupon();
                yeniKupon.KuponKodu = girilenKod;
                yeniKupon.IndirimYuzdesi = numIndirim.Value;
                yeniKupon.BaslangicTarihi = dtpBaslangic.Value.Date;
                yeniKupon.BitisTarihi = dtpBitis.Value.Date;
                yeniKupon.Aktif = chkAktif.Checked;

                if (kuponManager.KuponEkle(yeniKupon))
                {
                    MessageBox.Show("Kupon başarıyla sisteme eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtKuponKodu.Clear();
                    numIndirim.Value = 10;
                    dtpBaslangic.Value = DateTime.Now;
                    dtpBitis.Value = DateTime.Now.AddDays(7);
                    chkAktif.Checked = true;
                }
                else
                {
                    MessageBox.Show("Kupon eklenirken bir hata oluştu.");
                }
            }
            catch (Exception ex)
            {
        
                if (ex.Message.Contains("UNIQUE") || ex.Message.Contains("KuponKodu"))
                {
                    MessageBox.Show("Bu kupon kodu zaten mevcut! Lütfen başka bir kod deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void btnUcakKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUcakKodu.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
                {
                    MessageBox.Show("Lütfen Uçak Kodu ve Model alanlarını doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (numBusiness.Value == 0 && numEkonomi.Value == 0)
                {
                    MessageBox.Show("Uçağın en az 1 koltuk kapasitesi olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Ucak yeniUcak = new Ucak();
                yeniUcak.UcakKodu = txtUcakKodu.Text.Trim().ToUpper();
                yeniUcak.Model = txtModel.Text.Trim();
                yeniUcak.BusinessKoltuk = (int)numBusiness.Value;
                yeniUcak.EkonomiKoltuk = (int)numEkonomi.Value;
                yeniUcak.ToplamKoltukSayisi = yeniUcak.BusinessKoltuk + yeniUcak.EkonomiKoltuk;

                if (ucakManager == null) ucakManager = new UcakManager();

                if (ucakManager.UcakEkle(yeniUcak))
                {
                    MessageBox.Show($"Yeni uçak ({yeniUcak.UcakKodu}) başarıyla filoya eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            
                    txtUcakKodu.Clear();
                    txtModel.Clear();
                    numBusiness.Value = 0;
                    numEkonomi.Value = 0;

                    LoadUcaklar();
                }
                else
                {
                    MessageBox.Show("Uçak eklenirken bir hata oluştu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}