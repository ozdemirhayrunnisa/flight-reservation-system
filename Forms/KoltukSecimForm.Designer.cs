namespace UcakRezervasyon.Forms
{
    partial class KoltukSecimForm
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
            this.koltukPanel = new System.Windows.Forms.Panel();
            this.btnDevamEt = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1020, 70);
            this.pnlHeader.TabIndex = 0;

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(25, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(150, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Koltuk Seçimi";

            // koltukPanel
            this.koltukPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.koltukPanel.AutoScroll = true;
            this.koltukPanel.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.koltukPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.koltukPanel.Location = new System.Drawing.Point(12, 80);
            this.koltukPanel.Name = "koltukPanel";
            this.koltukPanel.Padding = new System.Windows.Forms.Padding(20);
            this.koltukPanel.Size = new System.Drawing.Size(710, 680);
            this.koltukPanel.TabIndex = 0;

            // btnDevamEt
            this.btnDevamEt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDevamEt.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnDevamEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDevamEt.Enabled = false;
            this.btnDevamEt.FlatAppearance.BorderSize = 0;
            this.btnDevamEt.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnDevamEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDevamEt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDevamEt.ForeColor = System.Drawing.Color.White;
            this.btnDevamEt.Location = new System.Drawing.Point(730, 700);
            this.btnDevamEt.Name = "btnDevamEt";
            this.btnDevamEt.Size = new System.Drawing.Size(260, 50);
            this.btnDevamEt.TabIndex = 1;
            this.btnDevamEt.Text = "ÖDEMEYE GEÇ >";
            this.btnDevamEt.UseVisualStyleBackColor = false;
            this.btnDevamEt.Click += new System.EventHandler(this.BtnDevamEt_Click);

            // KoltukSecimForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(1000, 760);
            this.Controls.Add(this.btnDevamEt);
            this.Controls.Add(this.koltukPanel);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "KoltukSecimForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Koltuk Seçimi";
            this.Load += new System.EventHandler(this.KoltukSecimForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel koltukPanel;
        private System.Windows.Forms.Button btnDevamEt;
    }
}