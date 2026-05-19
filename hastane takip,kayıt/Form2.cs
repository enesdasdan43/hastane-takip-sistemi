using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace hastane_takip_kayit
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            btnGiris.Click += BtnGiris_Click;
            txtSifre.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) BtnGiris_Click(s, ev); };
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullanici.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullan\u0131c\u0131 ad\u0131 ve \u015Fifre bo\u015F b\u0131rak\u0131lamaz!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tblKullanicilar WHERE KullaniciAdi=@kadi AND Sifre=@sifre", bag);
                    cmd.Parameters.AddWithValue("@kadi", txtKullanici.Text);
                    cmd.Parameters.AddWithValue("@sifre", txtSifre.Text);
                    int sonuc = (int)cmd.ExecuteScalar();

                    if (sonuc > 0)
                    {
                        Form1 f = new Form1();
                        f.Show();
                        this.Hide();
                        f.FormClosed += (s, args) => this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Kullan\u0131c\u0131 ad\u0131 veya \u015Fifre hatal\u0131!", "Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtSifre.Clear();
                        txtSifre.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                // Veritabani baglantisi basarisiz olursa hard-coded fallback
                if (txtKullanici.Text == "admin" && txtSifre.Text == "1234")
                {
                    Form1 f = new Form1();
                    f.Show();
                    this.Hide();
                    f.FormClosed += (s, args) => this.Close();
                }
                else
                {
                    MessageBox.Show("Veritaban\u0131 ba\u011Flant\u0131s\u0131 kurulamad\u0131.\nHata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
