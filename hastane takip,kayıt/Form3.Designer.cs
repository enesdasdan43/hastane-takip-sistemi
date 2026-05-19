namespace hastane_takip_kayit
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDID = new System.Windows.Forms.TextBox();
            this.txtDAd = new System.Windows.Forms.TextBox();
            this.txtDSoyad = new System.Windows.Forms.TextBox();
            this.txtDTel = new System.Windows.Forms.TextBox();
            this.cmbBrans = new System.Windows.Forms.ComboBox();
            this.dgvDoktorlar = new System.Windows.Forms.DataGridView();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.lblDID = new System.Windows.Forms.Label();
            this.lblDAd = new System.Windows.Forms.Label();
            this.lblDSoyad = new System.Windows.Forms.Label();
            this.lblBrans = new System.Windows.Forms.Label();
            this.lblDTel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoktorlar)).BeginInit();
            this.SuspendLayout();
            //
            // lblDID
            //
            this.lblDID.AutoSize = true;
            this.lblDID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDID.Location = new System.Drawing.Point(15, 20);
            this.lblDID.Name = "lblDID";
            this.lblDID.Size = new System.Drawing.Size(60, 15);
            this.lblDID.Text = "Doktor ID";
            //
            // txtDID
            //
            this.txtDID.BackColor = System.Drawing.Color.White;
            this.txtDID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDID.Location = new System.Drawing.Point(110, 17);
            this.txtDID.Name = "txtDID";
            this.txtDID.ReadOnly = true;
            this.txtDID.Size = new System.Drawing.Size(80, 23);
            //
            // lblDAd
            //
            this.lblDAd.AutoSize = true;
            this.lblDAd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDAd.Location = new System.Drawing.Point(210, 20);
            this.lblDAd.Name = "lblDAd";
            this.lblDAd.Size = new System.Drawing.Size(63, 15);
            this.lblDAd.Text = "Doktor Adi";
            //
            // txtDAd
            //
            this.txtDAd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDAd.Location = new System.Drawing.Point(290, 17);
            this.txtDAd.Name = "txtDAd";
            this.txtDAd.Size = new System.Drawing.Size(120, 23);
            //
            // lblDSoyad
            //
            this.lblDSoyad.AutoSize = true;
            this.lblDSoyad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDSoyad.Location = new System.Drawing.Point(430, 20);
            this.lblDSoyad.Name = "lblDSoyad";
            this.lblDSoyad.Size = new System.Drawing.Size(83, 15);
            this.lblDSoyad.Text = "Doktor Soyadi";
            //
            // txtDSoyad
            //
            this.txtDSoyad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDSoyad.Location = new System.Drawing.Point(530, 17);
            this.txtDSoyad.Name = "txtDSoyad";
            this.txtDSoyad.Size = new System.Drawing.Size(120, 23);
            //
            // lblBrans
            //
            this.lblBrans.AutoSize = true;
            this.lblBrans.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBrans.Location = new System.Drawing.Point(15, 55);
            this.lblBrans.Name = "lblBrans";
            this.lblBrans.Size = new System.Drawing.Size(36, 15);
            this.lblBrans.Text = "Brans";
            //
            // cmbBrans
            //
            this.cmbBrans.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrans.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBrans.Items.AddRange(new object[] { "Kardiyoloji", "Noroloji", "Dahiliye", "Ortopedi", "Genel Cerrahi", "Goz", "KBB" });
            this.cmbBrans.Location = new System.Drawing.Point(110, 52);
            this.cmbBrans.Name = "cmbBrans";
            this.cmbBrans.Size = new System.Drawing.Size(150, 23);
            //
            // lblDTel
            //
            this.lblDTel.AutoSize = true;
            this.lblDTel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDTel.Location = new System.Drawing.Point(290, 55);
            this.lblDTel.Name = "lblDTel";
            this.lblDTel.Size = new System.Drawing.Size(86, 15);
            this.lblDTel.Text = "Doktor Telefon";
            //
            // txtDTel
            //
            this.txtDTel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDTel.Location = new System.Drawing.Point(390, 52);
            this.txtDTel.Name = "txtDTel";
            this.txtDTel.Size = new System.Drawing.Size(130, 23);
            //
            // dgvDoktorlar
            //
            this.dgvDoktorlar.AllowUserToAddRows = false;
            this.dgvDoktorlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoktorlar.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 46);
            this.dgvDoktorlar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDoktorlar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDoktorlar.ColumnHeadersHeight = 35;
            this.dgvDoktorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDoktorlar.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.dgvDoktorlar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDoktorlar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDoktorlar.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 58);
            this.dgvDoktorlar.DefaultCellStyle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.dgvDoktorlar.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.dgvDoktorlar.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDoktorlar.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(55, 55, 68);
            this.dgvDoktorlar.EnableHeadersVisualStyles = false;
            this.dgvDoktorlar.GridColor = System.Drawing.Color.FromArgb(60, 60, 75);
            this.dgvDoktorlar.Location = new System.Drawing.Point(10, 90);
            this.dgvDoktorlar.Name = "dgvDoktorlar";
            this.dgvDoktorlar.ReadOnly = true;
            this.dgvDoktorlar.RowHeadersWidth = 30;
            this.dgvDoktorlar.RowTemplate.Height = 28;
            this.dgvDoktorlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoktorlar.Size = new System.Drawing.Size(660, 280);
            //
            // btnListele
            //
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnListele.Location = new System.Drawing.Point(10, 385);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(210, 45);
            this.btnListele.Text = "LISTELE";
            this.btnListele.UseVisualStyleBackColor = false;
            //
            // btnKaydet
            //
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Location = new System.Drawing.Point(230, 385);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(210, 45);
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            //
            // btnSil
            //
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.Location = new System.Drawing.Point(450, 385);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(210, 45);
            this.btnSil.Text = "SIL";
            this.btnSil.UseVisualStyleBackColor = false;
            //
            // btnGuncelle
            //
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.Location = new System.Drawing.Point(10, 440);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(320, 45);
            this.btnGuncelle.Text = "GUNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            //
            // btnTemizle
            //
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.Location = new System.Drawing.Point(340, 440);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(320, 45);
            this.btnTemizle.Text = "TEMIZLE";
            this.btnTemizle.UseVisualStyleBackColor = false;
            //
            // btnAnaSayfa
            //
            this.btnAnaSayfa.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.White;
            this.btnAnaSayfa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.FlatAppearance.BorderSize = 0;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAnaSayfa.Location = new System.Drawing.Point(550, 17);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(120, 30);
            this.btnAnaSayfa.Text = "ANA SAYFA";
            this.btnAnaSayfa.UseVisualStyleBackColor = false;
            //
            // Form3
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 240, 248);
            this.ClientSize = new System.Drawing.Size(680, 500);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.dgvDoktorlar);
            this.Controls.Add(this.txtDTel);
            this.Controls.Add(this.lblDTel);
            this.Controls.Add(this.cmbBrans);
            this.Controls.Add(this.lblBrans);
            this.Controls.Add(this.txtDSoyad);
            this.Controls.Add(this.lblDSoyad);
            this.Controls.Add(this.txtDAd);
            this.Controls.Add(this.lblDAd);
            this.Controls.Add(this.txtDID);
            this.Controls.Add(this.lblDID);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doktor Kayit";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoktorlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblDID;
        private System.Windows.Forms.Label lblDAd;
        private System.Windows.Forms.Label lblDSoyad;
        private System.Windows.Forms.Label lblBrans;
        private System.Windows.Forms.Label lblDTel;
        internal System.Windows.Forms.TextBox txtDID;
        internal System.Windows.Forms.TextBox txtDAd;
        internal System.Windows.Forms.TextBox txtDSoyad;
        internal System.Windows.Forms.TextBox txtDTel;
        internal System.Windows.Forms.ComboBox cmbBrans;
        internal System.Windows.Forms.DataGridView dgvDoktorlar;
        internal System.Windows.Forms.Button btnListele;
        internal System.Windows.Forms.Button btnKaydet;
        internal System.Windows.Forms.Button btnSil;
        internal System.Windows.Forms.Button btnGuncelle;
        internal System.Windows.Forms.Button btnTemizle;
        internal System.Windows.Forms.Button btnAnaSayfa;
    }
}
