using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace hastane_takip_kayit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            dgvtblHastalar.CellClick += DgvtblHastalar_CellClick;
            btnListele.Click += (s, e) => Listele();
            btnKaydet.Click += BtnKaydet_Click;
            btnSil.Click += BtnSil_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
            btnIstatistik.Click += (s, e) => { Form5 f = new Form5(); f.ShowDialog(); };
            btnDoktor.Click += (s, e) => { Form3 f = new Form3(); f.Show(); };
            btnRandevu.Click += (s, e) => { Form4 f = new Form4(); f.Show(); };
            btnCikis.Click += BtnCikis_Click;
            btnHakkinda.Click += (s, e) => { Form6 f = new Form6(); f.ShowDialog(); };
            txtArama.TextChanged += (s, e) => AramaYap();

            // Sadece rakam girisi
            txtYas.KeyPress += SadeceRakam_KeyPress;
            txtTc.KeyPress += SadeceRakam_KeyPress;
            txtTel.KeyPress += SadeceRakam_KeyPress;
            txtTc.MaxLength = 11;
            txtTel.MaxLength = 11;
            txtYas.MaxLength = 3;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tblHastalar", bag);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvtblHastalar.DataSource = dt;

                    // Turkce kolon basliklari
                    if (dgvtblHastalar.Columns.Count > 0)
                    {
                        dgvtblHastalar.Columns["ID"].HeaderText = "Hasta No";
                        dgvtblHastalar.Columns["hAd"].HeaderText = "Ad\u0131";
                        dgvtblHastalar.Columns["hSoyad"].HeaderText = "Soyad\u0131";
                        dgvtblHastalar.Columns["hTc"].HeaderText = "TC Kimlik";
                        dgvtblHastalar.Columns["hTel"].HeaderText = "Telefon";
                        dgvtblHastalar.Columns["hYas"].HeaderText = "Ya\u015F";
                        dgvtblHastalar.Columns["hCinsiyet"].HeaderText = "Cinsiyet";
                        dgvtblHastalar.Columns["hSikayet"].HeaderText = "\u015Eikayet";
                        dgvtblHastalar.Columns["kTarih"].HeaderText = "Kay\u0131t Tarihi";
                        dgvtblHastalar.Columns["hDurum"].HeaderText = "Durum";
                        dgvtblHastalar.Columns["hBolum"].HeaderText = "B\u00F6l\u00FCm";
                        dgvtblHastalar.Columns["hExMi"].HeaderText = "Ex Mi?";
                    }
                    DurumGuncelle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritaban\u0131na ba\u011Flan\u0131lamad\u0131.\nHata: " + ex.Message, "SQL Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AramaYap()
        {
            if (dgvtblHastalar.DataSource == null) return;
            DataTable dt = (DataTable)dgvtblHastalar.DataSource;
            string filtre = txtArama.Text.Replace("'", "''");
            if (string.IsNullOrWhiteSpace(filtre))
                dt.DefaultView.RowFilter = "";
            else
                dt.DefaultView.RowFilter = string.Format(
                    "hAd LIKE '%{0}%' OR hSoyad LIKE '%{0}%' OR hTc LIKE '%{0}%' OR hTel LIKE '%{0}%' OR hSikayet LIKE '%{0}%'", filtre);
            DurumGuncelle();
        }

        private bool VeriDogrula()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            { MessageBox.Show("Ad ve Soyad bo\u015F b\u0131rak\u0131lamaz!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtAd.Focus(); return false; }

            if (txtTc.Text.Length != 11)
            { MessageBox.Show("TC Kimlik numaras\u0131 11 haneli olmal\u0131d\u0131r!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtTc.Focus(); return false; }

            if (txtTel.Text.Length < 10)
            { MessageBox.Show("Telefon numaras\u0131 en az 10 haneli olmal\u0131d\u0131r!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtTel.Focus(); return false; }

            int yas;
            if (!int.TryParse(txtYas.Text, out yas) || yas < 0 || yas > 150)
            { MessageBox.Show("Ya\u015F 0-150 aras\u0131nda bir say\u0131 olmal\u0131d\u0131r!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtYas.Focus(); return false; }

            if (cmbCinsiyet.SelectedIndex < 0)
            { MessageBox.Show("Cinsiyet se\u00E7iniz!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (cmbDurum.SelectedIndex < 0)
            { MessageBox.Show("Durum se\u00E7iniz!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            if (cmbBolum.SelectedIndex < 0)
            { MessageBox.Show("B\u00F6l\u00FCm se\u00E7iniz!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }

            return true;
        }

        private void SadeceRakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (!VeriDogrula()) return;
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    // TC tekrar kontrolu
                    SqlCommand kontrol = new SqlCommand("SELECT COUNT(*) FROM tblHastalar WHERE hTc=@tc", bag);
                    kontrol.Parameters.AddWithValue("@tc", txtTc.Text);
                    if ((int)kontrol.ExecuteScalar() > 0)
                    { MessageBox.Show("Bu TC ile kay\u0131tl\u0131 hasta zaten var!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtTc.Focus(); return; }

                    SqlCommand cmd = new SqlCommand("INSERT INTO tblHastalar (hAd,hSoyad,hTc,hTel,hYas,hCinsiyet,hSikayet,kTarih,hDurum,hBolum,hExMi) VALUES (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)", bag);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", txtTc.Text);
                    cmd.Parameters.AddWithValue("@p4", txtTel.Text);
                    cmd.Parameters.AddWithValue("@p5", int.Parse(txtYas.Text));
                    cmd.Parameters.AddWithValue("@p6", cmbCinsiyet.Text);
                    cmd.Parameters.AddWithValue("@p7", txtSikayet.Text);
                    cmd.Parameters.AddWithValue("@p8", dtpTarih.Value);
                    cmd.Parameters.AddWithValue("@p9", cmbDurum.SelectedIndex >= 0 ? cmbDurum.SelectedIndex + 1 : 1);
                    cmd.Parameters.AddWithValue("@p10", cmbBolum.SelectedIndex >= 0 ? cmbBolum.SelectedIndex + 1 : 1);
                    cmd.Parameters.AddWithValue("@p11", rbExEvet.Checked);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hasta kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele(); FormuTemizle();
                    lblSonIslem.Text = "Son \u0130\u015Flem: Hasta kaydedildi - " + DateTime.Now.ToString("HH:mm:ss");
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Kaydetme ba\u015Far\u0131s\u0131z.\nHata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Tablodan bir kay\u0131t se\u00E7in.", "Uyar\u0131"); return; }
            if (MessageBox.Show("Bu kayd\u0131 silmek istedi\u011Finize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM tblHastalar WHERE ID=@p1", bag);
                    cmd.Parameters.AddWithValue("@p1", txtID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kay\u0131t silindi.", "Bilgi"); Listele(); FormuTemizle();
                    lblSonIslem.Text = "Son \u0130\u015Flem: Hasta silindi - " + DateTime.Now.ToString("HH:mm:ss");
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Silme ba\u015Far\u0131s\u0131z.\nHata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Tablodan bir kay\u0131t se\u00E7in.", "Uyar\u0131"); return; }
            if (!VeriDogrula()) return;
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE tblHastalar SET hAd=@p1,hSoyad=@p2,hTc=@p3,hTel=@p4,hYas=@p5,hCinsiyet=@p6,hSikayet=@p7,kTarih=@p8,hDurum=@p9,hBolum=@p10,hExMi=@p11 WHERE ID=@p12", bag);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text);
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", txtTc.Text);
                    cmd.Parameters.AddWithValue("@p4", txtTel.Text);
                    cmd.Parameters.AddWithValue("@p5", int.Parse(txtYas.Text));
                    cmd.Parameters.AddWithValue("@p6", cmbCinsiyet.Text);
                    cmd.Parameters.AddWithValue("@p7", txtSikayet.Text);
                    cmd.Parameters.AddWithValue("@p8", dtpTarih.Value);
                    cmd.Parameters.AddWithValue("@p9", cmbDurum.SelectedIndex >= 0 ? cmbDurum.SelectedIndex + 1 : 1);
                    cmd.Parameters.AddWithValue("@p10", cmbBolum.SelectedIndex >= 0 ? cmbBolum.SelectedIndex + 1 : 1);
                    cmd.Parameters.AddWithValue("@p11", rbExEvet.Checked);
                    cmd.Parameters.AddWithValue("@p12", txtID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Hasta g\u00FCncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();
                    lblSonIslem.Text = "Son \u0130\u015Flem: Hasta g\u00FCncellendi - " + DateTime.Now.ToString("HH:mm:ss");
                }
            }
            catch (Exception ex)
            { MessageBox.Show("G\u00FCncelleme ba\u015Far\u0131s\u0131z.\nHata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Oturumu kapatmak istedi\u011Finize emin misiniz?", "\u00C7\u0131k\u0131\u015F", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form2 giris = new Form2();
                giris.Show();
                this.Close();
            }
        }

        private void DgvtblHastalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int s = e.RowIndex;
            txtID.Text = dgvtblHastalar.Rows[s].Cells[0].Value?.ToString();
            txtAd.Text = dgvtblHastalar.Rows[s].Cells[1].Value?.ToString();
            txtSoyad.Text = dgvtblHastalar.Rows[s].Cells[2].Value?.ToString();
            txtTc.Text = dgvtblHastalar.Rows[s].Cells[3].Value?.ToString();
            txtTel.Text = dgvtblHastalar.Rows[s].Cells[4].Value?.ToString();
            txtYas.Text = dgvtblHastalar.Rows[s].Cells[5].Value?.ToString();
            cmbCinsiyet.Text = dgvtblHastalar.Rows[s].Cells[6].Value?.ToString();
            txtSikayet.Text = dgvtblHastalar.Rows[s].Cells[7].Value?.ToString();
            dtpTarih.Text = dgvtblHastalar.Rows[s].Cells[8].Value?.ToString();
            cmbDurum.Text = dgvtblHastalar.Rows[s].Cells[9].Value?.ToString();
            cmbBolum.Text = dgvtblHastalar.Rows[s].Cells[10].Value?.ToString();
            if (dgvtblHastalar.Rows[s].Cells[11].Value?.ToString() == "True")
                rbExEvet.Checked = true;
            else
                rbExHayir.Checked = true;
        }

        private void FormuTemizle()
        {
            txtID.Clear(); txtTc.Clear(); txtAd.Clear(); txtSoyad.Clear();
            txtTel.Clear(); txtYas.Clear(); txtSikayet.Clear();
            cmbCinsiyet.SelectedIndex = -1;
            cmbDurum.SelectedIndex = -1;
            cmbBolum.SelectedIndex = -1;
            rbExHayir.Checked = true;
            txtAd.Focus();
        }

        private void DurumGuncelle()
        {
            int toplam = 0;
            if (dgvtblHastalar.DataSource != null)
                toplam = ((DataTable)dgvtblHastalar.DataSource).DefaultView.Count;
            lblKayitSayisi.Text = "Toplam: " + toplam + " kay\u0131t";
        }
    }
}