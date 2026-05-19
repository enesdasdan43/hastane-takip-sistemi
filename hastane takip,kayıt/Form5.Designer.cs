namespace hastane_takip_kayit
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblErkek = new System.Windows.Forms.Label();
            this.lblKadin = new System.Windows.Forms.Label();
            this.lblEx = new System.Windows.Forms.Label();
            this.lblOrtYas = new System.Windows.Forms.Label();
            this.chartCinsiyet = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartBolum = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDoktor = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartCinsiyet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBolum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoktor)).BeginInit();
            this.SuspendLayout();
            // lblBaslik
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.lblBaslik.Location = new System.Drawing.Point(10, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(400, 35);
            this.lblBaslik.Text = "\u0130statistik Paneli";
            // lblToplam
            this.lblToplam.AutoSize = true;
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblToplam.Location = new System.Drawing.Point(15, 55);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Text = "Toplam Hasta: -";
            // lblErkek
            this.lblErkek.AutoSize = true;
            this.lblErkek.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblErkek.ForeColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.lblErkek.Location = new System.Drawing.Point(15, 80);
            this.lblErkek.Name = "lblErkek";
            this.lblErkek.Text = "Erkek: -";
            // lblKadin
            this.lblKadin.AutoSize = true;
            this.lblKadin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKadin.ForeColor = System.Drawing.Color.FromArgb(233, 30, 99);
            this.lblKadin.Location = new System.Drawing.Point(150, 80);
            this.lblKadin.Name = "lblKadin";
            this.lblKadin.Text = "Kad\u0131n: -";
            // lblEx
            this.lblEx.AutoSize = true;
            this.lblEx.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEx.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.lblEx.Location = new System.Drawing.Point(300, 80);
            this.lblEx.Name = "lblEx";
            this.lblEx.Text = "Ex Olan: -";
            // lblOrtYas
            this.lblOrtYas.AutoSize = true;
            this.lblOrtYas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOrtYas.Location = new System.Drawing.Point(450, 80);
            this.lblOrtYas.Name = "lblOrtYas";
            this.lblOrtYas.Text = "Ort. Ya\u015F: -";
            // chartCinsiyet
            chartArea1.Name = "ChartArea1";
            this.chartCinsiyet.ChartAreas.Add(chartArea1);
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Name = "Cinsiyet";
            this.chartCinsiyet.Series.Add(series1);
            this.chartCinsiyet.Location = new System.Drawing.Point(10, 110);
            this.chartCinsiyet.Name = "chartCinsiyet";
            this.chartCinsiyet.Size = new System.Drawing.Size(280, 220);
            this.chartCinsiyet.Titles.Add("Cinsiyet Da\u011F\u0131l\u0131m\u0131");
            // chartBolum
            chartArea2.Name = "ChartArea2";
            this.chartBolum.ChartAreas.Add(chartArea2);
            series2.Name = "Bolum";
            this.chartBolum.Series.Add(series2);
            this.chartBolum.Location = new System.Drawing.Point(300, 110);
            this.chartBolum.Name = "chartBolum";
            this.chartBolum.Size = new System.Drawing.Size(280, 220);
            this.chartBolum.Titles.Add("B\u00F6l\u00FCm Da\u011F\u0131l\u0131m\u0131");
            // chartDoktor
            chartArea3.Name = "ChartArea3";
            this.chartDoktor.ChartAreas.Add(chartArea3);
            series3.Name = "Doktor";
            this.chartDoktor.Series.Add(series3);
            this.chartDoktor.Location = new System.Drawing.Point(590, 110);
            this.chartDoktor.Name = "chartDoktor";
            this.chartDoktor.Size = new System.Drawing.Size(280, 220);
            this.chartDoktor.Titles.Add("Doktor Ba\u015F\u0131na Randevu");
            // Form5
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 240, 248);
            this.ClientSize = new System.Drawing.Size(880, 345);
            this.Controls.Add(this.chartDoktor);
            this.Controls.Add(this.chartBolum);
            this.Controls.Add(this.chartCinsiyet);
            this.Controls.Add(this.lblOrtYas);
            this.Controls.Add(this.lblEx);
            this.Controls.Add(this.lblKadin);
            this.Controls.Add(this.lblErkek);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "\u0130statistikler";
            ((System.ComponentModel.ISupportInitialize)(this.chartCinsiyet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBolum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoktor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBaslik;
        internal System.Windows.Forms.Label lblToplam;
        internal System.Windows.Forms.Label lblErkek;
        internal System.Windows.Forms.Label lblKadin;
        internal System.Windows.Forms.Label lblEx;
        internal System.Windows.Forms.Label lblOrtYas;
        internal System.Windows.Forms.DataVisualization.Charting.Chart chartCinsiyet;
        internal System.Windows.Forms.DataVisualization.Charting.Chart chartBolum;
        internal System.Windows.Forms.DataVisualization.Charting.Chart chartDoktor;
    }
}
