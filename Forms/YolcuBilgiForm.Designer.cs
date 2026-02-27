namespace UcakRezervasyon.Forms
{
    partial class YolcuBilgiForm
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
            this.chkKendim = new System.Windows.Forms.CheckBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblTCNo = new System.Windows.Forms.Label();
            this.txtTCNo = new System.Windows.Forms.TextBox();
            this.btnDevam = new System.Windows.Forms.Button();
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
            this.lblBaslik.Text = "YOLCU BİLGİLERİ";

            // pnlContent
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Controls.Add(this.chkKendim);
            this.pnlContent.Controls.Add(this.lblAdSoyad);
            this.pnlContent.Controls.Add(this.txtAdSoyad);
            this.pnlContent.Controls.Add(this.lblTCNo);
            this.pnlContent.Controls.Add(this.txtTCNo);
            this.pnlContent.Controls.Add(this.btnDevam);
            this.pnlContent.Controls.Add(this.btnIptal);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContent.Size = new System.Drawing.Size(550, 300);
            this.pnlContent.TabIndex = 1;

            // chkKendim
            this.chkKendim.AutoSize = true;
            this.chkKendim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkKendim.Location = new System.Drawing.Point(20, 20);
            this.chkKendim.Size = new System.Drawing.Size(244, 23);
            this.chkKendim.TabIndex = 1;
            this.chkKendim.Text = "Kendim için rezervasyon yapıyorum";
            this.chkKendim.UseVisualStyleBackColor = true;
            this.chkKendim.CheckedChanged += new System.EventHandler(this.ChkKendim_CheckedChanged);

            // lblAdSoyad
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAdSoyad.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblAdSoyad.Location = new System.Drawing.Point(20, 60);
            this.lblAdSoyad.Text = "Ad Soyad:";

            // txtAdSoyad
            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdSoyad.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAdSoyad.Location = new System.Drawing.Point(20, 85);
            this.txtAdSoyad.Size = new System.Drawing.Size(510, 27);
            this.txtAdSoyad.TabIndex = 3;

            // lblTCNo
            this.lblTCNo.AutoSize = true;
            this.lblTCNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTCNo.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblTCNo.Location = new System.Drawing.Point(20, 125);
            this.lblTCNo.Text = "TC Kimlik No:";

            // txtTCNo
            this.txtTCNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTCNo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTCNo.Location = new System.Drawing.Point(20, 150);
            this.txtTCNo.MaxLength = 11;
            this.txtTCNo.Size = new System.Drawing.Size(510, 27);
            this.txtTCNo.TabIndex = 5;

            // btnDevam
            this.btnDevam.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnDevam.FlatAppearance.BorderSize = 0;
            this.btnDevam.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnDevam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDevam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDevam.ForeColor = System.Drawing.Color.White;
            this.btnDevam.Location = new System.Drawing.Point(20, 210);
            this.btnDevam.Size = new System.Drawing.Size(240, 40);
            this.btnDevam.TabIndex = 6;
            this.btnDevam.Text = "DEVAM ET";
            this.btnDevam.UseVisualStyleBackColor = false;
            this.btnDevam.Click += new System.EventHandler(this.BtnDevam_Click);

            // btnIptal
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnIptal.FlatAppearance.BorderSize = 0;
            this.btnIptal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnIptal.ForeColor = System.Drawing.Color.White;
            this.btnIptal.Location = new System.Drawing.Point(290, 210);
            this.btnIptal.Size = new System.Drawing.Size(240, 40);
            this.btnIptal.TabIndex = 7;
            this.btnIptal.Text = "İPTAL";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new System.EventHandler(this.BtnIptal_Click);

            // YolcuBilgiForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(550, 360);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "YolcuBilgiForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yolcu Bilgileri";
            this.Load += new System.EventHandler(this.YolcuBilgiForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.CheckBox chkKendim;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTCNo;
        private System.Windows.Forms.TextBox txtTCNo;
        private System.Windows.Forms.Button btnDevam;
        private System.Windows.Forms.Button btnIptal;
    }
}