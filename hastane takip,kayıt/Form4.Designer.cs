namespace hastane_takip_kayit
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtRID = new System.Windows.Forms.TextBox();
            this.cmbHasta = new System.Windows.Forms.ComboBox();
            this.cmbDoktor = new System.Windows.Forms.ComboBox();
            this.dtpRTarih = new System.Windows.Forms.DateTimePicker();
            this.cmbSaat = new System.Windows.Forms.ComboBox();
            this.cmbRDurum = new System.Windows.Forms.ComboBox();
            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.lblRID = new System.Windows.Forms.Label();
            this.lblHasta = new System.Windows.Forms.Label();
            this.lblDoktor = new System.Windows.Forms.Label();
            this.lblRTarih = new System.Windows.Forms.Label();
            this.lblSaat = new System.Windows.Forms.Label();
            this.lblRDurum = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
            this.SuspendLayout();
            // lblRID
            this.lblRID.AutoSize = true;
            this.lblRID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRID.Location = new System.Drawing.Point(15, 20);
            this.lblRID.Name = "lblRID";
            this.lblRID.Size = new System.Drawing.Size(70, 15);
            this.lblRID.Text = "Randevu ID";
            // txtRID
            this.txtRID.BackColor = System.Drawing.Color.White;
            this.txtRID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRID.Location = new System.Drawing.Point(110, 17);
            this.txtRID.Name = "txtRID";
            this.txtRID.ReadOnly = true;
            this.txtRID.Size = new System.Drawing.Size(80, 23);
            // lblHasta
            this.lblHasta.AutoSize = true;
            this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHasta.Location = new System.Drawing.Point(210, 20);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(38, 15);
            this.lblHasta.Text = "Hasta";
            // cmbHasta
            this.cmbHasta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHasta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbHasta.Location = new System.Drawing.Point(260, 17);
            this.cmbHasta.Name = "cmbHasta";
            this.cmbHasta.Size = new System.Drawing.Size(200, 23);
            // lblDoktor
            this.lblDoktor.AutoSize = true;
            this.lblDoktor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDoktor.Location = new System.Drawing.Point(480, 20);
            this.lblDoktor.Name = "lblDoktor";
            this.lblDoktor.Size = new System.Drawing.Size(45, 15);
            this.lblDoktor.Text = "Doktor";
            // cmbDoktor
            this.cmbDoktor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoktor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDoktor.Location = new System.Drawing.Point(535, 17);
            this.cmbDoktor.Name = "cmbDoktor";
            this.cmbDoktor.Size = new System.Drawing.Size(230, 23);
            // lblRTarih
            this.lblRTarih.AutoSize = true;
            this.lblRTarih.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRTarih.Location = new System.Drawing.Point(15, 55);
            this.lblRTarih.Name = "lblRTarih";
            this.lblRTarih.Size = new System.Drawing.Size(34, 15);
            this.lblRTarih.Text = "Tarih";
            // dtpRTarih
            this.dtpRTarih.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpRTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRTarih.Location = new System.Drawing.Point(110, 52);
            this.dtpRTarih.Name = "dtpRTarih";
            this.dtpRTarih.Size = new System.Drawing.Size(120, 23);
            // lblSaat
            this.lblSaat.AutoSize = true;
            this.lblSaat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSaat.Location = new System.Drawing.Point(250, 55);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(29, 15);
            this.lblSaat.Text = "Saat";
            // cmbSaat
            this.cmbSaat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSaat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSaat.Items.AddRange(new object[] { "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00" });
            this.cmbSaat.Location = new System.Drawing.Point(290, 52);
            this.cmbSaat.Name = "cmbSaat";
            this.cmbSaat.Size = new System.Drawing.Size(90, 23);
            // lblRDurum
            this.lblRDurum.AutoSize = true;
            this.lblRDurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRDurum.Location = new System.Drawing.Point(400, 55);
            this.lblRDurum.Name = "lblRDurum";
            this.lblRDurum.Size = new System.Drawing.Size(42, 15);
            this.lblRDurum.Text = "Durum";
            // cmbRDurum
            this.cmbRDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRDurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRDurum.Items.AddRange(new object[] { "Bekliyor", "Tamamlandi", "Iptal" });
            this.cmbRDurum.Location = new System.Drawing.Point(460, 52);
            this.cmbRDurum.Name = "cmbRDurum";
            this.cmbRDurum.Size = new System.Drawing.Size(120, 23);
            // dgvRandevular
            this.dgvRandevular.AllowUserToAddRows = false;
            this.dgvRandevular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRandevular.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 46);
            this.dgvRandevular.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRandevular.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRandevular.ColumnHeadersHeight = 35;
            this.dgvRandevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRandevular.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.dgvRandevular.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRandevular.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvRandevular.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 58);
            this.dgvRandevular.DefaultCellStyle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.dgvRandevular.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.dgvRandevular.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRandevular.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(55, 55, 68);
            this.dgvRandevular.EnableHeadersVisualStyles = false;
            this.dgvRandevular.GridColor = System.Drawing.Color.FromArgb(60, 60, 75);
            this.dgvRandevular.Location = new System.Drawing.Point(10, 90);
            this.dgvRandevular.Name = "dgvRandevular";
            this.dgvRandevular.ReadOnly = true;
            this.dgvRandevular.RowHeadersWidth = 30;
            this.dgvRandevular.RowTemplate.Height = 28;
            this.dgvRandevular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRandevular.Size = new System.Drawing.Size(765, 280);
            // btnListele
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnListele.Location = new System.Drawing.Point(10, 385);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(245, 45);
            this.btnListele.Text = "L\u0130STELE";
            this.btnListele.UseVisualStyleBackColor = false;
            // btnKaydet
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.Location = new System.Drawing.Point(265, 385);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(245, 45);
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            // btnSil
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.Location = new System.Drawing.Point(520, 385);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(255, 45);
            this.btnSil.Text = "S\u0130L";
            this.btnSil.UseVisualStyleBackColor = false;
            // btnGuncelle
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.Location = new System.Drawing.Point(10, 440);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(370, 45);
            this.btnGuncelle.Text = "G\u00DCNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            // btnTemizle
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.Location = new System.Drawing.Point(390, 440);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(385, 45);
            this.btnTemizle.Text = "TEM\u0130ZLE";
            this.btnTemizle.UseVisualStyleBackColor = false;
            // btnAnaSayfa
            this.btnAnaSayfa.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.White;
            this.btnAnaSayfa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.FlatAppearance.BorderSize = 0;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAnaSayfa.Location = new System.Drawing.Point(650, 52);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(120, 30);
            this.btnAnaSayfa.Text = "ANA SAYFA";
            this.btnAnaSayfa.UseVisualStyleBackColor = false;
            // Form4
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 240, 248);
            this.ClientSize = new System.Drawing.Size(785, 500);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.dgvRandevular);
            this.Controls.Add(this.cmbRDurum);
            this.Controls.Add(this.lblRDurum);
            this.Controls.Add(this.cmbSaat);
            this.Controls.Add(this.lblSaat);
            this.Controls.Add(this.dtpRTarih);
            this.Controls.Add(this.lblRTarih);
            this.Controls.Add(this.cmbDoktor);
            this.Controls.Add(this.lblDoktor);
            this.Controls.Add(this.cmbHasta);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.txtRID);
            this.Controls.Add(this.lblRID);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Randevu Takip";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblRID;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.Label lblDoktor;
        private System.Windows.Forms.Label lblRTarih;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.Label lblRDurum;
        internal System.Windows.Forms.TextBox txtRID;
        internal System.Windows.Forms.ComboBox cmbHasta;
        internal System.Windows.Forms.ComboBox cmbDoktor;
        internal System.Windows.Forms.DateTimePicker dtpRTarih;
        internal System.Windows.Forms.ComboBox cmbSaat;
        internal System.Windows.Forms.ComboBox cmbRDurum;
        internal System.Windows.Forms.DataGridView dgvRandevular;
        internal System.Windows.Forms.Button btnListele;
        internal System.Windows.Forms.Button btnKaydet;
        internal System.Windows.Forms.Button btnSil;
        internal System.Windows.Forms.Button btnGuncelle;
        internal System.Windows.Forms.Button btnTemizle;
        internal System.Windows.Forms.Button btnAnaSayfa;
    }
}
