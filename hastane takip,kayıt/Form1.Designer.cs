namespace hastane_takip_kayit
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtSikayet = new System.Windows.Forms.TextBox();
            this.txtTc = new System.Windows.Forms.TextBox();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.txtYas = new System.Windows.Forms.TextBox();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.cmbBolum = new System.Windows.Forms.ComboBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.rbExEvet = new System.Windows.Forms.RadioButton();
            this.rbExHayir = new System.Windows.Forms.RadioButton();
            this.dgvtblHastalar = new System.Windows.Forms.DataGridView();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnIstatistik = new System.Windows.Forms.Button();
            this.btnDoktor = new System.Windows.Forms.Button();
            this.btnRandevu = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnHakkinda = new System.Windows.Forms.Button();
            this.lblID = new System.Windows.Forms.Label();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.lblSikayet = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblTc = new System.Windows.Forms.Label();
            this.lblTel = new System.Windows.Forms.Label();
            this.lblYas = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblBolum = new System.Windows.Forms.Label();
            this.lblEx = new System.Windows.Forms.Label();
            this.lblArama = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblKayitSayisi = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSonIslem = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtblHastalar)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblID.Location = new System.Drawing.Point(15, 15);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(54, 15);
            this.lblID.Text = "Hasta ID";
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.Color.White;
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtID.Location = new System.Drawing.Point(85, 13);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(100, 23);
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAd.Location = new System.Drawing.Point(210, 15);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(58, 15);
            this.lblAd.Text = "Hasta Ad\u0131";
            // 
            // txtAd
            // 
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAd.Location = new System.Drawing.Point(285, 13);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(100, 23);
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSoyad.Location = new System.Drawing.Point(400, 15);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(82, 15);
            this.lblSoyad.Text = "Hasta Soyad\u0131";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSoyad.Location = new System.Drawing.Point(495, 13);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(100, 23);
            // 
            // lblCinsiyet
            // 
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCinsiyet.Location = new System.Drawing.Point(610, 15);
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.Size = new System.Drawing.Size(88, 15);
            this.lblCinsiyet.Text = "Hasta Cinsiyet";
            // 
            // cmbCinsiyet
            // 
            this.cmbCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCinsiyet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCinsiyet.Items.AddRange(new object[] { "Erkek", "Kad\u0131n" });
            this.cmbCinsiyet.Location = new System.Drawing.Point(710, 13);
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.Size = new System.Drawing.Size(80, 23);
            // 
            // lblSikayet
            // 
            this.lblSikayet.AutoSize = true;
            this.lblSikayet.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSikayet.Location = new System.Drawing.Point(800, 15);
            this.lblSikayet.Name = "lblSikayet";
            this.lblSikayet.Size = new System.Drawing.Size(85, 15);
            this.lblSikayet.Text = "Hasta \u015Eikayet";
            // 
            // txtSikayet
            // 
            this.txtSikayet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSikayet.Location = new System.Drawing.Point(900, 13);
            this.txtSikayet.Name = "txtSikayet";
            this.txtSikayet.Size = new System.Drawing.Size(100, 23);
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTarih.Location = new System.Drawing.Point(1010, 15);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(34, 15);
            this.lblTarih.Text = "Tarih";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(1050, 13);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(100, 23);
            // 
            // lblTc
            // 
            this.lblTc.AutoSize = true;
            this.lblTc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTc.Location = new System.Drawing.Point(15, 55);
            this.lblTc.Name = "lblTc";
            this.lblTc.Size = new System.Drawing.Size(55, 15);
            this.lblTc.Text = "Hasta TC";
            // 
            // txtTc
            // 
            this.txtTc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTc.Location = new System.Drawing.Point(85, 53);
            this.txtTc.Name = "txtTc";
            this.txtTc.Size = new System.Drawing.Size(120, 23);
            // 
            // lblTel
            // 
            this.lblTel.AutoSize = true;
            this.lblTel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTel.Location = new System.Drawing.Point(210, 55);
            this.lblTel.Name = "lblTel";
            this.lblTel.Size = new System.Drawing.Size(85, 15);
            this.lblTel.Text = "Hasta Telefon";
            // 
            // txtTel
            // 
            this.txtTel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTel.Location = new System.Drawing.Point(305, 53);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(110, 23);
            // 
            // lblYas
            // 
            this.lblYas.AutoSize = true;
            this.lblYas.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblYas.Location = new System.Drawing.Point(425, 55);
            this.lblYas.Name = "lblYas";
            this.lblYas.Size = new System.Drawing.Size(63, 15);
            this.lblYas.Text = "Hasta Ya\u015F";
            // 
            // txtYas
            // 
            this.txtYas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtYas.Location = new System.Drawing.Point(505, 53);
            this.txtYas.Name = "txtYas";
            this.txtYas.Size = new System.Drawing.Size(60, 23);
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDurum.Location = new System.Drawing.Point(580, 55);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(80, 15);
            this.lblDurum.Text = "Hasta Durum";
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDurum.Items.AddRange(new object[] { "Muayene", "Yat\u0131\u015F", "Taburcu" });
            this.cmbDurum.Location = new System.Drawing.Point(680, 53);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(100, 23);
            // 
            // lblBolum
            // 
            this.lblBolum.AutoSize = true;
            this.lblBolum.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBolum.Location = new System.Drawing.Point(790, 55);
            this.lblBolum.Name = "lblBolum";
            this.lblBolum.Size = new System.Drawing.Size(82, 15);
            this.lblBolum.Text = "Hasta B\u00F6l\u00FCm";
            // 
            // cmbBolum
            // 
            this.cmbBolum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBolum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBolum.Items.AddRange(new object[] { "Kardiyoloji", "N\u00F6roloji", "Dahiliye", "Ortopedi" });
            this.cmbBolum.Location = new System.Drawing.Point(890, 53);
            this.cmbBolum.Name = "cmbBolum";
            this.cmbBolum.Size = new System.Drawing.Size(110, 23);
            // 
            // lblEx
            // 
            this.lblEx.AutoSize = true;
            this.lblEx.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEx.Location = new System.Drawing.Point(15, 95);
            this.lblEx.Name = "lblEx";
            this.lblEx.Size = new System.Drawing.Size(78, 15);
            this.lblEx.Text = "Hasta Ex Mi";
            // 
            // rbExEvet
            // 
            this.rbExEvet.AutoSize = true;
            this.rbExEvet.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbExEvet.Location = new System.Drawing.Point(110, 93);
            this.rbExEvet.Name = "rbExEvet";
            this.rbExEvet.Size = new System.Drawing.Size(55, 19);
            this.rbExEvet.Text = "EVET";
            // 
            // rbExHayir
            // 
            this.rbExHayir.AutoSize = true;
            this.rbExHayir.Checked = true;
            this.rbExHayir.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.rbExHayir.Location = new System.Drawing.Point(180, 93);
            this.rbExHayir.Name = "rbExHayir";
            this.rbExHayir.Size = new System.Drawing.Size(62, 19);
            this.rbExHayir.TabStop = true;
            this.rbExHayir.Text = "HAYIR";
            //
            // lblArama
            //
            this.lblArama.AutoSize = true;
            this.lblArama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblArama.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.lblArama.Location = new System.Drawing.Point(700, 95);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(50, 15);
            this.lblArama.Text = "\u0041rama:";
            //
            // txtArama
            //
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtArama.Location = new System.Drawing.Point(760, 92);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(390, 23);
            this.txtArama.ForeColor = System.Drawing.Color.Gray;
            this.txtArama.Text = "";
            // 
            // dgvtblHastalar
            // 
            this.dgvtblHastalar.AllowUserToAddRows = false;
            this.dgvtblHastalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvtblHastalar.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 46);
            this.dgvtblHastalar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvtblHastalar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvtblHastalar.ColumnHeadersHeight = 35;
            this.dgvtblHastalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvtblHastalar.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.dgvtblHastalar.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvtblHastalar.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvtblHastalar.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvtblHastalar.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 58);
            this.dgvtblHastalar.DefaultCellStyle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.dgvtblHastalar.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.dgvtblHastalar.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvtblHastalar.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvtblHastalar.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(55, 55, 68);
            this.dgvtblHastalar.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.dgvtblHastalar.RowHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(40, 40, 52);
            this.dgvtblHastalar.RowHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvtblHastalar.EnableHeadersVisualStyles = false;
            this.dgvtblHastalar.GridColor = System.Drawing.Color.FromArgb(60, 60, 75);
            this.dgvtblHastalar.Location = new System.Drawing.Point(10, 125);
            this.dgvtblHastalar.Name = "dgvtblHastalar";
            this.dgvtblHastalar.ReadOnly = true;
            this.dgvtblHastalar.RowHeadersVisible = true;
            this.dgvtblHastalar.RowHeadersWidth = 30;
            this.dgvtblHastalar.RowTemplate.Height = 28;
            this.dgvtblHastalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvtblHastalar.Size = new System.Drawing.Size(1140, 350);
            // 
            // btnListele
            // 
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnListele.Location = new System.Drawing.Point(10, 490);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(370, 50);
            this.btnListele.Text = "L\u0130STELE";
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
            this.btnKaydet.Location = new System.Drawing.Point(390, 490);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(370, 50);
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
            this.btnSil.Location = new System.Drawing.Point(770, 490);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(370, 50);
            this.btnSil.Text = "S\u0130L";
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
            this.btnGuncelle.Location = new System.Drawing.Point(10, 550);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(370, 50);
            this.btnGuncelle.Text = "G\u00DCNCELLE";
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
            this.btnTemizle.Location = new System.Drawing.Point(390, 550);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(370, 50);
            this.btnTemizle.Text = "FORMU TEM\u0130ZLE";
            this.btnTemizle.UseVisualStyleBackColor = false;
            // 
            // btnIstatistik
            // 
            this.btnIstatistik.BackColor = System.Drawing.Color.FromArgb(111, 66, 193);
            this.btnIstatistik.ForeColor = System.Drawing.Color.White;
            this.btnIstatistik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIstatistik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIstatistik.FlatAppearance.BorderSize = 0;
            this.btnIstatistik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIstatistik.Location = new System.Drawing.Point(770, 550);
            this.btnIstatistik.Name = "btnIstatistik";
            this.btnIstatistik.Size = new System.Drawing.Size(370, 50);
            this.btnIstatistik.Text = "\u0130STAT\u0130ST\u0130KLER";
            this.btnIstatistik.UseVisualStyleBackColor = false;
            //
            // btnDoktor
            //
            this.btnDoktor.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnDoktor.ForeColor = System.Drawing.Color.White;
            this.btnDoktor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoktor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoktor.FlatAppearance.BorderSize = 0;
            this.btnDoktor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDoktor.Location = new System.Drawing.Point(10, 610);
            this.btnDoktor.Name = "btnDoktor";
            this.btnDoktor.Size = new System.Drawing.Size(565, 50);
            this.btnDoktor.Text = "DOKTOR KAYIT";
            this.btnDoktor.UseVisualStyleBackColor = false;
            //
            // btnRandevu
            //
            this.btnRandevu.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.btnRandevu.ForeColor = System.Drawing.Color.White;
            this.btnRandevu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRandevu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevu.FlatAppearance.BorderSize = 0;
            this.btnRandevu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRandevu.Location = new System.Drawing.Point(395, 610);
            this.btnRandevu.Name = "btnRandevu";
            this.btnRandevu.Size = new System.Drawing.Size(370, 50);
            this.btnRandevu.Text = "RANDEVU TAK\u0130P";
            this.btnRandevu.UseVisualStyleBackColor = false;
            //
            // btnHakkinda
            //
            this.btnHakkinda.BackColor = System.Drawing.Color.FromArgb(111, 66, 193);
            this.btnHakkinda.ForeColor = System.Drawing.Color.White;
            this.btnHakkinda.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHakkinda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHakkinda.FlatAppearance.BorderSize = 0;
            this.btnHakkinda.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHakkinda.Location = new System.Drawing.Point(775, 610);
            this.btnHakkinda.Name = "btnHakkinda";
            this.btnHakkinda.Size = new System.Drawing.Size(185, 50);
            this.btnHakkinda.Text = "HAKKINDA";
            this.btnHakkinda.UseVisualStyleBackColor = false;
            //
            // btnCikis
            //
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCikis.Location = new System.Drawing.Point(970, 610);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(180, 50);
            this.btnCikis.Text = "\u00C7IKI\u015E YAP";
            this.btnCikis.UseVisualStyleBackColor = false;
            //
            // statusStrip1
            //
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblKayitSayisi, this.lblSonIslem });
            this.statusStrip1.Location = new System.Drawing.Point(0, 668);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1160, 22);
            //
            // lblKayitSayisi
            //
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(100, 17);
            this.lblKayitSayisi.Text = "Toplam: 0 kay\u0131t";
            //
            // lblSonIslem
            //
            this.lblSonIslem.Name = "lblSonIslem";
            this.lblSonIslem.Size = new System.Drawing.Size(200, 17);
            this.lblSonIslem.Text = "Son \u0130\u015Flem: -";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 240, 248);
            this.ClientSize = new System.Drawing.Size(1160, 690);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnHakkinda);
            this.Controls.Add(this.btnRandevu);
            this.Controls.Add(this.btnDoktor);
            this.Controls.Add(this.btnIstatistik);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.dgvtblHastalar);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.lblArama);
            this.Controls.Add(this.rbExHayir);
            this.Controls.Add(this.rbExEvet);
            this.Controls.Add(this.lblEx);
            this.Controls.Add(this.cmbBolum);
            this.Controls.Add(this.lblBolum);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.txtYas);
            this.Controls.Add(this.lblYas);
            this.Controls.Add(this.txtTel);
            this.Controls.Add(this.lblTel);
            this.Controls.Add(this.txtTc);
            this.Controls.Add(this.lblTc);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.txtSikayet);
            this.Controls.Add(this.lblSikayet);
            this.Controls.Add(this.cmbCinsiyet);
            this.Controls.Add(this.lblCinsiyet);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblID);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hastane Takip ve Kay\u0131t Sistemi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvtblHastalar)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.Label lblSikayet;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.Label lblYas;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblBolum;
        private System.Windows.Forms.Label lblEx;
        internal System.Windows.Forms.TextBox txtID;
        internal System.Windows.Forms.TextBox txtAd;
        internal System.Windows.Forms.TextBox txtSoyad;
        internal System.Windows.Forms.TextBox txtSikayet;
        internal System.Windows.Forms.TextBox txtTc;
        internal System.Windows.Forms.TextBox txtTel;
        internal System.Windows.Forms.TextBox txtYas;
        internal System.Windows.Forms.ComboBox cmbCinsiyet;
        internal System.Windows.Forms.ComboBox cmbDurum;
        internal System.Windows.Forms.ComboBox cmbBolum;
        internal System.Windows.Forms.DateTimePicker dtpTarih;
        internal System.Windows.Forms.RadioButton rbExEvet;
        internal System.Windows.Forms.RadioButton rbExHayir;
        internal System.Windows.Forms.DataGridView dgvtblHastalar;
        internal System.Windows.Forms.Button btnListele;
        internal System.Windows.Forms.Button btnKaydet;
        internal System.Windows.Forms.Button btnSil;
        internal System.Windows.Forms.Button btnGuncelle;
        internal System.Windows.Forms.Button btnTemizle;
        internal System.Windows.Forms.Button btnIstatistik;
        internal System.Windows.Forms.Button btnDoktor;
        internal System.Windows.Forms.Button btnRandevu;
        internal System.Windows.Forms.Button btnCikis;
        internal System.Windows.Forms.Button btnHakkinda;
        internal System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblArama;
        internal System.Windows.Forms.StatusStrip statusStrip1;
        internal System.Windows.Forms.ToolStripStatusLabel lblKayitSayisi;
        internal System.Windows.Forms.ToolStripStatusLabel lblSonIslem;
    }
}
