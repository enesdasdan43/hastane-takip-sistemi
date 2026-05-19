using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace hastane_takip_kayit
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.Load += (s, e) => Listele();
            dgvDoktorlar.CellClick += DgvDoktorlar_CellClick;
            btnListele.Click += (s, e) => Listele();
            btnKaydet.Click += BtnKaydet_Click;
            btnSil.Click += BtnSil_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnTemizle.Click += (s, e) => FormuTemizle();
            btnAnaSayfa.Click += (s, e) => this.Close();
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM tblDoktorlar", bag);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDoktorlar.DataSource = dt;

                    if (dgvDoktorlar.Columns.Count > 0)
                    {
                        dgvDoktorlar.Columns["ID"].HeaderText = "Doktor No";
                        dgvDoktorlar.Columns["dAd"].HeaderText = "Ad\u0131";
                        dgvDoktorlar.Columns["dSoyad"].HeaderText = "Soyad\u0131";
                        dgvDoktorlar.Columns["dBrans"].HeaderText = "Bran\u015F";
                        dgvDoktorlar.Columns["dTel"].HeaderText = "Telefon";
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
            if (string.IsNullOrWhiteSpace(txtDAd.Text) || string.IsNullOrWhiteSpace(txtDSoyad.Text))
            { MessageBox.Show("Ad ve Soyad bo\u015F b\u0131rak\u0131lamaz!", "Uyar\u0131"); return; }
            if (cmbBrans.SelectedIndex < 0)
            { MessageBox.Show("Bran\u015F se\u00E7iniz!", "Uyar\u0131"); return; }
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO tblDoktorlar (dAd,dSoyad,dBrans,dTel) VALUES (@p1,@p2,@p3,@p4)", bag);
                    cmd.Parameters.AddWithValue("@p1", txtDAd.Text);
                    cmd.Parameters.AddWithValue("@p2", txtDSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", cmbBrans.Text);
                    cmd.Parameters.AddWithValue("@p4", txtDTel.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Doktor kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele(); FormuTemizle();
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDID.Text)) { MessageBox.Show("Tablodan bir kay\u0131t se\u00E7in.", "Uyar\u0131"); return; }
            if (MessageBox.Show("Bu kayd\u0131 silmek istedi\u011Finize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM tblDoktorlar WHERE ID=@p1", bag);
                    cmd.Parameters.AddWithValue("@p1", txtDID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kay\u0131t silindi.", "Bilgi"); Listele(); FormuTemizle();
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDID.Text)) { MessageBox.Show("Tablodan bir kay\u0131t se\u00E7in.", "Uyar\u0131"); return; }
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE tblDoktorlar SET dAd=@p1,dSoyad=@p2,dBrans=@p3,dTel=@p4 WHERE ID=@p5", bag);
                    cmd.Parameters.AddWithValue("@p1", txtDAd.Text);
                    cmd.Parameters.AddWithValue("@p2", txtDSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", cmbBrans.Text);
                    cmd.Parameters.AddWithValue("@p4", txtDTel.Text);
                    cmd.Parameters.AddWithValue("@p5", txtDID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Doktor g\u00FCncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvDoktorlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int s = e.RowIndex;
            txtDID.Text = dgvDoktorlar.Rows[s].Cells[0].Value?.ToString();
            txtDAd.Text = dgvDoktorlar.Rows[s].Cells[1].Value?.ToString();
            txtDSoyad.Text = dgvDoktorlar.Rows[s].Cells[2].Value?.ToString();
            cmbBrans.Text = dgvDoktorlar.Rows[s].Cells[3].Value?.ToString();
            txtDTel.Text = dgvDoktorlar.Rows[s].Cells[4].Value?.ToString();
        }

        private void FormuTemizle()
        {
            txtDID.Clear(); txtDAd.Clear(); txtDSoyad.Clear(); txtDTel.Clear();
            cmbBrans.SelectedIndex = -1;
            txtDAd.Focus();
        }
    }
}
