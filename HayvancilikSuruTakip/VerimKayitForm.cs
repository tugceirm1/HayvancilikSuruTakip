using HayvancilikSuruTakip.Security.HayvancilikSuruTakip.Security;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace HayvancilikSuruTakip
{
    public partial class VerimKayitForm : Form
    {
        private int secilenVerimID = -1;
        private string connectionString =
            @"Server=localhost\SQLEXPRESS21;
            Database=HayvancilikDB;
            Integrated Security=True;
            TrustServerCertificate=True;";

        public VerimKayitForm()
        {
            InitializeComponent();

            this.Load += VerimKayitForm_Load;
            btnKaydet.Click += btnKaydet_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += btnTemizle_Click;
            dgvVerim.CellClick += dgvVerim_CellClick;
            cmbHayvan.SelectedIndexChanged += (s, e) =>
            {
                AlanlariTemizle();
                dgvVerim.DataSource = null;

                lblToplam.Text = "Toplam Verim: 0 L";
                lblOrtalama.Text = "Ortalama Verim: 0 L";
                lblKayitSayisi.Text = "Kayıt Sayısı: 0";

                VerimleriListele();
            };
        }

        private void VerimKayitForm_Load(object sender, EventArgs e)
        {
            HayvanlariYukle();
            if (Oturum.Rol == "Uzman")
            {
                btnKaydet.Enabled = false;
                btnGuncelle.Enabled = false;
                btnSil.Enabled = false;

                dtpTarih.Enabled = false;
                nudSutMiktari.Enabled = false;
            }

            dtpTarih.MaxDate = DateTime.Today;

            nudSutMiktari.Value = 0;
        }
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (Oturum.Rol == "Uzman")
            {
                MessageBox.Show("Bu işlem için yetkiniz yok.");
                return;
            }
            if (cmbHayvan.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir hayvan seçiniz.");
                return;
            }

            if (nudSutMiktari.Value <= 0)
            {
                MessageBox.Show("Süt miktarı sıfırdan büyük olmalıdır.");
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string kontrol = @"SELECT COUNT(*)
                               FROM VerimKayitlari
                               WHERE HayvanID = @HayvanID
                               AND Tarih = @Tarih";

                    SqlCommand kontrolCmd =
                        new SqlCommand(kontrol, conn);

                    kontrolCmd.Parameters.AddWithValue(
                        "@HayvanID", cmbHayvan.SelectedValue);

                    kontrolCmd.Parameters.AddWithValue(
                        "@Tarih", dtpTarih.Value.Date);

                    int kayitSayisi =
                        Convert.ToInt32(kontrolCmd.ExecuteScalar());

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show(
                            "Bu hayvan için seçilen tarihte zaten kayıt var.");
                        return;
                    }

                    string sorgu = @"INSERT INTO VerimKayitlari
                            (HayvanID, Tarih, SutMiktari)
                            VALUES
                            (@HayvanID, @Tarih, @SutMiktari)";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue(
                        "@HayvanID", cmbHayvan.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@Tarih", dtpTarih.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@SutMiktari", nudSutMiktari.Value);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Verim kaydı başarıyla eklendi.");

                    VerimleriListele();

                    nudSutMiktari.Value = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }
        }
        private void dgvVerim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvVerim.Rows[e.RowIndex];

            secilenVerimID = Convert.ToInt32(
                row.Cells["VerimID"].Value);

            dtpTarih.Value = Convert.ToDateTime(
                row.Cells["Tarih"].Value);

            nudSutMiktari.Value = Convert.ToDecimal(
                row.Cells["SutMiktari"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenVerimID == -1)
            {
                MessageBox.Show("Önce bir kayıt seçiniz.");
                return;
            }

            if (nudSutMiktari.Value <= 0)
            {
                MessageBox.Show("Geçerli bir süt miktarı giriniz.");
                return;
            }

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string kontrol = @"SELECT COUNT(*)
                FROM VerimKayitlari
                WHERE HayvanID = @HayvanID
                AND Tarih = @Tarih
                AND VerimID <> @VerimID";

                    SqlCommand kontrolCmd =
                        new SqlCommand(kontrol, conn);

                    kontrolCmd.Parameters.AddWithValue(
                        "@HayvanID", cmbHayvan.SelectedValue);

                    kontrolCmd.Parameters.AddWithValue(
                        "@Tarih", dtpTarih.Value.Date);

                    kontrolCmd.Parameters.AddWithValue(
                        "@VerimID", secilenVerimID);

                    if (Convert.ToInt32(kontrolCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Bu tarihte zaten kayıt var.");
                        return;
                    }

                    string sorgu = @"UPDATE VerimKayitlari
                SET Tarih = @Tarih,
                    SutMiktari = @SutMiktari
                WHERE VerimID = @VerimID
                AND HayvanID = @HayvanID";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue(
                        "@Tarih", dtpTarih.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@SutMiktari", nudSutMiktari.Value);

                    cmd.Parameters.AddWithValue(
                        "@VerimID", secilenVerimID);

                    cmd.Parameters.AddWithValue(
                        "@HayvanID", cmbHayvan.SelectedValue);

                    if (cmd.ExecuteNonQuery() > 0)
                        MessageBox.Show("Kayıt başarıyla güncellendi.");
                    else
                        MessageBox.Show("Kayıt bulunamadı.");

                    VerimleriListele();
                    AlanlariTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenVerimID == -1)
            {
                MessageBox.Show("Önce silinecek kaydı seçiniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçilen kaydı silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sorgu = @"DELETE FROM VerimKayitlari
                WHERE VerimID = @VerimID
                AND HayvanID = @HayvanID";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.AddWithValue(
                        "@VerimID", secilenVerimID);

                    cmd.Parameters.AddWithValue(
                        "@HayvanID", cmbHayvan.SelectedValue);

                    if (cmd.ExecuteNonQuery() > 0)
                        MessageBox.Show("Kayıt başarıyla silindi.");
                    else
                        MessageBox.Show("Kayıt bulunamadı.");

                    VerimleriListele();
                    AlanlariTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }

        private void AlanlariTemizle()
        {
            secilenVerimID = -1;
            dtpTarih.Value = DateTime.Today;
            nudSutMiktari.Value = 0;
            dgvVerim.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }
        private void VerimleriListele()
        {
            if (!(cmbHayvan.SelectedValue is int))
                return;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sorgu = @"SELECT VerimID, Tarih, SutMiktari
                             FROM VerimKayitlari
                             WHERE HayvanID = @HayvanID
                             ORDER BY Tarih DESC";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sorgu, conn);

                    da.SelectCommand.Parameters.Add(
                        "@HayvanID", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbHayvan.SelectedValue);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvVerim.DataSource = dt;
                    secilenVerimID = -1;
                    dgvVerim.ClearSelection();

                    dgvVerim.Columns["VerimID"].HeaderText = "Kayıt No";
                    dgvVerim.Columns["Tarih"].HeaderText = "Tarih";
                    dgvVerim.Columns["SutMiktari"].HeaderText = "Süt Miktarı (L)";

                    dgvVerim.Columns["Tarih"]
                        .DefaultCellStyle.Format = "dd.MM.yyyy";

                    dgvVerim.Columns["SutMiktari"]
                        .DefaultCellStyle.Format = "N2";

                    decimal toplam = 0;

                    foreach (DataRow row in dt.Rows)
                    {
                        toplam += Convert.ToDecimal(row["SutMiktari"]);
                    }

                    decimal ortalama = dt.Rows.Count > 0
                        ? toplam / dt.Rows.Count : 0;

                    lblToplam.Text =
                        "Toplam Verim: " + toplam.ToString("F2") + " L";

                    lblOrtalama.Text =
                        "Ortalama Verim: " + ortalama.ToString("F2") + " L";

                    lblKayitSayisi.Text =
                        "Kayıt Sayısı: " + dt.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }
        private void HayvanlariYukle()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sorgu = @"SELECT HayvanID, KupeNo
                                     FROM Hayvanlar
                                     ORDER BY KupeNo";

                    SqlDataAdapter da =
                        new SqlDataAdapter(sorgu, conn);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmbHayvan.DisplayMember = "KupeNo";
                    cmbHayvan.ValueMember = "HayvanID";
                    cmbHayvan.DataSource = dt;
                    cmbHayvan.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}