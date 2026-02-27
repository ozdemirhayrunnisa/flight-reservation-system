using UcakRezervasyon.Managers;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UcakRezervasyon.Filters;
using UcakRezervasyon.Models;

namespace UcakRezervasyon.Forms
{
    public partial class MusteriForm : Form
    {
        private Musteri musteri;
        private UcusManager ucusManager;
        private RezervasyonManager rezervasyonManager;
        private bool cikisYapiliyor = false;

        public MusteriForm(Musteri musteri)
        {
            InitializeComponent();
            this.musteri = musteri;
            ucusManager = new UcusManager();
            rezervasyonManager = new RezervasyonManager();
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"  Ana Sayfa - Hoşgeldin {musteri.GetTamAd()}";

            dtpTarih.MinDate = DateTime.Today;
            dtpTarih.Value = DateTime.Today;

            LoadRezervasyonlar();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cmbKalkis.Text) || string.IsNullOrEmpty(cmbVaris.Text))
                {
                    MessageBox.Show("Lütfen kalkış ve varış yerini seçin!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbKalkis.Text == cmbVaris.Text)
                {
                    MessageBox.Show("Kalkış ve varış yeri aynı olamaz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UcusAramaKriteri kriter = new UcusAramaKriteri
                {
                    KalkisYeri = cmbKalkis.Text,
                    VarisYeri = cmbVaris.Text,
                    KalkisTarihi = dtpTarih.Value.Date
                };

       
                List<UcusViewModel> ucuslar = ucusManager
                    .UcusAra(kriter)
                    .FindAll(u => u.Durum == "Aktif");

                dgvSonuclar.DataSource = null;
                dgvSonuclar.Columns.Clear();
                dgvSonuclar.DataSource = ucuslar;

         
                if (dgvSonuclar.Columns.Contains("Durum"))
                {
                    dgvSonuclar.Columns["Durum"].Visible = false;
                }

                DataGridViewButtonColumn btnDevamEt = new DataGridViewButtonColumn
                {
                    HeaderText = "İşlem",
                    Name = "DevamEt",
                    Text = "Devam Et",
                    UseColumnTextForButtonValue = true,
                    Width = 100
                };
                dgvSonuclar.Columns.Add(btnDevamEt);

                if (ucuslar.Count > 0)
                    MessageBox.Show($"{ucuslar.Count} uçuş bulundu!", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Kriterlere uygun uçuş bulunamadı.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSonuclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvSonuclar.Columns["DevamEt"].Index)
            {
                UcusViewModel secilenVM =
                    dgvSonuclar.Rows[e.RowIndex].DataBoundItem as UcusViewModel;

                if (secilenVM == null) return;

          
                Ucus secilenUcus = new Ucus
                {
                    UcusID = secilenVM.UcusID,
                    UcusNo = secilenVM.UcusNo,
                    UcakID = secilenVM.UcakID,
                    KalkisYeri = secilenVM.KalkisYeri,
                    VarisYeri = secilenVM.VarisYeri,
                    KalkisTarihi = secilenVM.KalkisTarihi,
                    KalkisSaati = secilenVM.KalkisSaati,
                    VarisSaati = secilenVM.VarisSaati,
                    TemelFiyat = secilenVM.TemelFiyat,
                    BosKoltukSayisi = secilenVM.BosKoltukSayisi,
                    Durum = secilenVM.Durum 
                };

                YolcuBilgiForm yolcuForm = new YolcuBilgiForm(musteri);
                DialogResult result = yolcuForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    KoltukSecimForm koltukForm = new KoltukSecimForm(
                        secilenUcus,
                        musteri,
                        yolcuForm.YolcuAdSoyad,
                        yolcuForm.YolcuTCNo
                    );

                    koltukForm.ShowDialog();

                    if (koltukForm.DialogResult == DialogResult.OK)
                    {
                        MessageBox.Show("Rezervasyon tamamlandı!", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        tabControl.SelectedTab = tabRezervasyonlarim;
                        LoadRezervasyonlar();
                    }
                }
            }
        }

        private void LoadRezervasyonlar()
        {
            try
            {
                List<RezervasyonViewModel> rezervasyonlar =
                    rezervasyonManager.KullaniciRezervasyonlari(musteri.KullaniciID);

                dgvRezervasyonlar.DataSource = null;
                dgvRezervasyonlar.Columns.Clear();
                dgvRezervasyonlar.DataSource = rezervasyonlar;

                DataGridViewCheckBoxColumn chkColumn = new DataGridViewCheckBoxColumn
                {
                    HeaderText = "Seç",
                    Name = "colSecim",
                    Width = 50,
                    FalseValue = false,
                    TrueValue = true
                };
                dgvRezervasyonlar.Columns.Insert(0, chkColumn);

                dgvRezervasyonlar.ReadOnly = false;
                foreach (DataGridViewColumn col in dgvRezervasyonlar.Columns)
                {
                    if (col.Name != "colSecim")
                        col.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rezervasyonlar yüklenemedi: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadRezervasyonlar();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            cikisYapiliyor = true;
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void MusteriForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!cikisYapiliyor)
                Application.Exit();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
     
            dgvRezervasyonlar.EndEdit();

            if (dgvRezervasyonlar.Rows.Count == 0)
            {
                MessageBox.Show("İptal edilecek rezervasyon yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool secimVarMi = false;

            foreach (DataGridViewRow row in dgvRezervasyonlar.Rows)
            {

                if (row.Cells["colSecim"].Value != null && Convert.ToBoolean(row.Cells["colSecim"].Value) == true)
                {
                    secimVarMi = true;

                    RezervasyonViewModel rez = row.DataBoundItem as RezervasyonViewModel;

                    if (rez != null)
                    {
                        
                        rezervasyonManager.RezervasyonIptalEt(rez.RezervasyonID.ToString());
                    }
                }
            }

            if (!secimVarMi)
            {
                MessageBox.Show("Lütfen iptal edilecek rezervasyonu seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Seçilen rezervasyonlar iptal edildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

         
            LoadRezervasyonlar();
        }
    }
        }


