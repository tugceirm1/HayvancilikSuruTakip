using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace HayvancilikSuruTakip
{
    partial class AnalizRaporForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblBaslik;
        private Label lblBaslangic;
        private Label lblBitis;
        private Label lblHayvanSayisi;
        private Label lblToplamSut;
        private Label lblOrtalamaSut;
        private Label lblSaglik;

        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;

        private Button btnRaporla;
        private Button btnYenile;
        private Button btnDisaAktar;

        private Chart chartGunlukVerim;
        private Chart chartHayvanVerim;

        private DataGridView dgvRapor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.lblBitis = new System.Windows.Forms.Label();
            this.lblHayvanSayisi = new System.Windows.Forms.Label();
            this.lblToplamSut = new System.Windows.Forms.Label();
            this.lblOrtalamaSut = new System.Windows.Forms.Label();
            this.lblSaglik = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnRaporla = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.chartGunlukVerim = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartHayvanVerim = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukVerim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHayvanVerim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(51)))), ((int)(((byte)(75)))));
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(1200, 70);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "SÜRÜ ANALİZ VE RAPORLAMA PANELİ";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(25, 85);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(143, 25);
            this.lblBaslangic.TabIndex = 1;
            this.lblBaslangic.Text = "Başlangıç Tarihi";
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(270, 85);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(98, 25);
            this.lblBitis.TabIndex = 2;
            this.lblBitis.Text = "Bitiş Tarihi";
            // 
            // lblHayvanSayisi
            // 
            this.lblHayvanSayisi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblHayvanSayisi.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHayvanSayisi.ForeColor = System.Drawing.Color.White;
            this.lblHayvanSayisi.Location = new System.Drawing.Point(25, 175);
            this.lblHayvanSayisi.Name = "lblHayvanSayisi";
            this.lblHayvanSayisi.Size = new System.Drawing.Size(270, 85);
            this.lblHayvanSayisi.TabIndex = 8;
            this.lblHayvanSayisi.Text = "Toplam Hayvan: 0";
            this.lblHayvanSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblToplamSut
            // 
            this.lblToplamSut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblToplamSut.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblToplamSut.ForeColor = System.Drawing.Color.White;
            this.lblToplamSut.Location = new System.Drawing.Point(320, 175);
            this.lblToplamSut.Name = "lblToplamSut";
            this.lblToplamSut.Size = new System.Drawing.Size(270, 85);
            this.lblToplamSut.TabIndex = 9;
            this.lblToplamSut.Text = "Toplam Süt: 0 L";
            this.lblToplamSut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrtalamaSut
            // 
            this.lblOrtalamaSut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.lblOrtalamaSut.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblOrtalamaSut.ForeColor = System.Drawing.Color.White;
            this.lblOrtalamaSut.Location = new System.Drawing.Point(615, 175);
            this.lblOrtalamaSut.Name = "lblOrtalamaSut";
            this.lblOrtalamaSut.Size = new System.Drawing.Size(270, 85);
            this.lblOrtalamaSut.TabIndex = 10;
            this.lblOrtalamaSut.Text = "Ortalama Süt: 0 L";
            this.lblOrtalamaSut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSaglik
            // 
            this.lblSaglik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(88)))), ((int)(((byte)(12)))));
            this.lblSaglik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSaglik.ForeColor = System.Drawing.Color.White;
            this.lblSaglik.Location = new System.Drawing.Point(910, 175);
            this.lblSaglik.Name = "lblSaglik";
            this.lblSaglik.Size = new System.Drawing.Size(265, 85);
            this.lblSaglik.TabIndex = 11;
            this.lblSaglik.Text = "Sağlık Kayıtları: 0";
            this.lblSaglik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(25, 115);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(220, 32);
            this.dtpBaslangic.TabIndex = 3;
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(270, 115);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(220, 32);
            this.dtpBitis.TabIndex = 4;
            // 
            // btnRaporla
            // 
            this.btnRaporla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRaporla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporla.ForeColor = System.Drawing.Color.White;
            this.btnRaporla.Location = new System.Drawing.Point(515, 105);
            this.btnRaporla.Name = "btnRaporla";
            this.btnRaporla.Size = new System.Drawing.Size(200, 45);
            this.btnRaporla.TabIndex = 5;
            this.btnRaporla.Text = "RAPORLA";
            this.btnRaporla.UseVisualStyleBackColor = false;
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(735, 105);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(200, 45);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Text = "YENİLE";
            this.btnYenile.UseVisualStyleBackColor = false;
            // 
            // btnDisaAktar
            // 
            this.btnDisaAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnDisaAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Location = new System.Drawing.Point(955, 105);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(220, 45);
            this.btnDisaAktar.TabIndex = 7;
            this.btnDisaAktar.Text = "DIŞA AKTAR";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            // 
            // chartGunlukVerim
            // 
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.Title = "Tarih";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisY.Title = "Süt Miktarı (L)";
            chartArea1.Name = "GunlukAlan";
            this.chartGunlukVerim.ChartAreas.Add(chartArea1);
            this.chartGunlukVerim.Location = new System.Drawing.Point(25, 280);
            this.chartGunlukVerim.Name = "chartGunlukVerim";
            series1.BorderWidth = 3;
            series1.ChartArea = "GunlukAlan";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Color = System.Drawing.Color.RoyalBlue;
            series1.MarkerSize = 7;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "GunlukVerim";
            this.chartGunlukVerim.Series.Add(series1);
            this.chartGunlukVerim.Size = new System.Drawing.Size(565, 300);
            this.chartGunlukVerim.TabIndex = 12;
            title1.Name = "Title1";
            title1.Text = "Günlük Süt Verimi";
            this.chartGunlukVerim.Titles.Add(title1);
            // 
            // chartHayvanVerim
            // 
            chartArea2.AxisX.MajorGrid.Enabled = false;
            chartArea2.AxisX.Title = "Küpe Numarası";
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea2.AxisY.Title = "Ortalama Süt (L)";
            chartArea2.Name = "HayvanAlan";
            this.chartHayvanVerim.ChartAreas.Add(chartArea2);
            this.chartHayvanVerim.Location = new System.Drawing.Point(610, 280);
            this.chartHayvanVerim.Name = "chartHayvanVerim";
            series2.ChartArea = "HayvanAlan";
            series2.Color = System.Drawing.Color.SeaGreen;
            series2.Name = "HayvanVerim";
            this.chartHayvanVerim.Series.Add(series2);
            this.chartHayvanVerim.Size = new System.Drawing.Size(565, 300);
            this.chartHayvanVerim.TabIndex = 13;
            title2.Name = "Title1";
            title2.Text = "Hayvanlara Göre Ortalama Verim";
            this.chartHayvanVerim.Titles.Add(title2);
            // 
            // dgvRapor
            // 
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.BackgroundColor = System.Drawing.Color.White;
            this.dgvRapor.ColumnHeadersHeight = 29;
            this.dgvRapor.Location = new System.Drawing.Point(25, 600);
            this.dgvRapor.MultiSelect = false;
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.RowHeadersWidth = 51;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(1150, 175);
            this.dgvRapor.TabIndex = 14;
            // 
            // AnalizRaporForm
            // 
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblBaslangic);
            this.Controls.Add(this.lblBitis);
            this.Controls.Add(this.dtpBaslangic);
            this.Controls.Add(this.dtpBitis);
            this.Controls.Add(this.btnRaporla);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.lblHayvanSayisi);
            this.Controls.Add(this.lblToplamSut);
            this.Controls.Add(this.lblOrtalamaSut);
            this.Controls.Add(this.lblSaglik);
            this.Controls.Add(this.chartGunlukVerim);
            this.Controls.Add(this.chartHayvanVerim);
            this.Controls.Add(this.dgvRapor);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Name = "AnalizRaporForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sürü Analiz ve Raporlama Paneli";
            this.Load += new System.EventHandler(this.AnalizRaporForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukVerim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHayvanVerim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}