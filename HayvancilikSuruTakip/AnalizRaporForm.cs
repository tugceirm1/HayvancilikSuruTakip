using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;
using System.Text;

namespace HayvancilikSuruTakip
{
    public partial class AnalizRaporForm : Form
    {
        private string connectionString =
            @"Server=localhost\SQLEXPRESS21;
            Database=HayvancilikDB;
            Integrated Security=True;
            TrustServerCertificate=True;";

        public AnalizRaporForm()
      
        {
            InitializeComponent();

            this.Load += AnalizRaporForm_Load;
            btnRaporla.Click += btnRaporla_Click;
            btnYenile.Click += (s, e) => RaporlariYukle();
            btnDisaAktar.Click += btnDisaAktar_Click;
        }

        private void AnalizRaporForm_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today.AddDays(-30);
            dtpBitis.Value = DateTime.Today;

            RaporlariYukle();
        }

        private void RaporlariYukle()
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show(
                    "Başlangıç tarihi bitiş tarihinden büyük olamaz.");
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    // TOPLAM HAYVAN SAYISI
                    SqlCommand cmdHayvan = new SqlCommand(
                        "SELECT COUNT(*) FROM Hayvanlar", conn);

                    lblHayvanSayisi.Text =
                        "Toplam Hayvan: " + cmdHayvan.ExecuteScalar();

                    // SUT ISTATISTIKLERI
                    string sorgu = @"SELECT
                        ISNULL(SUM(SutMiktari), 0) AS Toplam,
                        AVG(CAST(SutMiktari AS decimal(18,2))) AS Ortalama
                        FROM VerimKayitlari
                        WHERE Tarih BETWEEN @Baslangic AND @Bitis";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue(
                        "@Baslangic", dtpBaslangic.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@Bitis", dtpBitis.Value.Date);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            lblToplamSut.Text =
                                "Toplam Süt: " +
                                Convert.ToDecimal(dr["Toplam"])
                                .ToString("F2") + " L";

                            lblOrtalamaSut.Text =
                                dr["Ortalama"] == DBNull.Value
                                ? "Ortalama Süt: Veri yok"
                                : "Ortalama Süt: " +
                                Convert.ToDecimal(dr["Ortalama"])
                                .ToString("F2") + " L";
                        }
                    }

                    // RAPOR TABLOSU
                    string raporSorgu = @"SELECT
                        H.KupeNo,
                        COUNT(V.VerimID) AS KayitSayisi,
                        SUM(V.SutMiktari) AS ToplamSut,
                        AVG(CAST(V.SutMiktari AS decimal(18,2)))
                        AS OrtalamaSut
                        FROM VerimKayitlari V
                        INNER JOIN Hayvanlar H
                        ON V.HayvanID = H.HayvanID
                        WHERE V.Tarih BETWEEN @Baslangic AND @Bitis
                        GROUP BY H.HayvanID, H.KupeNo
                        ORDER BY H.KupeNo";

                    SqlDataAdapter da =
                        new SqlDataAdapter(raporSorgu, conn);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@Baslangic", dtpBaslangic.Value.Date);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@Bitis", dtpBitis.Value.Date);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvRapor.DataSource = dt;

                    dgvRapor.Columns["KupeNo"].HeaderText =
                        "Küpe Numarası";

                    dgvRapor.Columns["KayitSayisi"].HeaderText =
                        "Kayıt Sayısı";

                    dgvRapor.Columns["ToplamSut"].HeaderText =
                        "Toplam Süt (L)";

                    dgvRapor.Columns["OrtalamaSut"].HeaderText =
                        "Ortalama Süt (L)";

                    dgvRapor.Columns["ToplamSut"]
                        .DefaultCellStyle.Format = "N2";

                    dgvRapor.Columns["OrtalamaSut"]
                        .DefaultCellStyle.Format = "N2";

                    dgvRapor.ClearSelection();

                    string saglikSorgu = @"SELECT COUNT(*)
    FROM SaglikKayitlari
    WHERE KayitTarihi BETWEEN @Baslangic AND @Bitis";

                    SqlCommand cmdSaglik = new SqlCommand(saglikSorgu, conn);

                    cmdSaglik.Parameters.AddWithValue(
                        "@Baslangic", dtpBaslangic.Value.Date);

                    cmdSaglik.Parameters.AddWithValue(
                        "@Bitis", dtpBitis.Value.Date);

                    int saglikSayisi =
                        Convert.ToInt32(cmdSaglik.ExecuteScalar());

                    string asiSorgu = @"SELECT COUNT(*)
    FROM AsiKayitlari
    WHERE UygulamaTarihi BETWEEN @Baslangic AND @Bitis";

                    SqlCommand cmdAsi = new SqlCommand(asiSorgu, conn);

                    cmdAsi.Parameters.AddWithValue(
                        "@Baslangic", dtpBaslangic.Value.Date);

                    cmdAsi.Parameters.AddWithValue(
                        "@Bitis", dtpBitis.Value.Date);

                    int asiSayisi =
                        Convert.ToInt32(cmdAsi.ExecuteScalar());

                    lblSaglik.Text = "Sağlık Kaydı: " + saglikSayisi
                        + "\nAşı Kaydı: " + asiSayisi;
                }

                GrafikleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor hatası: " + ex.Message);
            }
        }

        private void GrafikleriYukle()
        {
            chartGunlukVerim.Series["GunlukVerim"]
                .Points.Clear();

            chartHayvanVerim.Series["HayvanVerim"]
                .Points.Clear();

            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                // GUNLUK SUT VERIMI
                string sorgu1 = @"SELECT Tarih,
                    SUM(SutMiktari) AS ToplamSut
                    FROM VerimKayitlari
                    WHERE Tarih BETWEEN @Baslangic AND @Bitis
                    GROUP BY Tarih
                    ORDER BY Tarih";

                SqlCommand cmd1 = new SqlCommand(sorgu1, conn);

                cmd1.Parameters.AddWithValue(
                    "@Baslangic", dtpBaslangic.Value.Date);

                cmd1.Parameters.AddWithValue(
                    "@Bitis", dtpBitis.Value.Date);

                chartGunlukVerim.Series["GunlukVerim"]
                    .XValueType = ChartValueType.DateTime;

                using (SqlDataReader dr = cmd1.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        DateTime tarih =
                            Convert.ToDateTime(dr["Tarih"]);

                        double toplam =
                            Convert.ToDouble(dr["ToplamSut"]);

                        chartGunlukVerim.Series["GunlukVerim"]
                            .Points.AddXY(tarih.ToOADate(), toplam);
                    }
                }

                chartGunlukVerim.ChartAreas[0]
                    .AxisX.LabelStyle.Format = "dd.MM";

                // HAYVANLARA GORE ORTALAMA VERIM
                string sorgu2 = @"SELECT H.KupeNo,
                    AVG(CAST(V.SutMiktari AS decimal(18,2)))
                    AS OrtalamaSut
                    FROM VerimKayitlari V
                    INNER JOIN Hayvanlar H
                    ON V.HayvanID = H.HayvanID
                    WHERE V.Tarih BETWEEN @Baslangic AND @Bitis
                    GROUP BY H.HayvanID, H.KupeNo
                    ORDER BY H.KupeNo";

                SqlCommand cmd2 = new SqlCommand(sorgu2, conn);

                cmd2.Parameters.AddWithValue(
                    "@Baslangic", dtpBaslangic.Value.Date);

                cmd2.Parameters.AddWithValue(
                    "@Bitis", dtpBitis.Value.Date);

                using (SqlDataReader dr = cmd2.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string kupeNo = dr["KupeNo"].ToString();

                        double ortalama =
                            Convert.ToDouble(dr["OrtalamaSut"]);

                        chartHayvanVerim.Series["HayvanVerim"]
                            .Points.AddXY(kupeNo, ortalama);
                    }
                }

                chartHayvanVerim.ChartAreas[0]
                    .AxisX.Interval = 1;
            }
        }

        private void btnRaporla_Click(object sender, EventArgs e)
        {
            RaporlariYukle();
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak kayıt bulunamadı.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Uyumlu CSV (*.csv)|*.csv";
                sfd.FileName = "Surü_Verim_Raporu_" +
                    DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();

                        // SUTUN BASLIKLARI
                        for (int i = 0; i < dgvRapor.Columns.Count; i++)
                        {
                            sb.Append(dgvRapor.Columns[i].HeaderText);

                            if (i < dgvRapor.Columns.Count - 1)
                                sb.Append(";");
                        }

                        sb.AppendLine();

                        // TABLO VERILERI
                        foreach (DataGridViewRow row in dgvRapor.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            for (int i = 0; i < dgvRapor.Columns.Count; i++)
                            {
                                string deger = Convert.ToString(
                                    row.Cells[i].FormattedValue);

                                sb.Append("\"" +
                                    deger.Replace("\"", "\"\"") + "\"");

                                if (i < dgvRapor.Columns.Count - 1)
                                    sb.Append(";");
                            }

                            sb.AppendLine();
                        }

                        File.WriteAllText(
                            sfd.FileName,
                            sb.ToString(),
                            new UTF8Encoding(true));

                        MessageBox.Show(
                            "Rapor başarıyla dışa aktarıldı.",
                            "Başarılı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Aktarma hatası: " + ex.Message);
                    }
                }
            }
        }
      
    


        private void AnalizRaporForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}