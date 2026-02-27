namespace UcakRezervasyon.Forms
{
    partial class OdemeForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpUcusDetay = new System.Windows.Forms.GroupBox();
            this.lblIndirimDetay = new System.Windows.Forms.Label();
            this.lblSezonDetay = new System.Windows.Forms.Label();
            this.lblSinfDetay = new System.Windows.Forms.Label();
            this.lblSureDetay = new System.Windows.Forms.Label();
            this.lblDolulukDetay = new System.Windows.Forms.Label();
            this.lblTutar = new System.Windows.Forms.Label();
            this.lblKoltuk = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblGuzergah = new System.Windows.Forms.Label();
            this.grpOdeme = new System.Windows.Forms.GroupBox();
            this.mskCVV = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.mskSKT = new System.Windows.Forms.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.mskKartNo = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtKartSahibi = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpKupon = new System.Windows.Forms.GroupBox();
            this.lblKuponDurum = new System.Windows.Forms.Label();
            this.btnKuponUygula = new System.Windows.Forms.Button();
            this.txtKuponKodu = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnOdemeYap = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpUcusDetay.SuspendLayout();
            this.grpOdeme.SuspendLayout();
            this.grpKupon.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(820, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(209, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Güvenli Ödeme Yap";
            // 
            // grpUcusDetay
            // 
            this.grpUcusDetay.Controls.Add(this.lblIndirimDetay);
            this.grpUcusDetay.Controls.Add(this.lblSezonDetay);
            this.grpUcusDetay.Controls.Add(this.lblSinfDetay);
            this.grpUcusDetay.Controls.Add(this.lblSureDetay);
            this.grpUcusDetay.Controls.Add(this.lblDolulukDetay);
            this.grpUcusDetay.Controls.Add(this.lblTutar);
            this.grpUcusDetay.Controls.Add(this.lblKoltuk);
            this.grpUcusDetay.Controls.Add(this.lblTarih);
            this.grpUcusDetay.Controls.Add(this.lblGuzergah);
            this.grpUcusDetay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpUcusDetay.Location = new System.Drawing.Point(25, 80);
            this.grpUcusDetay.Name = "grpUcusDetay";
            this.grpUcusDetay.Size = new System.Drawing.Size(370, 310);
            this.grpUcusDetay.TabIndex = 1;
            this.grpUcusDetay.TabStop = false;
            this.grpUcusDetay.Text = "Uçuş ve Fiyatlandırma Bilgileri";
            // 
            // lblIndirimDetay
            // 
            this.lblIndirimDetay.AutoSize = true;
            this.lblIndirimDetay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIndirimDetay.ForeColor = System.Drawing.Color.Crimson;
            this.lblIndirimDetay.Location = new System.Drawing.Point(15, 235);
            this.lblIndirimDetay.Name = "lblIndirimDetay";
            this.lblIndirimDetay.Size = new System.Drawing.Size(0, 20);
            this.lblIndirimDetay.TabIndex = 8;
            // 
            // lblSezonDetay
            // 
            this.lblSezonDetay.AutoSize = true;
            this.lblSezonDetay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSezonDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSezonDetay.Location = new System.Drawing.Point(15, 205);
            this.lblSezonDetay.Name = "lblSezonDetay";
            this.lblSezonDetay.Size = new System.Drawing.Size(44, 19);
            this.lblSezonDetay.TabIndex = 7;
            this.lblSezonDetay.Text = "Sezon";
            // 
            // lblSinfDetay
            // 
            this.lblSinfDetay.AutoSize = true;
            this.lblSinfDetay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSinfDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSinfDetay.Location = new System.Drawing.Point(15, 180);
            this.lblSinfDetay.Name = "lblSinfDetay";
            this.lblSinfDetay.Size = new System.Drawing.Size(34, 19);
            this.lblSinfDetay.TabIndex = 6;
            this.lblSinfDetay.Text = "Sınıf";
            // 
            // lblSureDetay
            // 
            this.lblSureDetay.AutoSize = true;
            this.lblSureDetay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSureDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSureDetay.Location = new System.Drawing.Point(15, 155);
            this.lblSureDetay.Name = "lblSureDetay";
            this.lblSureDetay.Size = new System.Drawing.Size(73, 19);
            this.lblSureDetay.TabIndex = 5;
            this.lblSureDetay.Text = "Kalan Süre";
            // 
            // lblDolulukDetay
            // 
            this.lblDolulukDetay.AutoSize = true;
            this.lblDolulukDetay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDolulukDetay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblDolulukDetay.Location = new System.Drawing.Point(15, 130);
            this.lblDolulukDetay.Name = "lblDolulukDetay";
            this.lblDolulukDetay.Size = new System.Drawing.Size(55, 19);
            this.lblDolulukDetay.TabIndex = 4;
            this.lblDolulukDetay.Text = "Doluluk";
            // 
            // lblTutar
            // 
            this.lblTutar.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTutar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(104)))), ((int)(((byte)(113)))));
            this.lblTutar.Location = new System.Drawing.Point(6, 265);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(358, 40);
            this.lblTutar.TabIndex = 3;
            this.lblTutar.Text = "Toplam: 0,00 TL";
            this.lblTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblKoltuk
            // 
            this.lblKoltuk.AutoSize = true;
            this.lblKoltuk.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKoltuk.Location = new System.Drawing.Point(15, 95);
            this.lblKoltuk.Name = "lblKoltuk";
            this.lblKoltuk.Size = new System.Drawing.Size(48, 19);
            this.lblKoltuk.TabIndex = 2;
            this.lblKoltuk.Text = "Koltuk";
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTarih.Location = new System.Drawing.Point(15, 65);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(36, 19);
            this.lblTarih.TabIndex = 1;
            this.lblTarih.Text = "Tarih";
            // 
            // lblGuzergah
            // 
            this.lblGuzergah.AutoSize = true;
            this.lblGuzergah.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblGuzergah.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.lblGuzergah.Location = new System.Drawing.Point(15, 30);
            this.lblGuzergah.Name = "lblGuzergah";
            this.lblGuzergah.Size = new System.Drawing.Size(148, 21);
            this.lblGuzergah.TabIndex = 0;
            this.lblGuzergah.Text = "Kalkış -> Varış";
            // 
            // grpOdeme
            // 
            this.grpOdeme.Controls.Add(this.mskCVV);
            this.grpOdeme.Controls.Add(this.label4);
            this.grpOdeme.Controls.Add(this.mskSKT);
            this.grpOdeme.Controls.Add(this.label3);
            this.grpOdeme.Controls.Add(this.mskKartNo);
            this.grpOdeme.Controls.Add(this.label2);
            this.grpOdeme.Controls.Add(this.txtKartSahibi);
            this.grpOdeme.Controls.Add(this.label1);
            this.grpOdeme.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpOdeme.Location = new System.Drawing.Point(420, 80);
            this.grpOdeme.Name = "grpOdeme";
            this.grpOdeme.Size = new System.Drawing.Size(375, 210);
            this.grpOdeme.TabIndex = 2;
            this.grpOdeme.TabStop = false;
            this.grpOdeme.Text = "Kart Bilgileri";
            // 
            // mskCVV
            // 
            this.mskCVV.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskCVV.Location = new System.Drawing.Point(265, 160);
            this.mskCVV.Mask = "000";
            this.mskCVV.Name = "mskCVV";
            this.mskCVV.Size = new System.Drawing.Size(60, 25);
            this.mskCVV.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.Location = new System.Drawing.Point(265, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "CVV:";
            // 
            // mskSKT
            // 
            this.mskSKT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskSKT.Location = new System.Drawing.Point(20, 160);
            this.mskSKT.Mask = "00/00";
            this.mskSKT.Name = "mskSKT";
            this.mskSKT.Size = new System.Drawing.Size(100, 25);
            this.mskSKT.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.Location = new System.Drawing.Point(20, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "SKT:";
            // 
            // mskKartNo
            // 
            this.mskKartNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskKartNo.Location = new System.Drawing.Point(20, 100);
            this.mskKartNo.Mask = "0000 0000 0000 0000";
            this.mskKartNo.Name = "mskKartNo";
            this.mskKartNo.Size = new System.Drawing.Size(335, 25);
            this.mskKartNo.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.Location = new System.Drawing.Point(20, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Kart Numarası:";
            // 
            // txtKartSahibi
            // 
            this.txtKartSahibi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKartSahibi.Location = new System.Drawing.Point(20, 45);
            this.txtKartSahibi.Name = "txtKartSahibi";
            this.txtKartSahibi.Size = new System.Drawing.Size(335, 25);
            this.txtKartSahibi.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Location = new System.Drawing.Point(20, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kart Sahibi:";
            // 
            // grpKupon
            // 
            this.grpKupon.Controls.Add(this.lblKuponDurum);
            this.grpKupon.Controls.Add(this.btnKuponUygula);
            this.grpKupon.Controls.Add(this.txtKuponKodu);
            this.grpKupon.Controls.Add(this.label5);
            this.grpKupon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpKupon.Location = new System.Drawing.Point(420, 305);
            this.grpKupon.Name = "grpKupon";
            this.grpKupon.Size = new System.Drawing.Size(375, 85);
            this.grpKupon.TabIndex = 3;
            this.grpKupon.TabStop = false;
            this.grpKupon.Text = "İndirim Kuponu";
            // 
            // lblKuponDurum
            // 
            this.lblKuponDurum.AutoSize = true;
            this.lblKuponDurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKuponDurum.Location = new System.Drawing.Point(110, 60);
            this.lblKuponDurum.Name = "lblKuponDurum";
            this.lblKuponDurum.Size = new System.Drawing.Size(0, 15);
            this.lblKuponDurum.TabIndex = 3;
            // 
            // btnKuponUygula
            // 
            this.btnKuponUygula.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnKuponUygula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKuponUygula.ForeColor = System.Drawing.Color.White;
            this.btnKuponUygula.Location = new System.Drawing.Point(255, 30);
            this.btnKuponUygula.Name = "btnKuponUygula";
            this.btnKuponUygula.Size = new System.Drawing.Size(100, 30);
            this.btnKuponUygula.TabIndex = 2;
            this.btnKuponUygula.Text = "UYGULA";
            this.btnKuponUygula.Click += new System.EventHandler(this.btnKuponUygula_Click);
            // 
            // txtKuponKodu
            // 
            this.txtKuponKodu.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtKuponKodu.Location = new System.Drawing.Point(110, 32);
            this.txtKuponKodu.Name = "txtKuponKodu";
            this.txtKuponKodu.Size = new System.Drawing.Size(130, 25);
            this.txtKuponKodu.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.Location = new System.Drawing.Point(20, 37);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Kupon Kodu:";
            // 
            // btnOdemeYap
            // 
            this.btnOdemeYap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnOdemeYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeYap.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnOdemeYap.ForeColor = System.Drawing.Color.White;
            this.btnOdemeYap.Location = new System.Drawing.Point(25, 410);
            this.btnOdemeYap.Name = "btnOdemeYap";
            this.btnOdemeYap.Size = new System.Drawing.Size(770, 50);
            this.btnOdemeYap.TabIndex = 4;
            this.btnOdemeYap.Text = "ÖDEMEYİ TAMAMLA";
            this.btnOdemeYap.Click += new System.EventHandler(this.BtnOdeme_Click);
            // 
            // OdemeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(820, 485);
            this.Controls.Add(this.btnOdemeYap);
            this.Controls.Add(this.grpKupon);
            this.Controls.Add(this.grpOdeme);
            this.Controls.Add(this.grpUcusDetay);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "OdemeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Güvenli Ödeme";
            this.Load += new System.EventHandler(this.OdemeForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpUcusDetay.ResumeLayout(false);
            this.grpUcusDetay.PerformLayout();
            this.grpOdeme.ResumeLayout(false);
            this.grpOdeme.PerformLayout();
            this.grpKupon.ResumeLayout(false);
            this.grpKupon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpUcusDetay;
        private System.Windows.Forms.Label lblGuzergah;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label lblKoltuk;
        private System.Windows.Forms.Label lblDolulukDetay;
        private System.Windows.Forms.Label lblSureDetay;
        private System.Windows.Forms.Label lblSinfDetay;
        private System.Windows.Forms.Label lblSezonDetay;
        private System.Windows.Forms.Label lblIndirimDetay;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.GroupBox grpOdeme;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKartSahibi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MaskedTextBox mskKartNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox mskSKT;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox mskCVV;
        private System.Windows.Forms.GroupBox grpKupon;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtKuponKodu;
        private System.Windows.Forms.Button btnKuponUygula;
        private System.Windows.Forms.Label lblKuponDurum;
        private System.Windows.Forms.Button btnOdemeYap;
    }
}