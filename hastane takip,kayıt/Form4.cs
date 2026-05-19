using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace hastane_takip_kayit
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.Load += Form4_Load;
            dgvRandevular.CellClick += DgvRandevular_CellClick;
            btnListele.Click += (s, e) => Listele();
            btnKaydet.Click += BtnKaydet_Click;
            btnSil.Click += BtnSil_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
            btnAnaSayfa.Click += (s, e) => this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            ComboBoxlariDoldur();
            Listele();
        }

        private void ComboBoxlariDoldur()
        {
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    // Hasta listesi
                    SqlDataAdapter daH = new SqlDataAdapter("SELECT ID, hAd + ' ' + hSoyad AS AdSoyad FROM tblHastalar ORDER BY hAd", bag);
                    DataTable dtH = new DataTable();
                    daH.Fill(dtH);
                    cmbHasta.DataSource = dtH;
                    cmbHasta.DisplayMember = "AdSoyad";
                    cmbHasta.ValueMember = "ID";
                    cmbHasta.SelectedIndex = -1;

                    // Doktor listesi
                    SqlDataAdapter daD = new SqlDataAdapter("SELECT ID, 'Dr. ' + dAd + ' ' + dSoyad + ' (' + dBrans + ')' AS AdBrans FROM tblDoktorlar ORDER BY dAd", bag);
                    DataTable dtD = new DataTable();
                    daD.Fill(dtD);
                    cmbDoktor.DataSource = dtD;
                    cmbDoktor.DisplayMember = "AdBrans";
                    cmbDoktor.ValueMember = "ID";
                    cmbDoktor.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ComboBox doldurma hatas\u0131: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    string sorgu = @"SELECT r.ID, h.hAd + ' ' + h.hSoyad AS [Hasta], 
                        'Dr. ' + d.dAd + ' ' + d.dSoyad AS [Doktor], d.dBrans AS [Brans],
                        r.rTarih, r.rSaat, r.rDurum, r.HastaID, r.DoktorID
                        FROM tblRandevular r 
                        INNER JOIN tblHastalar h ON r.HastaID = h.ID 
                        INNER JOIN tblDoktorlar d ON r.DoktorID = d.ID
                        ORDER BY r.rTarih DESC, r.rSaat";
                    SqlDataAdapter da = new SqlDataAdapter(sorgu, bag);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvRandevular.DataSource = dt;

                    if (dgvRandevular.Columns.Count > 0)
                    {
                        dgvRandevular.Columns["ID"].HeaderText = "Randevu No";
                        dgvRandevular.Columns["Hasta"].HeaderText = "Hasta Ad\u0131";
                        dgvRandevular.Columns["Doktor"].HeaderText = "Doktor";
                        dgvRandevular.Columns["Brans"].HeaderText = "Bran\u015F";
                        dgvRandevular.Columns["rTarih"].HeaderText = "Tarih";
                        dgvRandevular.Columns["rSaat"].HeaderText = "Saat";
                        dgvRandevular.Columns["rDurum"].HeaderText = "Durum";
                        dgvRandevular.Columns["HastaID"].Visible = false;
                        dgvRandevular.Columns["DoktorID"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "SQL Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbHasta.SelectedIndex < 0 || cmbDoktor.SelectedIndex < 0)
            { MessageBox.Show("Hasta ve Doktor se\u00E7iniz!", "Uyar\u0131"); return; }
            if (cmbSaat.SelectedIndex < 0)
            { MessageBox.Show("Saat se\u00E7iniz!", "Uyar\u0131"); return; }
            if (cmbRDurum.SelectedIndex < 0)
            { MessageBox.Show("Durum se\u00E7iniz!", "Uyar\u0131"); return; }
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO tblRandevular (HastaID,DoktorID,rTarih,rSaat,rDurum) VALUES (@p1,@p2,@p3,@p4,@p5)", bag);
                    cmd.Parameters.AddWithValue("@p1", cmbHasta.SelectedValue);
                    cmd.Parameters.AddWithValue("@p2", cmbDoktor.SelectedValue);
                    cmd.Parameters.AddWithValue("@p3", dtpRTarih.Value);
                    cmd.Parameters.AddWithValue("@p4", cmbSaat.Text);
                    cmd.Parameters.AddWithValue("@p5", cmbRDurum.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Randevu kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele(); FormuTemizle();
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRID.Text)) { MessageBox.Show("Tablodan bir kay\u0131t se\u00E7in.", "Uyar\u0131"); return; }
            if (MessageBox.Show("Bu kayd\u0131 silmek istedi\u011Finize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM tblRandevular WHERE ID=@p1", bag);
                    cmd.Parameters.AddWithValue("@p1", txtRID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kay\u0131t silindi.", "Bilgi"); Listele(); FormuTemizle();
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRID.Text)) { MessageBox.Show("Tablodan bir kay\u0131t se\u00E7in.", "Uyar\u0131"); return; }
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE tblRandevular SET HastaID=@p1,DoktorID=@p2,rTarih=@p3,rSaat=@p4,rDurum=@p5 WHERE ID=@p6", bag);
                    cmd.Parameters.AddWithValue("@p1", cmbHasta.SelectedValue);
                    cmd.Parameters.AddWithValue("@p2", cmbDoktor.SelectedValue);
                    cmd.Parameters.AddWithValue("@p3", dtpRTarih.Value);
                    cmd.Parameters.AddWithValue("@p4", cmbSaat.Text);
                    cmd.Parameters.AddWithValue("@p5", cmbRDurum.Text);
                    cmd.Parameters.AddWithValue("@p6", txtRID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Randevu g\u00FCncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int s = e.RowIndex;
            txtRID.Text = dgvRandevular.Rows[s].Cells["ID"].Value?.ToString();
            dtpRTarih.Text = dgvRandevular.Rows[s].Cells["rTarih"].Value?.ToString();
            cmbSaat.Text = dgvRandevular.Rows[s].Cells["rSaat"].Value?.ToString();
            cmbRDurum.Text = dgvRandevular.Rows[s].Cells["rDurum"].Value?.ToString();

            string hastaID = dgvRandevular.Rows[s].Cells["HastaID"].Value?.ToString();
            string doktorID = dgvRandevular.Rows[s].Cells["DoktorID"].Value?.ToString();
            if (hastaID != null) cmbHasta.SelectedValue = int.Parse(hastaID);
            if (doktorID != null) cmbDoktor.SelectedValue = int.Parse(doktorID);
        }

        private void FormuTemizle()
        {
            txtRID.Clear();
            cmbHasta.SelectedIndex = -1;
            cmbDoktor.SelectedIndex = -1;
            cmbSaat.SelectedIndex = -1;
            cmbRDurum.SelectedIndex = -1;
        }
    }
}
