using UcakRezervasyon.Managers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UcakRezervasyon.Models;
using System.Drawing.Drawing2D;

namespace UcakRezervasyon.Forms
{
    public partial class KoltukSecimForm : Form
    {
        private Ucus ucus;
        private Musteri musteri;
        private string yolcuAdSoyad;
        private string yolcuTCNo;

        private KoltukManager koltukManager;
        private List<Koltuk> koltuklar;
        private Koltuk secilenKoltuk;

        private Panel ucakGovdePanel;

        public KoltukSecimForm(Ucus ucus, Musteri musteri, string adSoyad, string tcNo)
        {
            InitializeComponent();

            this.ucus = ucus;
            this.musteri = musteri;
            this.yolcuAdSoyad = adSoyad;
            this.yolcuTCNo = tcNo;

            koltukManager = new KoltukManager();
        }

        private void KoltukSecimForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Koltuk Seçimi - {ucus.KalkisYeri} > {ucus.VarisYeri}";
            btnDevamEt.Enabled = false;
            LoadKoltuklar();
        }

        private void LoadKoltuklar()
        {
            koltuklar = koltukManager.UcusKoltuklariniGetir(ucus.UcusID);
            DrawKoltuklar();
        }

        private void DrawKoltuklar()
        {
            koltukPanel.Controls.Clear();

            ucakGovdePanel = new Panel
            {
                Width = 520,
                BackColor = Color.White,
                Padding = new Padding(20),
                Location = new Point(
                    (koltukPanel.Width - 520) / 2,
                    20)
                
            };

            ucakGovdePanel.Paint += (s, e) =>
            {
                GraphicsPath path = new GraphicsPath();
                path.AddRoundedRectangle(
                    new Rectangle(0, 0, ucakGovdePanel.Width, ucakGovdePanel.Height),
                    80
                );
                ucakGovdePanel.Region = new Region(path);
            };

            koltukPanel.Controls.Add(ucakGovdePanel);

            int yPos = 20;

        
            Label lblBusiness = new Label
            {
                Text = "BUSINESS SINIFI",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Purple,
                AutoSize = true,
                Location = new Point(20, yPos)
            };
            ucakGovdePanel.Controls.Add(lblBusiness);
            yPos += 35;

            var business = Sirala(koltuklar.Where(k => k.KoltukTipi == "Business").ToList());
            yPos = DrawKoltukGrid(business, yPos, 2, Color.Purple);

            yPos += 40;


            Label lblEkonomi = new Label
            {
                Text = "EKONOMİ SINIFI",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DodgerBlue,
                AutoSize = true,
                Location = new Point(20, yPos)
            };
            ucakGovdePanel.Controls.Add(lblEkonomi);
            yPos += 35;

            var ekonomi = Sirala(koltuklar.Where(k => k.KoltukTipi == "Ekonomi").ToList());
            yPos = DrawKoltukGrid(ekonomi, yPos, 3, Color.DodgerBlue);

            ucakGovdePanel.Height = yPos + 20;
        }

        private int DrawKoltukGrid(List<Koltuk> koltuklar, int startY, int blok, Color renk)
        {
            int size = 50;
            int spacing = 10;
            int koridor = 40;

            int toplam = blok * 2;

            int satirGenisligi =
                (toplam * size) +
                ((toplam - 1) * spacing) +
                koridor;

            int xStart = (ucakGovdePanel.Width - satirGenisligi) / 2;
            int yPos = startY;
            int index = 0;

            while (index < koltuklar.Count)
            {
                int xPos = xStart;

                for (int i = 0; i < toplam && index < koltuklar.Count; i++)
                {
                    if (i == blok)
                        xPos += koridor;

                    Koltuk k = koltuklar[index];

                    Button btn = new Button
                    {
                        Size = new Size(size, size),
                        Location = new Point(xPos, yPos),
                        Text = k.KoltukNo,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Tag = k
                    };

                    if (k.Durum == "Bos")
                    {
                        btn.BackColor = renk;
                        btn.ForeColor = Color.White;
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.Cursor = Cursors.Hand;
                        btn.Click += BtnKoltuk_Click;
                    }
                    else
                    {
                        btn.BackColor = Color.Gray;
                        btn.Enabled = false;
                    }

                    ucakGovdePanel.Controls.Add(btn);

                    xPos += size + spacing;
                    index++;
                }

                yPos += size + spacing;
            }

            return yPos;
        }


        private List<Koltuk> Sirala(List<Koltuk> list)
        {
            return list
                .OrderBy(k => int.Parse(k.KoltukNo.Substring(0, k.KoltukNo.Length - 1)))
                .ThenBy(k => k.KoltukNo.Last())
                .ToList();
        }
        private void BtnKoltuk_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            secilenKoltuk = btn.Tag as Koltuk;

            foreach (Control c in ucakGovdePanel.Controls)
            {
                if (c is Button b && b.Enabled && b.Tag is Koltuk k)
                    b.BackColor = k.KoltukTipi == "Business" ? Color.Purple : Color.DodgerBlue;
            }

            btn.BackColor = Color.Green;
            btnDevamEt.Enabled = true;
        }

        private void BtnDevamEt_Click(object sender, EventArgs e)
        {
            if (secilenKoltuk == null) return;

            var fiyatManager = new FiyatlandirmaManager();
            var fiyat = fiyatManager.FiyatHesapla(ucus, secilenKoltuk.KoltukTipi, null);

            OdemeForm odeme = new OdemeForm(
                ucus,
                musteri,
                secilenKoltuk,
                fiyat,
                yolcuAdSoyad,
                yolcuTCNo
            );

            this.Hide();

            if (odeme.ShowDialog() == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                Show();
            }
        }
    }


    static class GraphicsPathExtensions
    {
        public static void AddRoundedRectangle(this GraphicsPath path, Rectangle rect, int radius)
        {
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
        }
    }
}
