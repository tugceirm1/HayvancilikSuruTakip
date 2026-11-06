using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HayvancilikSuruTakip
{
    public partial class AsiTedaviForm : Form
    {

        public AsiTedaviForm()
        {
            InitializeComponent();

            cmbIslemTuru.Items.Clear();
            cmbIslemTuru.Items.Add("Aşı");
            cmbIslemTuru.Items.Add("Tedavi");

            cmbIslemTuru.SelectedIndex = 0;
            cmbIslemTuru.DropDownStyle = ComboBoxStyle.DropDownList;

            HayvanlariYukle();
            TakvimiListele();
        }





        private void HayvanlariYukle()
        {
            string baglanti =
                @"Server=localhost\SQLEXPRESS21;Database=HayvancilikDB;Integrated Security=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(baglanti))
                {
                    string sorgu = @"
                SELECT
                    HayvanID,
                    CONCAT(KupeNo, ' - ', ISNULL(HayvanAdi, '')) AS GorunenAd
                FROM dbo.Hayvanlar
                ORDER BY KupeNo";

                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn);
                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);

                    cmbHayvan.DisplayMember = "GorunenAd";
                    cmbHayvan.ValueMember = "HayvanID";
                    cmbHayvan.DataSource = tablo;
                    cmbHayvan.SelectedIndex = -1;
                    cmbHayvan.DropDownStyle = ComboBoxStyle.DropDownList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hayvanlar yüklenemedi: " + ex.Message);
            }
        }



        private void AsiTedaviForm_Load(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {

            if (cmbHayvan.SelectedValue == null ||
                cmbHayvan.SelectedValue is DataRowView)
            {
                MessageBox.Show("Lütfen hayvan seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIslemAdi.Text))
            {
                MessageBox.Show("Lütfen işlem adını giriniz.");
                return;
            }

            int hayvanID = Convert.ToInt32(cmbHayvan.SelectedValue);
            string islemTuru = cmbIslemTuru.Text;
            string islemAdi = txtIslemAdi.Text.Trim();
            DateTime tarih = dtpIslemTarihi.Value.Date;

            string baglanti =
                @"Server=localhost\SQLEXPRESS21;Database=HayvancilikDB;Integrated Security=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(baglanti))
                {
                    conn.Open();

                    if (islemTuru == "Aşı")
                    {
                        int tekrarGun = (int)nudTekrarGun.Value;
                        int hatirlatmaGun = (int)nudHatirlatmaGun.Value;

                        DateTime? sonrakiTarih = tekrarGun > 0
                            ? tarih.AddDays(tekrarGun)
                            : (DateTime?)null;

                        string sorgu = @"
                INSERT INTO dbo.AsiKayitlari
                (HayvanID, AsiAdi, UygulamaTarihi,
                 SonrakiAsiTarihi, TekrarAraligiGun,
                 HatirlatmaGun, KayitTarihi)
                VALUES
                (@HayvanID, @AsiAdi, @Tarih,
                 @SonrakiTarih, @TekrarGun,
                 @HatirlatmaGun, GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                        {
                            cmd.Parameters.AddWithValue("@HayvanID", hayvanID);
                            cmd.Parameters.AddWithValue("@AsiAdi", islemAdi);
                            cmd.Parameters.AddWithValue("@Tarih", tarih);
                            cmd.Parameters.AddWithValue("@SonrakiTarih",
                                (object)sonrakiTarih ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TekrarGun", tekrarGun);
                            cmd.Parameters.AddWithValue("@HatirlatmaGun", hatirlatmaGun);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (islemTuru == "Tedavi")
                    {
                        string sorgu = @"
                INSERT INTO dbo.SaglikKayitlari
                (HayvanID, KayitTarihi, Tedavi)
                VALUES
                (@HayvanID, @Tarih, @Tedavi)";

                        using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                        {
                            cmd.Parameters.AddWithValue("@HayvanID", hayvanID);
                            cmd.Parameters.AddWithValue("@Tarih", tarih);
                            cmd.Parameters.AddWithValue("@Tedavi", islemAdi);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Geçerli bir işlem türü seçiniz.");
                        return;
                    }
                }

                MessageBox.Show("Kayıt başarıyla eklendi.");
                TakvimiListele();
                txtIslemAdi.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }


        private void TakvimiListele()
        {
            AsiHatirlatmalariniKontrolEt();
            string baglanti =
                @"Server=localhost\SQLEXPRESS21;Database=HayvancilikDB;Integrated Security=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(baglanti))
                {
                    string sorgu = @"
                SELECT
                    h.KupeNo AS [Küpe No],
                    a.AsiAdi AS [İşlem Adı],
                    'Aşı' AS [İşlem Türü],
                    a.UygulamaTarihi AS [İşlem Tarihi],
                    a.SonrakiAsiTarihi AS [Sonraki Tarih]
                FROM dbo.AsiKayitlari a
                INNER JOIN dbo.Hayvanlar h
                    ON a.HayvanID = h.HayvanID

                UNION ALL

                SELECT
                    h.KupeNo,
                    s.Tedavi,
                    'Tedavi',
                    s.KayitTarihi,
                    CAST(NULL AS DATE)
                FROM dbo.SaglikKayitlari s
                INNER JOIN dbo.Hayvanlar h
                    ON s.HayvanID = h.HayvanID
                WHERE s.Tedavi IS NOT NULL
                  AND LTRIM(RTRIM(s.Tedavi)) <> ''

                ORDER BY [İşlem Tarihi] DESC";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(sorgu, conn);

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvTakvim.DataSource = tablo;
                    dgvTakvim.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                    dgvTakvim.ReadOnly = true;
                    dgvTakvim.AllowUserToAddRows = false;
                    dgvTakvim.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }


private void AsiHatirlatmalariniKontrolEt()
        {
            string baglanti =
                @"Server=localhost\SQLEXPRESS21;Database=HayvancilikDB;Integrated Security=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(baglanti))
                {
                    string sorgu = @"
                SELECT
                    h.KupeNo,
                    a.AsiAdi,
                    a.SonrakiAsiTarihi
                FROM dbo.AsiKayitlari a
                INNER JOIN dbo.Hayvanlar h
                    ON a.HayvanID = h.HayvanID
                WHERE a.SonrakiAsiTarihi IS NOT NULL
                  AND CAST(GETDATE() AS DATE) >=
                      DATEADD(
                          DAY,
                          -ISNULL(a.HatirlatmaGun, 0),
                          a.SonrakiAsiTarihi
                      )
                ORDER BY a.SonrakiAsiTarihi";

                    SqlDataAdapter adapter = new SqlDataAdapter(sorgu, conn);
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    if (tablo.Rows.Count > 0)
                    {
                        string mesaj = "Aşı Hatırlatmaları:\n\n";

                        foreach (DataRow satir in tablo.Rows)
                        {
                            mesaj +=
                                "Küpe No: " + satir["KupeNo"] +
                                " | Aşı: " + satir["AsiAdi"] +
                                " | Tarih: " +
                                Convert.ToDateTime(
                                    satir["SonrakiAsiTarihi"]
                                ).ToString("dd.MM.yyyy") + "\n";
                        }

                        MessageBox.Show(
                            mesaj,
                            "Aşı Hatırlatma",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hatırlatma kontrol hatası: " + ex.Message);
            }
        }

    }




}


