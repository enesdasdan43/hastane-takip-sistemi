namespace hastane_takip_kayit
{
    partial class Form6
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblBaslik
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.lblBaslik.Location = new System.Drawing.Point(10, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(360, 35);
            this.lblBaslik.Text = "Hastane Takip ve Kay\u0131t Sistemi";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblBilgi
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBilgi.Location = new System.Drawing.Point(20, 60);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(340, 130);
            this.lblBilgi.Text = "Versiyon: 1.0\r\n\r\nBu uygulama \u00FCniversite final projesi kapsam\u0131nda\r\ngeli\u015Ftirilmi\u015Ftir.\r\n\r\nTeknolojiler: C# WinForms, SQL Server\r\n\r\n\u00A9 2025 - T\u00FCm Haklar\u0131 Sakl\u0131d\u0131r.";
            this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKapat.Location = new System.Drawing.Point(120, 200);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(140, 40);
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = false;
            // Form6
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 240, 248);
            this.ClientSize = new System.Drawing.Size(380, 260);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hakk\u0131nda";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblBilgi;
        internal System.Windows.Forms.Button btnKapat;
    }
}
