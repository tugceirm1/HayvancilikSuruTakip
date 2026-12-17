using HayvancilikSuruTakip.Security;
using HayvancilikSuruTakip.Security.HayvancilikSuruTakip.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HayvancilikSuruTakip
{
    public partial class btnListele : Form
    {
        public btnListele()
        {

            InitializeComponent();
            // ProfesyonelTasarimUygula();
            // HAFTA14: klavye ile arama, varsayılan filtre ve erişilebilir kontrol isimleri.
            if (cmbTurFiltre.Items.Count > 0)
                cmbTurFiltre.SelectedIndex = 0;

            if (Oturum.Rol == "Uzman")
            {
                btnEkle.Enabled = false;
                btnGuncelle.Enabled = false;
                btnSil.Enabled = false;
            }

            Label lblOturum = new Label
            {
                Text = "Kullanıcı: " + Oturum.KullaniciAdi +
           " | Rol: " + Oturum.Rol,
                AutoSize = false,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Size = new Size(410, 23),
                Location = new Point(pnlUst.ClientSize.Width - 434, 60),
                Font = new Font("Segoe UI", 9F),
                BackColor = pnlUst.BackColor,
                ForeColor = Color.FromArgb(200, 225, 219)
            };

            pnlUst.Controls.Add(lblOturum);
            lblOturum.BringToFront();
            Button btnHesap = new Button
            {
                Text = "Hesap Bilgilerimi Değiştir",
                Width = 218,
                Height = 35,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(pnlUst.ClientSize.Width - 242, 15),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 77, 86),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            btnHesap.FlatAppearance.BorderSize = 0;
            btnHesap.FlatAppearance.MouseOverBackColor = Color.FromArgb(57, 98, 106);

            btnHesap.Click += (sender, e) =>
            {
                using (var form = new HesapDegistirForm())
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        Close();
                    }
                }
            };

            pnlUst.Controls.Add(btnHesap);
            btnHesap.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtKupeNo.Clear();
            txtHayvanAdi.Clear();
            txtTur.Clear();
            txtCinsiyet.Clear();
            dgvHayvanlar.ClearSelection();


            {
                try
                {
                    var repository =
                        new HayvancilikSuruTakip.Data.HayvanRepository();

                    dgvHayvanlar.DataSource =
                        repository.HayvanlariListele();
                    SiraNumaralariniGoster();

                    dgvHayvanlar.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Hayvanlar yüklenemedi: " + ex.Message);
                }

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                using (var connection =
                    HayvancilikSuruTakip.Data.DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    MessageBox.Show("Veritabanı bağlantısı başarılı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {

            try
            {
                var repository =
                    new HayvancilikSuruTakip.Data.HayvanRepository();

                dgvHayvanlar.DataSource =
                    repository.HayvanlariListele();

                MessageBox.Show("Hayvanlar başarıyla listelendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(txtKupeNo.Text) ||
                    string.IsNullOrWhiteSpace(txtHayvanAdi.Text) ||
                    string.IsNullOrWhiteSpace(txtTur.Text) ||
                    string.IsNullOrWhiteSpace(txtCinsiyet.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun.");
                    return;
                }

                var repository =
                    new HayvancilikSuruTakip.Data.HayvanRepository();

                repository.HayvanEkle(
                    txtKupeNo.Text.Trim(),
                    txtHayvanAdi.Text.Trim(),
                    txtTur.Text.Trim(),
                    txtCinsiyet.Text.Trim()
                );

                MessageBox.Show("Hayvan başarıyla eklendi!");

                dgvHayvanlar.DataSource =
                    repository.HayvanlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
            }

        }

        private void dgvHayvanlar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            {
                if (e.RowIndex < 0)
                    return;

                DataGridViewRow satir =
                    dgvHayvanlar.Rows[e.RowIndex];

                if (satir.Cells["HayvanID"].Value == null)
                    return;

                txtKupeNo.Text =
                    Convert.ToString(satir.Cells["KupeNo"].Value);

                txtHayvanAdi.Text =
                    Convert.ToString(satir.Cells["HayvanAdi"].Value);

                txtTur.Text =
                    Convert.ToString(satir.Cells["Tur"].Value);

                txtCinsiyet.Text =
                    Convert.ToString(satir.Cells["Cinsiyet"].Value);
            }


        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {


            try
            {
                if (dgvHayvanlar.CurrentRow == null ||
                    dgvHayvanlar.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Önce listeden bir hayvan seçin.");
                    return;
                }

                int hayvanID = Convert.ToInt32(
                    dgvHayvanlar.CurrentRow.Cells["HayvanID"].Value);

                string yeniAd = txtHayvanAdi.Text.Trim();
                string yeniTur = txtTur.Text.Trim();
                string yeniCinsiyet = txtCinsiyet.Text.Trim();

                if (string.IsNullOrWhiteSpace(yeniAd) ||
                    string.IsNullOrWhiteSpace(yeniTur) ||
                    string.IsNullOrWhiteSpace(yeniCinsiyet))
                {
                    MessageBox.Show("Lütfen tüm bilgileri doldurun.");
                    return;
                }

                var repository =
                    new HayvancilikSuruTakip.Data.HayvanRepository();

                repository.HayvanGuncelle(
                    hayvanID,
                    yeniAd,
                    yeniTur,
                    yeniCinsiyet
                );

                MessageBox.Show("Hayvan başarıyla güncellendi!");

                dgvHayvanlar.DataSource =
                    repository.HayvanlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
                SiraNumaralariniGoster();
            }

        }

        private void btnSil_Click(object sender, EventArgs e)
        {

            try
            {
                if (dgvHayvanlar.CurrentRow == null ||
                    dgvHayvanlar.CurrentRow.IsNewRow ||
                    dgvHayvanlar.CurrentRow.Cells["HayvanID"].Value == null)
                {
                    MessageBox.Show("Lütfen listeden bir hayvan seçin.");
                    return;
                }

                int hayvanID = Convert.ToInt32(
                    dgvHayvanlar.CurrentRow.Cells["HayvanID"].Value);

                string hayvanAdi = Convert.ToString(
                    dgvHayvanlar.CurrentRow.Cells["HayvanAdi"].Value);

                DialogResult cevap = MessageBox.Show(
                    hayvanAdi + " adlı hayvanı silmek istiyor musunuz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (cevap != DialogResult.Yes)
                    return;

                var repository =
                    new HayvancilikSuruTakip.Data.HayvanRepository();

                repository.HayvanSil(hayvanID);

                MessageBox.Show("Hayvan başarıyla silindi!");

                dgvHayvanlar.DataSource =
                    repository.HayvanlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }

        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string kupe = txtAra.Text.Trim();
            string tur = cmbTurFiltre.Text.Trim();
            if (string.IsNullOrWhiteSpace(kupe) &&
                (string.IsNullOrWhiteSpace(tur) ||
                 string.Equals(tur, "Tümü", StringComparison.OrdinalIgnoreCase)))
            {
                ListeyiYenile();
                return;
            }

            AramaVeFiltrelemeYap();
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            if (cmbTurFiltre.Items.Count > 0)
                cmbTurFiltre.SelectedIndex = 0;
            ListeyiYenile();
            txtAra.Focus();
        }

        private void txtAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnAra.PerformClick();
            }
        }

        private void ListeyiYenile()
        {
            try
            {
                var repo = new HayvancilikSuruTakip.Data.HayvanRepository();
                dgvHayvanlar.DataSource = repo.HayvanlariListele();
                SiraNumaralariniGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yenilenemedi: " + ex.Message);
            }
        }

        // Her veri yenilemesinde (ekle, güncelle, sil, ara) okunaklı başlıklar ve kayıt sayısı.
        private void dgvHayvanlar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            SiraNumaralariniGoster();
        }

        private void HayvanlariFiltrele(string kupeNo, string tur)
        {


            {

                {
                    try
                    {
                        HayvancilikSuruTakip.Data.HayvanRepository repo =
                            new HayvancilikSuruTakip.Data.HayvanRepository();

                        dgvHayvanlar.DataSource =
                            repo.HayvanlariFiltrele(kupeNo, tur);
                        SiraNumaralariniGoster();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Arama hatası: " + ex.Message);
                    }
                }


            }

        }
        private void AramaVeFiltrelemeYap()
        {
            string kupeNo = txtAra.Text.Trim();
            string tur = cmbTurFiltre.Text.Trim();

            if (string.IsNullOrWhiteSpace(kupeNo))
                kupeNo = null;

            if (string.IsNullOrWhiteSpace(tur) || string.Equals(tur, "Tümü", StringComparison.OrdinalIgnoreCase))
                tur = null;

            HayvanlariFiltrele(kupeNo, tur);
        }


        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            AramaVeFiltrelemeYap();

        }


        private void ProfesyonelTasarimUygula()
        {
            {
                if (dgvHayvanlar == null)
                {
                    MessageBox.Show(
                        "Hayvan tablosu bulunamadı. Form tasarımı kontrol edilmeli.");
                    return;
                }
                // FORM AYARLARI
                this.Text = "Hayvancılık Sürü Takip Sistemi";
                this.Size = new Size(1150, 800);
                this.MinimumSize = new Size(1050, 740);
                this.StartPosition = FormStartPosition.CenterScreen;
                this.BackColor = Color.FromArgb(243, 246, 250);
                this.Font = new Font("Segoe UI", 10);

                // ÜST BAŞLIK
                Panel ustPanel = new Panel();
                ustPanel.BackColor = Color.FromArgb(25, 48, 75);
                ustPanel.SetBounds(0, 0, 1134, 85);
                ustPanel.Anchor = AnchorStyles.Top |
                                  AnchorStyles.Left |
                                  AnchorStyles.Right;

                Label baslik = new Label();
                baslik.Text = "HAYVANCILIK SÜRÜ TAKİP SİSTEMİ";
                baslik.ForeColor = Color.White;
                baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                baslik.AutoSize = true;
                baslik.Location = new Point(30, 22);

                ustPanel.Controls.Add(baslik);
                this.Controls.Add(ustPanel);
                ustPanel.BringToFront();

                // TABLO TASARIMI
                dgvHayvanlar.Location = new Point(30, 200);
                dgvHayvanlar.Size = new Size(1065, 260);
                dgvHayvanlar.Anchor = AnchorStyles.Top |
                                      AnchorStyles.Left |
                                      AnchorStyles.Right;

                dgvHayvanlar.BackgroundColor = Color.White;
                dgvHayvanlar.BorderStyle = BorderStyle.None;
                dgvHayvanlar.RowHeadersVisible = false;
                dgvHayvanlar.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvHayvanlar.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvHayvanlar.EnableHeadersVisualStyles = false;
                dgvHayvanlar.ColumnHeadersHeight = 42;
                dgvHayvanlar.RowTemplate.Height = 34;

                dgvHayvanlar.ColumnHeadersDefaultCellStyle.BackColor =
                    Color.FromArgb(37, 69, 105);

                dgvHayvanlar.ColumnHeadersDefaultCellStyle.ForeColor =
                    Color.White;

                dgvHayvanlar.ColumnHeadersDefaultCellStyle.Font =
                    new Font("Segoe UI", 10, FontStyle.Bold);

                dgvHayvanlar.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(215, 231, 246);

                dgvHayvanlar.DefaultCellStyle.SelectionForeColor =
                    Color.Black;

                dgvHayvanlar.AlternatingRowsDefaultCellStyle.BackColor =
                    Color.FromArgb(246, 249, 252);

                // MEVCUT BUTONLARI BİÇİMLENDİR
                foreach (Control kontrol in this.Controls)
                {
                    if (kontrol is Button)
                    {
                        Button buton = (Button)kontrol;

                        buton.FlatStyle = FlatStyle.Flat;
                        buton.FlatAppearance.BorderSize = 0;
                        buton.Font = new Font(
                            "Segoe UI", 10, FontStyle.Bold);

                        buton.ForeColor = Color.White;
                        buton.BackColor =
                            Color.FromArgb(38, 105, 170);

                        buton.Cursor = Cursors.Hand;
                        buton.Height = 40;
                    }

                    if (kontrol is TextBox)
                    {
                        TextBox kutu = (TextBox)kontrol;
                        kutu.BorderStyle = BorderStyle.FixedSingle;
                        kutu.Font = new Font("Segoe UI", 11);
                    }
                }
            }


        }

        private void btnAsiTedavi_Click(object sender, EventArgs e)
        {
            AsiTedaviForm form = new AsiTedaviForm();
            form.ShowDialog();
        }
        private void SiraNumaralariniGoster()
        {
            for (int i = 0; i < dgvHayvanlar.Rows.Count; i++)
            {
                if (!dgvHayvanlar.Rows[i].IsNewRow)
                {
                    dgvHayvanlar.Rows[i].HeaderCell.Value =
                        (i + 1).ToString();
                }
            }

            dgvHayvanlar.RowHeadersWidth = 55;
            if (dgvHayvanlar.Columns.Contains("HayvanID"))
            {
                dgvHayvanlar.Columns["HayvanID"].Visible = false;
            }

            if (dgvHayvanlar.Columns.Contains("KupeNo"))
                dgvHayvanlar.Columns["KupeNo"].HeaderText = "Küpe numarası";
            if (dgvHayvanlar.Columns.Contains("HayvanAdi"))
                dgvHayvanlar.Columns["HayvanAdi"].HeaderText = "Hayvan adı";
            if (dgvHayvanlar.Columns.Contains("Tur"))
                dgvHayvanlar.Columns["Tur"].HeaderText = "Tür";
            if (dgvHayvanlar.Columns.Contains("Cinsiyet"))
                dgvHayvanlar.Columns["Cinsiyet"].HeaderText = "Cinsiyet";
            int adet = dgvHayvanlar.Rows.GetRowCount(DataGridViewElementStates.Visible);
            if (dgvHayvanlar.NewRowIndex >= 0)
                adet--;
            lblKayitSayisi.Text = Math.Max(0, adet) + " kayıt";
        }
        private void dgvHayvanlar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHayvanlar.CurrentRow == null ||
                dgvHayvanlar.CurrentRow.IsNewRow)
                return;

            txtHayvanAdi.Text =
                dgvHayvanlar.CurrentRow.Cells["HayvanAdi"].Value?.ToString();

            txtTur.Text =
                dgvHayvanlar.CurrentRow.Cells["Tur"].Value?.ToString();

            txtCinsiyet.Text =
                dgvHayvanlar.CurrentRow.Cells["Cinsiyet"].Value?.ToString();


            if (dgvHayvanlar.CurrentRow == null ||
                dgvHayvanlar.CurrentRow.IsNewRow ||
                dgvHayvanlar.SelectedRows.Count == 0)
                return;

            DataGridViewRow satir = dgvHayvanlar.CurrentRow;

            txtKupeNo.Text =
                satir.Cells["KupeNo"].Value?.ToString() ?? "";

            txtHayvanAdi.Text =
                satir.Cells["HayvanAdi"].Value?.ToString() ?? "";

            txtTur.Text =
                satir.Cells["Tur"].Value?.ToString() ?? "";

            txtCinsiyet.Text =
                satir.Cells["Cinsiyet"].Value?.ToString() ?? "";
        }

        private void btnYapayZeka_Click(object sender, EventArgs e)
        {

            {
                YapayZekaAnalizForm form = new YapayZekaAnalizForm();
                form.ShowDialog();
            }
        }

        private void btnVerimKayit_Click(object sender, EventArgs e)
        {
            using (VerimKayitForm form = new VerimKayitForm())
            {
                form.ShowDialog();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (AnalizRaporForm form = new AnalizRaporForm())
            {
                form.ShowDialog();
            }
        }
    }
}





