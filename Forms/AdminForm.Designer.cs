namespace UcakRezervasyon.Forms
{
    partial class AdminForm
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
            this.tabKuponIslemleri = new System.Windows.Forms.TabControl();
            this.tabUcusListesi = new System.Windows.Forms.TabPage();
            this.dgvUcuslar = new System.Windows.Forms.DataGridView();
            this.btnYenile = new System.Windows.Forms.Button();
            this.tabUcusEkle = new System.Windows.Forms.TabPage();
            this.panelEkle = new System.Windows.Forms.Panel();
            this.grpUcusDetay = new System.Windows.Forms.GroupBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.numFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.dtpVarisSaat = new System.Windows.Forms.DateTimePicker();
            this.lblVarisSaat = new System.Windows.Forms.Label();
            this.dtpSaat = new System.Windows.Forms.DateTimePicker();
            this.lblSaat = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.lblTarih = new System.Windows.Forms.Label();
            this.cmbVaris = new System.Windows.Forms.ComboBox();
            this.lblVaris = new System.Windows.Forms.Label();
            this.cmbKalkis = new System.Windows.Forms.ComboBox();
            this.lblKalkis = new System.Windows.Forms.Label();
            this.cmbUcak = new System.Windows.Forms.ComboBox();
            this.lblUcak = new System.Windows.Forms.Label();
            this.txtUcusNo = new System.Windows.Forms.TextBox();
            this.lblUcusNo = new System.Windows.Forms.Label();
            this.tabUcakTanimla = new System.Windows.Forms.TabPage();
            this.grpUcakTanimla = new System.Windows.Forms.GroupBox();
            this.btnUcakKaydet = new System.Windows.Forms.Button();
            this.numEkonomi = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.numBusiness = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtUcakKodu = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvRezervasyonlar = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.grpKuponDetay = new System.Windows.Forms.GroupBox();
            this.btnKuponKaydet = new System.Windows.Forms.Button();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.numIndirim = new System.Windows.Forms.NumericUpDown();
            this.txtKuponKodu = new System.Windows.Forms.TextBox();
            this.chkAktif = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Button();

            this.tabKuponIslemleri.SuspendLayout();
            this.tabUcusListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUcuslar)).BeginInit();
            this.tabUcusEkle.SuspendLayout();
            this.panelEkle.SuspendLayout();
            this.grpUcusDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFiyat)).BeginInit();
            this.tabUcakTanimla.SuspendLayout();
            this.grpUcakTanimla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEkonomi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBusiness)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervasyonlar)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.grpKuponDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIndirim)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // HEADER PANELİ - Modern Gradient Tasarım
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.btnCikis);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 75);
            this.pnlHeader.TabIndex = 0;

            // BAŞLIK
            this.lblTitle.AutoSize = false;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = " Admin Paneli";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ÇIKIS BUTONU
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(1050, 17);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(130, 41);
            this.btnCikis.TabIndex = 1;
            this.btnCikis.Text = " Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            // TAB CONTROL
            this.tabKuponIslemleri.Controls.Add(this.tabUcusListesi);
            this.tabKuponIslemleri.Controls.Add(this.tabUcusEkle);
            this.tabKuponIslemleri.Controls.Add(this.tabUcakTanimla);
            this.tabKuponIslemleri.Controls.Add(this.tabPage1);
            this.tabKuponIslemleri.Controls.Add(this.tabPage2);
            this.tabKuponIslemleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabKuponIslemleri.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabKuponIslemleri.Location = new System.Drawing.Point(0, 75);
            this.tabKuponIslemleri.Name = "tabKuponIslemleri";
            this.tabKuponIslemleri.SelectedIndex = 0;
            this.tabKuponIslemleri.Size = new System.Drawing.Size(1200, 625);
            this.tabKuponIslemleri.TabIndex = 2;
            this.tabKuponIslemleri.Padding = new System.Drawing.Point(10, 10);

            // ========== UÇUŞ LİSTESİ SEKMESİ ==========
            this.tabUcusListesi.Controls.Add(this.dgvUcuslar);
            this.tabUcusListesi.Controls.Add(this.btnYenile);
            this.tabUcusListesi.Location = new System.Drawing.Point(4, 26);
            this.tabUcusListesi.Name = "tabUcusListesi";
            this.tabUcusListesi.Padding = new System.Windows.Forms.Padding(15);
            this.tabUcusListesi.Size = new System.Drawing.Size(1192, 595);
            this.tabUcusListesi.TabIndex = 0;
            this.tabUcusListesi.Text = " Uçuş Listesi";
            this.tabUcusListesi.UseVisualStyleBackColor = true;
            this.tabUcusListesi.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // DATA GRID VIEW - UÇUŞLAR
            this.dgvUcuslar.AllowUserToAddRows = false;
            this.dgvUcuslar.AllowUserToDeleteRows = false;
            this.dgvUcuslar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUcuslar.BackgroundColor = System.Drawing.Color.White;
            this.dgvUcuslar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUcuslar.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvUcuslar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUcuslar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvUcuslar.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvUcuslar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUcuslar.Location = new System.Drawing.Point(15, 15);
            this.dgvUcuslar.Name = "dgvUcuslar";
            this.dgvUcuslar.ReadOnly = true;
            this.dgvUcuslar.RowHeadersVisible = false;
            this.dgvUcuslar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUcuslar.Size = new System.Drawing.Size(1162, 524);
            this.dgvUcuslar.TabIndex = 0;
            this.dgvUcuslar.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
            this.dgvUcuslar.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(174, 214, 241);
            this.dgvUcuslar.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            // YENİLE BUTONU
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnYenile.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(15, 539);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(1162, 41);
            this.btnYenile.TabIndex = 1;
            this.btnYenile.Text = " YENİLE";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            // ========== UÇUŞ EKLE SEKMESİ ==========
            this.tabUcusEkle.Controls.Add(this.panelEkle);
            this.tabUcusEkle.Location = new System.Drawing.Point(4, 26);
            this.tabUcusEkle.Name = "tabUcusEkle";
            this.tabUcusEkle.Padding = new System.Windows.Forms.Padding(15);
            this.tabUcusEkle.Size = new System.Drawing.Size(1192, 595);
            this.tabUcusEkle.TabIndex = 1;
            this.tabUcusEkle.Text = " Uçuş Ekle";
            this.tabUcusEkle.UseVisualStyleBackColor = true;
            this.tabUcusEkle.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // PANEL EKLE
            this.panelEkle.BackColor = System.Drawing.Color.White;
            this.panelEkle.Controls.Add(this.grpUcusDetay);
            this.panelEkle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelEkle.Location = new System.Drawing.Point(15, 15);
            this.panelEkle.Name = "panelEkle";
            this.panelEkle.Padding = new System.Windows.Forms.Padding(40);
            this.panelEkle.Size = new System.Drawing.Size(1162, 565);
            this.panelEkle.TabIndex = 0;

            // GRUP - UÇUŞ DETAY
            this.grpUcusDetay.Controls.Add(this.btnKaydet);
            this.grpUcusDetay.Controls.Add(this.numFiyat);
            this.grpUcusDetay.Controls.Add(this.lblFiyat);
            this.grpUcusDetay.Controls.Add(this.dtpVarisSaat);
            this.grpUcusDetay.Controls.Add(this.lblVarisSaat);
            this.grpUcusDetay.Controls.Add(this.dtpSaat);
            this.grpUcusDetay.Controls.Add(this.lblSaat);
            this.grpUcusDetay.Controls.Add(this.dtpTarih);
            this.grpUcusDetay.Controls.Add(this.lblTarih);
            this.grpUcusDetay.Controls.Add(this.cmbVaris);
            this.grpUcusDetay.Controls.Add(this.lblVaris);
            this.grpUcusDetay.Controls.Add(this.cmbKalkis);
            this.grpUcusDetay.Controls.Add(this.lblKalkis);
            this.grpUcusDetay.Controls.Add(this.cmbUcak);
            this.grpUcusDetay.Controls.Add(this.lblUcak);
            this.grpUcusDetay.Controls.Add(this.txtUcusNo);
            this.grpUcusDetay.Controls.Add(this.lblUcusNo);
            this.grpUcusDetay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpUcusDetay.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.grpUcusDetay.Location = new System.Drawing.Point(280, 40);
            this.grpUcusDetay.Name = "grpUcusDetay";
            this.grpUcusDetay.Size = new System.Drawing.Size(600, 485);
            this.grpUcusDetay.TabIndex = 0;
            this.grpUcusDetay.TabStop = false;
            this.grpUcusDetay.Text = "Yeni Uçuş Bilgileri";

            // UÇUŞ NO
            this.lblUcusNo.AutoSize = true;
            this.lblUcusNo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUcusNo.Location = new System.Drawing.Point(50, 33);
            this.lblUcusNo.Name = "lblUcusNo";
            this.lblUcusNo.Size = new System.Drawing.Size(64, 19);
            this.lblUcusNo.TabIndex = 0;
            this.lblUcusNo.Text = "Uçuş No:";

            this.txtUcusNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUcusNo.Location = new System.Drawing.Point(200, 30);
            this.txtUcusNo.Name = "txtUcusNo";
            this.txtUcusNo.Size = new System.Drawing.Size(300, 26);
            this.txtUcusNo.TabIndex = 1;
            this.txtUcusNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // UÇAK SEÇİMİ
            this.lblUcak.AutoSize = true;
            this.lblUcak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUcak.Location = new System.Drawing.Point(50, 78);
            this.lblUcak.Name = "lblUcak";
            this.lblUcak.Size = new System.Drawing.Size(42, 19);
            this.lblUcak.TabIndex = 2;
            this.lblUcak.Text = "Uçak:";

            this.cmbUcak.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUcak.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUcak.FormattingEnabled = true;
            this.cmbUcak.Location = new System.Drawing.Point(200, 75);
            this.cmbUcak.Name = "cmbUcak";
            this.cmbUcak.Size = new System.Drawing.Size(300, 26);
            this.cmbUcak.TabIndex = 3;

            // KALKIŞ YERİ
            this.lblKalkis.AutoSize = true;
            this.lblKalkis.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKalkis.Location = new System.Drawing.Point(50, 123);
            this.lblKalkis.Name = "lblKalkis";
            this.lblKalkis.Size = new System.Drawing.Size(72, 19);
            this.lblKalkis.TabIndex = 4;
            this.lblKalkis.Text = "Kalkış Yeri:";

            this.cmbKalkis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKalkis.FormattingEnabled = true;
            this.cmbKalkis.Items.AddRange(new object[] {
            "İstanbul", "Ankara", "İzmir", "Antalya", "Adana", "Trabzon", "Gaziantep", "Bodrum", "Dalaman"});
            this.cmbKalkis.Location = new System.Drawing.Point(200, 120);
            this.cmbKalkis.Name = "cmbKalkis";
            this.cmbKalkis.Size = new System.Drawing.Size(300, 26);
            this.cmbKalkis.TabIndex = 5;

            // VARIŞ YERİ
            this.lblVaris.AutoSize = true;
            this.lblVaris.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVaris.Location = new System.Drawing.Point(50, 168);
            this.lblVaris.Name = "lblVaris";
            this.lblVaris.Size = new System.Drawing.Size(67, 19);
            this.lblVaris.TabIndex = 6;
            this.lblVaris.Text = "Varış Yeri:";

            this.cmbVaris.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbVaris.FormattingEnabled = true;
            this.cmbVaris.Items.AddRange(new object[] {
            "İstanbul", "Ankara", "İzmir", "Antalya", "Adana", "Trabzon", "Gaziantep", "Bodrum", "Dalaman"});
            this.cmbVaris.Location = new System.Drawing.Point(200, 165);
            this.cmbVaris.Name = "cmbVaris";
            this.cmbVaris.Size = new System.Drawing.Size(300, 26);
            this.cmbVaris.TabIndex = 7;

            // KALKIŞ TARİHİ
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTarih.Location = new System.Drawing.Point(50, 213);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(81, 19);
            this.lblTarih.TabIndex = 8;
            this.lblTarih.Text = "Kalkış Tarihi:";

            this.dtpTarih.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTarih.Location = new System.Drawing.Point(200, 210);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(300, 26);
            this.dtpTarih.TabIndex = 9;

            // KALKIŞ SAATİ
            this.lblSaat.AutoSize = true;
            this.lblSaat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSaat.Location = new System.Drawing.Point(50, 258);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(79, 19);
            this.lblSaat.TabIndex = 10;
            this.lblSaat.Text = "Kalkış Saati:";

            this.dtpSaat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpSaat.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpSaat.Location = new System.Drawing.Point(200, 255);
            this.dtpSaat.Name = "dtpSaat";
            this.dtpSaat.ShowUpDown = true;
            this.dtpSaat.Size = new System.Drawing.Size(300, 26);
            this.dtpSaat.TabIndex = 11;

            // VARIŞ SAATİ
            this.lblVarisSaat.AutoSize = true;
            this.lblVarisSaat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVarisSaat.Location = new System.Drawing.Point(50, 303);
            this.lblVarisSaat.Name = "lblVarisSaat";
            this.lblVarisSaat.Size = new System.Drawing.Size(74, 19);
            this.lblVarisSaat.TabIndex = 12;
            this.lblVarisSaat.Text = "Varış Saati:";

            this.dtpVarisSaat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpVarisSaat.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpVarisSaat.Location = new System.Drawing.Point(200, 300);
            this.dtpVarisSaat.Name = "dtpVarisSaat";
            this.dtpVarisSaat.ShowUpDown = true;
            this.dtpVarisSaat.Size = new System.Drawing.Size(300, 26);
            this.dtpVarisSaat.TabIndex = 13;

            // FİYAT
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFiyat.Location = new System.Drawing.Point(50, 347);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(106, 19);
            this.lblFiyat.TabIndex = 14;
            this.lblFiyat.Text = "Temel Fiyat (TL):";

            this.numFiyat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numFiyat.Location = new System.Drawing.Point(200, 345);
            this.numFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numFiyat.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numFiyat.Name = "numFiyat";
            this.numFiyat.Size = new System.Drawing.Size(300, 26);
            this.numFiyat.TabIndex = 15;
            this.numFiyat.Value = new decimal(new int[] { 500, 0, 0, 0 });

            // KAYDET BUTONU
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(200, 410);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(300, 45);
            this.btnKaydet.TabIndex = 16;
            this.btnKaydet.Text = " KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // ========== UÇAK TANIMLAMA SEKMESİ ==========
            this.tabUcakTanimla.Controls.Add(this.grpUcakTanimla);
            this.tabUcakTanimla.Location = new System.Drawing.Point(4, 26);
            this.tabUcakTanimla.Name = "tabUcakTanimla";
            this.tabUcakTanimla.Padding = new System.Windows.Forms.Padding(15);
            this.tabUcakTanimla.Size = new System.Drawing.Size(1192, 595);
            this.tabUcakTanimla.TabIndex = 4;
            this.tabUcakTanimla.Text = " Uçak Tanımlama";
            this.tabUcakTanimla.UseVisualStyleBackColor = true;
            this.tabUcakTanimla.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // GRUP - UÇAK TANIMLAMA
            this.grpUcakTanimla.Controls.Add(this.btnUcakKaydet);
            this.grpUcakTanimla.Controls.Add(this.numEkonomi);
            this.grpUcakTanimla.Controls.Add(this.label8);
            this.grpUcakTanimla.Controls.Add(this.numBusiness);
            this.grpUcakTanimla.Controls.Add(this.label7);
            this.grpUcakTanimla.Controls.Add(this.txtModel);
            this.grpUcakTanimla.Controls.Add(this.label6);
            this.grpUcakTanimla.Controls.Add(this.txtUcakKodu);
            this.grpUcakTanimla.Controls.Add(this.label5);
            this.grpUcakTanimla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpUcakTanimla.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.grpUcakTanimla.Location = new System.Drawing.Point(300, 80);
            this.grpUcakTanimla.Name = "grpUcakTanimla";
            this.grpUcakTanimla.Size = new System.Drawing.Size(600, 350);
            this.grpUcakTanimla.TabIndex = 0;
            this.grpUcakTanimla.TabStop = false;
            this.grpUcakTanimla.Text = "Yeni Uçak Ekle";

            // UÇAK KODU
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.Location = new System.Drawing.Point(50, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(155, 19);
            this.label5.TabIndex = 0;
            this.label5.Text = "Uçak Kodu (Kuyruk No):";

            this.txtUcakKodu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUcakKodu.Location = new System.Drawing.Point(230, 50);
            this.txtUcakKodu.Name = "txtUcakKodu";
            this.txtUcakKodu.Size = new System.Drawing.Size(300, 26);
            this.txtUcakKodu.TabIndex = 1;
            this.txtUcakKodu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // MODEL
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label6.Location = new System.Drawing.Point(50, 103);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 19);
            this.label6.TabIndex = 2;
            this.label6.Text = "Model:";

            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtModel.Location = new System.Drawing.Point(230, 100);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(300, 26);
            this.txtModel.TabIndex = 3;
            this.txtModel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // BUSINESS KAPASİTESİ
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label7.Location = new System.Drawing.Point(50, 152);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(171, 19);
            this.label7.TabIndex = 4;
            this.label7.Text = "Business Koltuk Kapasitesi:";

            this.numBusiness.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numBusiness.Location = new System.Drawing.Point(230, 150);
            this.numBusiness.Name = "numBusiness";
            this.numBusiness.Size = new System.Drawing.Size(300, 26);
            this.numBusiness.TabIndex = 5;

            // EKONOMİ KAPASİTESİ
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label8.Location = new System.Drawing.Point(50, 202);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(172, 19);
            this.label8.TabIndex = 6;
            this.label8.Text = "Ekonomi Koltuk Kapasitesi:";

            this.numEkonomi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numEkonomi.Location = new System.Drawing.Point(230, 200);
            this.numEkonomi.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numEkonomi.Name = "numEkonomi";
            this.numEkonomi.Size = new System.Drawing.Size(300, 26);
            this.numEkonomi.TabIndex = 7;

            // UÇAK KAYDET BUTONU
            this.btnUcakKaydet.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnUcakKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUcakKaydet.FlatAppearance.BorderSize = 0;
            this.btnUcakKaydet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnUcakKaydet.ForeColor = System.Drawing.Color.White;
            this.btnUcakKaydet.Location = new System.Drawing.Point(230, 270);
            this.btnUcakKaydet.Name = "btnUcakKaydet";
            this.btnUcakKaydet.Size = new System.Drawing.Size(300, 50);
            this.btnUcakKaydet.TabIndex = 8;
            this.btnUcakKaydet.Text = " UÇAK EKLE";
            this.btnUcakKaydet.UseVisualStyleBackColor = false;
            this.btnUcakKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUcakKaydet.Click += new System.EventHandler(this.btnUcakKaydet_Click);

            // ========== REZERVASYON LİSTESİ SEKMESİ ==========
            this.tabPage1.Controls.Add(this.dgvRezervasyonlar);
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(15);
            this.tabPage1.Size = new System.Drawing.Size(1192, 595);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = " Rezervasyon Listesi";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            // DATA GRID VIEW - REZERVASYONLAR
            this.dgvRezervasyonlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvRezervasyonlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRezervasyonlar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvRezervasyonlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRezervasyonlar.Location = new System.Drawing.Point(15, 15);
            this.dgvRezervasyonlar.Name = "dgvRezervasyonlar";
            this.dgvRezervasyonlar.RowHeadersVisible = false;
            this.dgvRezervasyonlar.Size = new System.Drawing.Size(1162, 565);
            this.dgvRezervasyonlar.TabIndex = 0;
            this.dgvRezervasyonlar.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);

            // ========== KUPON İŞLEMLERİ SEKMESİ ==========
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.tabPage2.Controls.Add(this.grpKuponDetay);
            this.tabPage2.Location = new System.Drawing.Point(4, 26);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(15);
            this.tabPage2.Size = new System.Drawing.Size(1192, 595);
            this.tabPage2.TabIndex = 3;
            this.tabPage2.Text = " Kupon İşlemleri";

            // GRUP - KUPON DETAY
            this.grpKuponDetay.Controls.Add(this.btnKuponKaydet);
            this.grpKuponDetay.Controls.Add(this.dtpBitis);
            this.grpKuponDetay.Controls.Add(this.dtpBaslangic);
            this.grpKuponDetay.Controls.Add(this.numIndirim);
            this.grpKuponDetay.Controls.Add(this.txtKuponKodu);
            this.grpKuponDetay.Controls.Add(this.chkAktif);
            this.grpKuponDetay.Controls.Add(this.label4);
            this.grpKuponDetay.Controls.Add(this.label3);
            this.grpKuponDetay.Controls.Add(this.label2);
            this.grpKuponDetay.Controls.Add(this.label1);
            this.grpKuponDetay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpKuponDetay.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.grpKuponDetay.Location = new System.Drawing.Point(290, 80);
            this.grpKuponDetay.Name = "grpKuponDetay";
            this.grpKuponDetay.Size = new System.Drawing.Size(600, 420);
            this.grpKuponDetay.TabIndex = 10;
            this.grpKuponDetay.TabStop = false;
            this.grpKuponDetay.Text = "Yeni Kupon Tanımla";

            // KUPON KODU
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Location = new System.Drawing.Point(50, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kupon Kodu:";

            this.txtKuponKodu.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtKuponKodu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKuponKodu.Location = new System.Drawing.Point(230, 50);
            this.txtKuponKodu.MaxLength = 20;
            this.txtKuponKodu.Name = "txtKuponKodu";
            this.txtKuponKodu.Size = new System.Drawing.Size(300, 26);
            this.txtKuponKodu.TabIndex = 5;
            this.txtKuponKodu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // İNDİRİM ORANI
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.Location = new System.Drawing.Point(50, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "İndirim Oranı (%):";

            this.numIndirim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numIndirim.Location = new System.Drawing.Point(230, 100);
            this.numIndirim.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numIndirim.Name = "numIndirim";
            this.numIndirim.Size = new System.Drawing.Size(300, 26);
            this.numIndirim.TabIndex = 6;
            this.numIndirim.Value = new decimal(new int[] { 10, 0, 0, 0 });

            // BAŞLANGIÇ TARİHİ
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.Location = new System.Drawing.Point(50, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Başlangıç Tarihi:";

            this.dtpBaslangic.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpBaslangic.Location = new System.Drawing.Point(230, 150);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(300, 26);
            this.dtpBaslangic.TabIndex = 7;

            // BİTİŞ TARİHİ
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.Location = new System.Drawing.Point(50, 205);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "Bitiş Tarihi:";

            this.dtpBitis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpBitis.Location = new System.Drawing.Point(230, 200);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(300, 26);
            this.dtpBitis.TabIndex = 8;

            // AKTİF CHECKBOX
            this.chkAktif.AutoSize = true;
            this.chkAktif.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAktif.Location = new System.Drawing.Point(230, 250);
            this.chkAktif.Name = "chkAktif";
            this.chkAktif.Size = new System.Drawing.Size(168, 23);
            this.chkAktif.TabIndex = 4;
            this.chkAktif.Text = "Kuponu hemen aktif et";
            this.chkAktif.UseVisualStyleBackColor = true;

            // KUPON KAYDET BUTONU
            this.btnKuponKaydet.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnKuponKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKuponKaydet.FlatAppearance.BorderSize = 0;
            this.btnKuponKaydet.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKuponKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKuponKaydet.Location = new System.Drawing.Point(230, 320);
            this.btnKuponKaydet.Name = "btnKuponKaydet";
            this.btnKuponKaydet.Size = new System.Drawing.Size(300, 50);
            this.btnKuponKaydet.TabIndex = 9;
            this.btnKuponKaydet.Text = " KUPONU OLUŞTUR";
            this.btnKuponKaydet.UseVisualStyleBackColor = false;
            this.btnKuponKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKuponKaydet.Click += new System.EventHandler(this.btnKuponKaydet_Click);

            // ========== ADMINFORM ==========
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabKuponIslemleri);
            this.Controls.Add(this.pnlHeader);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Paneli - Uçak Rezervasyon Sistemi";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminForm_FormClosing);
            this.Load += new System.EventHandler(this.AdminForm_Load);

            this.tabKuponIslemleri.ResumeLayout(false);
            this.tabUcusListesi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUcuslar)).EndInit();
            this.tabUcusEkle.ResumeLayout(false);
            this.panelEkle.ResumeLayout(false);
            this.grpUcusDetay.ResumeLayout(false);
            this.grpUcusDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFiyat)).EndInit();
            this.tabUcakTanimla.ResumeLayout(false);
            this.grpUcakTanimla.ResumeLayout(false);
            this.grpUcakTanimla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEkonomi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBusiness)).BeginInit();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervasyonlar)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.grpKuponDetay.ResumeLayout(false);
            this.grpKuponDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIndirim)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabKuponIslemleri;
        private System.Windows.Forms.TabPage tabUcusListesi;
        private System.Windows.Forms.DataGridView dgvUcuslar;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.TabPage tabUcusEkle;
        private System.Windows.Forms.Panel panelEkle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnCikis;

        // UÇUŞ EKLE SEKMESİ
        private System.Windows.Forms.GroupBox grpUcusDetay;
        private System.Windows.Forms.Label lblUcusNo;
        private System.Windows.Forms.TextBox txtUcusNo;
        private System.Windows.Forms.Label lblUcak;
        private System.Windows.Forms.ComboBox cmbUcak;
        private System.Windows.Forms.Label lblKalkis;
        private System.Windows.Forms.ComboBox cmbKalkis;
        private System.Windows.Forms.Label lblVaris;
        private System.Windows.Forms.ComboBox cmbVaris;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.DateTimePicker dtpSaat;
        private System.Windows.Forms.Label lblVarisSaat;
        private System.Windows.Forms.DateTimePicker dtpVarisSaat;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.NumericUpDown numFiyat;
        private System.Windows.Forms.Button btnKaydet;

        // REZERVASYON SEKMESİ
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvRezervasyonlar;

        // KUPON SEKMESİ
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox grpKuponDetay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnKuponKaydet;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.NumericUpDown numIndirim;
        private System.Windows.Forms.TextBox txtKuponKodu;
        private System.Windows.Forms.CheckBox chkAktif;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;

        // UÇAK TANIMLAMA SEKMESİ
        private System.Windows.Forms.TabPage tabUcakTanimla;
        private System.Windows.Forms.GroupBox grpUcakTanimla;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtUcakKodu;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numBusiness;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numEkonomi;
        private System.Windows.Forms.Button btnUcakKaydet;
    }
}