namespace UcakRezervasyon.Forms
{
    partial class KayitForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifreTekrar = new System.Windows.Forms.Label();
            this.txtSifreTekrar = new System.Windows.Forms.TextBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblTCNo = new System.Windows.Forms.Label();
            this.txtTCNo = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(550, 60);
            this.pnlHeader.TabIndex = 0;

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 17);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(224, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Müşteri Kayıt Formu";

            // pnlContent
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.lblKullaniciAdi);
            this.pnlContent.Controls.Add(this.txtKullaniciAdi);
            this.pnlContent.Controls.Add(this.lblSifre);
            this.pnlContent.Controls.Add(this.txtSifre);
            this.pnlContent.Controls.Add(this.lblSifreTekrar);
            this.pnlContent.Controls.Add(this.txtSifreTekrar);
            this.pnlContent.Controls.Add(this.lblAdSoyad);
            this.pnlContent.Controls.Add(this.txtAd);
            this.pnlContent.Controls.Add(this.txtSoyad);
            this.pnlContent.Controls.Add(this.lblTCNo);
            this.pnlContent.Controls.Add(this.txtTCNo);
            this.pnlContent.Controls.Add(this.lblEmail);
            this.pnlContent.Controls.Add(this.txtEmail);
            this.pnlContent.Controls.Add(this.lblTelefon);
            this.pnlContent.Controls.Add(this.txtTelefon);
            this.pnlContent.Controls.Add(this.btnKaydet);
            this.pnlContent.Controls.Add(this.btnIptal);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContent.Size = new System.Drawing.Size(550, 490);
            this.pnlContent.TabIndex = 1;

            // Labels ve TextBox'lar
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblKullaniciAdi.Location = new System.Drawing.Point(20, 15);
            this.lblKullaniciAdi.Text = "Kullanıcı Adı:";

            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(20, 35);
            this.txtKullaniciAdi.Size = new System.Drawing.Size(510, 22);

            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblSifre.Location = new System.Drawing.Point(20, 70);
            this.lblSifre.Text = "Şifre:";

            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSifre.Location = new System.Drawing.Point(20, 90);
            this.txtSifre.PasswordChar = '•';
            this.txtSifre.Size = new System.Drawing.Size(510, 22);

            this.lblSifreTekrar.AutoSize = true;
            this.lblSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSifreTekrar.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblSifreTekrar.Location = new System.Drawing.Point(20, 125);
            this.lblSifreTekrar.Text = "Şifre Tekrar:";

            this.txtSifreTekrar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSifreTekrar.Location = new System.Drawing.Point(20, 145);
            this.txtSifreTekrar.PasswordChar = '•';
            this.txtSifreTekrar.Size = new System.Drawing.Size(510, 22);

            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdSoyad.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblAdSoyad.Location = new System.Drawing.Point(20, 180);
            this.lblAdSoyad.Text = "Ad Soyad:";

            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAd.Location = new System.Drawing.Point(20, 200);
            this.txtAd.Size = new System.Drawing.Size(245, 22);

            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSoyad.Location = new System.Drawing.Point(285, 200);
            this.txtSoyad.Size = new System.Drawing.Size(245, 22);

            this.lblTCNo.AutoSize = true;
            this.lblTCNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTCNo.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblTCNo.Location = new System.Drawing.Point(20, 235);
            this.lblTCNo.Text = "TC No:";

            this.txtTCNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTCNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTCNo.Location = new System.Drawing.Point(20, 255);
            this.txtTCNo.MaxLength = 11;
            this.txtTCNo.Size = new System.Drawing.Size(510, 22);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblEmail.Location = new System.Drawing.Point(20, 290);
            this.lblEmail.Text = "Email:";

            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(20, 310);
            this.txtEmail.Size = new System.Drawing.Size(510, 22);

            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblTelefon.Location = new System.Drawing.Point(20, 345);
            this.lblTelefon.Text = "Telefon:";

            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTelefon.Location = new System.Drawing.Point(20, 365);
            this.txtTelefon.MaxLength = 15;
            this.txtTelefon.Size = new System.Drawing.Size(510, 22);

            // Butonlar
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(20, 420);
            this.btnKaydet.Size = new System.Drawing.Size(240, 40);
            this.btnKaydet.TabIndex = 16;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnIptal.FlatAppearance.BorderSize = 0;
            this.btnIptal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIptal.ForeColor = System.Drawing.Color.White;
            this.btnIptal.Location = new System.Drawing.Point(290, 420);
            this.btnIptal.Size = new System.Drawing.Size(240, 40);
            this.btnIptal.TabIndex = 17;
            this.btnIptal.Text = "İPTAL";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);

            // KayitForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(550, 550);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KayitForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Müşteri Kaydı";
            this.Load += new System.EventHandler(this.KayitForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifreTekrar;
        private System.Windows.Forms.TextBox txtSifreTekrar;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTCNo;
        private System.Windows.Forms.TextBox txtTCNo;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}