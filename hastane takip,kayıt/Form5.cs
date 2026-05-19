using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace hastane_takip_kayit
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            this.Load += Form5_Load;
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            IstatistikleriYukle();
        }

        private void IstatistikleriYukle()
        {
            try
            {
                using (SqlConnection bag = new SqlConnection(BaglantiYardimcisi.ConnectionString))
                {
                    bag.Open();

                    // Genel istatistikler
                    SqlCommand cmdGenel = new SqlCommand(
                        @"SELECT COUNT(*) AS Toplam, 
                          SUM(CASE WHEN hCinsiyet='Erkek' THEN 1 ELSE 0 END) AS Erkek, 
                          SUM(CASE WHEN hCinsiyet=N'Kadin' THEN 1 ELSE 0 END) AS Kadin, 
                          SUM(CASE WHEN hExMi=1 THEN 1 ELSE 0 END) AS ExOlan, 
                          AVG(hYas) AS OrtYas FROM tblHastalar", bag);
                    SqlDataReader dr = cmdGenel.ExecuteReader();
                    if (dr.Read())
                    {
                        lblToplam.Text = "Toplam Hasta: " + dr["Toplam"];
                        lblErkek.Text = "Erkek: " + dr["Erkek"];
                        lblKadin.Text = "Kad\u0131n: " + dr["Kadin"];
                        lblEx.Text = "Ex Olan: " + dr["ExOlan"];
                        lblOrtYas.Text = "Ort. Ya\u015F: " + dr["OrtYas"];
                    }
                    dr.Close();

                    // Cinsiyet dagilimi - Pie chart
                    SqlDataAdapter daCins = new SqlDataAdapter("SELECT hCinsiyet, COUNT(*) AS Sayi FROM tblHastalar GROUP BY hCinsiyet", bag);
                    DataTable dtCins = new DataTable();
                    daCins.Fill(dtCins);
                    chartCinsiyet.Series[0].Points.Clear();
                    foreach (DataRow row in dtCins.Rows)
                    {
                        DataPoint dp = new DataPoint();
                        dp.SetValueY(Convert.ToInt32(row["Sayi"]));
                        dp.AxisLabel = row["hCinsiyet"].ToString();
                        dp.Label = row["hCinsiyet"] + " (" + row["Sayi"] + ")";
                        chartCinsiyet.Series[0].Points.Add(dp);
                    }

                    // Bolum dagilimi - Bar chart
                    SqlDataAdapter daBolum = new SqlDataAdapter(
                        @"SELECT CASE hBolum WHEN 1 THEN 'Kardiyoloji' WHEN 2 THEN N'N\u00F6roloji' 
                          WHEN 3 THEN 'Dahiliye' WHEN 4 THEN 'Ortopedi' ELSE 'Diger' END AS Bolum, 
                          COUNT(*) AS Sayi FROM tblHastalar GROUP BY hBolum", bag);
                    DataTable dtBolum = new DataTable();
                    daBolum.Fill(dtBolum);
                    chartBolum.Series[0].Points.Clear();
                    foreach (DataRow row in dtBolum.Rows)
                    {
                        chartBolum.Series[0].Points.AddXY(row["Bolum"].ToString(), Convert.ToInt32(row["Sayi"]));
                    }

                    // Doktor bazinda randevu sayisi
                    SqlDataAdapter daDoktor = new SqlDataAdapter(
                        @"SELECT d.dAd + ' ' + d.dSoyad AS Doktor, COUNT(r.ID) AS Sayi 
                          FROM tblDoktorlar d LEFT JOIN tblRandevular r ON d.ID = r.DoktorID 
                          GROUP BY d.dAd, d.dSoyad ORDER BY Sayi DESC", bag);
                    DataTable dtDoktor = new DataTable();
                    daDoktor.Fill(dtDoktor);
                    chartDoktor.Series[0].Points.Clear();
                    foreach (DataRow row in dtDoktor.Rows)
                    {
                        chartDoktor.Series[0].Points.AddXY(row["Doktor"].ToString(), Convert.ToInt32(row["Sayi"]));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "SQL Uyar\u0131", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
