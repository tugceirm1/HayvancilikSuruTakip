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
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.IO;


namespace HayvancilikSuruTakip
{
    public partial class YapayZekaAnalizForm : Form
    {
        private bool telegramDogrulandi = false;
        private string connectionString =
    @"Server=localhost\SQLEXPRESS21;Database=HayvancilikDB;Integrated Security=True;TrustServerCertificate=True;";
        public YapayZekaAnalizForm()
        {
            InitializeComponent();
            // Yeni tasarım InitializeComponent içinde uygulanır.
            btnTelegram.Enabled = false;
            HayvanlariYukle();

            cmbHayvan.SelectedIndexChanged -=
                cmbHayvan_SelectedIndexChanged;

            cmbHayvan.SelectedIndexChanged +=
                cmbHayvan_SelectedIndexChanged;

        }

        private void YapayZekaAnalizForm_Load(object sender, EventArgs e)
        { }
        private async Task<string> GeminiAnalizEt(string prompt)
        {
            string apiKey = Environment.GetEnvironmentVariable(
                "GEMINI_API_KEY",
                EnvironmentVariableTarget.User);

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("Gemini API anahtarı bulunamadı.");

            string url =
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent";

            var veri = new
            {
                contents = new[]
                {
            new
            {
                parts = new[]
                {
                    new { text = prompt }
                }
            }
        },
                generationConfig = new
                {
                    responseMimeType = "application/json"
                }
            };

            string json = JsonConvert.SerializeObject(veri);

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(60);

                client.DefaultRequestHeaders.Add(
                    "x-goog-api-key", apiKey.Trim());

                // En fazla 3 deneme
                for (int deneme = 1; deneme <= 3; deneme++)
                {
                    rtbAnalizSonucu.Text =
                        "Gemini analiz yapıyor... Deneme: " +
                        deneme + "/3";

                    using (StringContent content = new StringContent(
                        json, Encoding.UTF8, "application/json"))
                    using (HttpResponseMessage response =
                        await client.PostAsync(url, content))
                    {
                        string sonuc =
                            await response.Content.ReadAsStringAsync();

                        // Sunucu yoğunluğu kontrolü
                        if ((int)response.StatusCode == 503)
                        {
                            if (deneme < 3)
                            {
                                int bekleme = deneme * 5;

                                rtbAnalizSonucu.Text =
                                    "Gemini sunucusu yoğun.\n" +
                                    bekleme +
                                    " saniye sonra tekrar denenecek.";

                                await Task.Delay(bekleme * 1000);
                                continue;
                            }

                            throw new Exception(
                                "Gemini sunucusu yoğun. " +
                                "3 deneme başarısız oldu. " +
                                "Lütfen daha sonra tekrar deneyiniz.");
                        }

                        if (!response.IsSuccessStatusCode)
                        {
                            throw new Exception(
                                "Gemini API hatası: " +
                                (int)response.StatusCode + "\n" +
                                sonuc);
                        }

                        JObject cevap = JObject.Parse(sonuc);

                        string analiz = cevap.SelectToken(
                            "candidates[0].content.parts[0].text")
                            ?.ToString();

                        if (string.IsNullOrWhiteSpace(analiz))
                            throw new Exception(
                                "Yapay zeka boş yanıt verdi.");

                        return analiz;
                    }
                }
            }

            throw new Exception("Analiz tamamlanamadı.");
        }
        private void TasarimiAyarla()
        {
            // Renk paleti
            Color lacivert = Color.FromArgb(24, 51, 75);
            Color mavi = Color.FromArgb(23, 101, 173);
            Color acikGri = Color.FromArgb(245, 246, 248);
            Color telegramMavi = Color.FromArgb(34, 158, 217);

            // Form tasarımı
            this.BackColor = acikGri;
            this.ForeColor = lacivert;
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Yapay Zeka Verim ve Saglik Analizi";
            this.MaximizeBox = false;

            // Başlık
            lblBaslik.ForeColor = lacivert;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);

            // Hayvan seçim etiketi
            lblHayvan.ForeColor = lacivert;
            lblHayvan.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // ComboBox
            cmbHayvan.BackColor = Color.White;
            cmbHayvan.ForeColor = lacivert;
            cmbHayvan.Font = new Font("Segoe UI", 11);
            cmbHayvan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHayvan.FlatStyle = FlatStyle.Flat;

            // Yapay zeka analiz butonu
            btnAnalizEt.BackColor = mavi;
            btnAnalizEt.ForeColor = Color.White;
            btnAnalizEt.FlatStyle = FlatStyle.Flat;
            btnAnalizEt.FlatAppearance.BorderSize = 0;
            btnAnalizEt.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAnalizEt.Cursor = Cursors.Hand;
            btnAnalizEt.UseVisualStyleBackColor = false;
            btnAnalizEt.Height = 40;

            // Telegram butonu
            btnTelegram.BackColor = telegramMavi;
            btnTelegram.ForeColor = Color.White;
            btnTelegram.FlatStyle = FlatStyle.Flat;
            btnTelegram.FlatAppearance.BorderSize = 0;
            btnTelegram.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnTelegram.Cursor = Cursors.Hand;
            btnTelegram.UseVisualStyleBackColor = false;
            btnTelegram.Height = 40;

            // Risk durumu
            lblRisk.ForeColor = lacivert;
            lblRisk.BackColor = Color.Transparent;
            lblRisk.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblRisk.Text = "Risk Durumu: Bekleniyor";

            // Analiz sonucu
            rtbAnalizSonucu.BackColor = Color.White;
            rtbAnalizSonucu.ForeColor = lacivert;
            rtbAnalizSonucu.Font = new Font("Segoe UI", 11);
            rtbAnalizSonucu.BorderStyle = BorderStyle.FixedSingle;
            rtbAnalizSonucu.ReadOnly = true;

            // DataGridView tasarımı
            dgvVerim.BackgroundColor = Color.White;
            dgvVerim.BorderStyle = BorderStyle.None;
            dgvVerim.GridColor = Color.FromArgb(220, 225, 230);
            dgvVerim.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvVerim.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVerim.ReadOnly = true;
            dgvVerim.AllowUserToAddRows = false;
            dgvVerim.AllowUserToDeleteRows = false;
            dgvVerim.RowHeadersVisible = false;
            dgvVerim.MultiSelect = false;
            dgvVerim.EnableHeadersVisualStyles = false;

            // Tablo başlıkları
            dgvVerim.ColumnHeadersDefaultCellStyle.BackColor = lacivert;
            dgvVerim.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVerim.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvVerim.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvVerim.ColumnHeadersHeight = 40;

            // Tablo satırları
            dgvVerim.DefaultCellStyle.BackColor = Color.White;
            dgvVerim.DefaultCellStyle.ForeColor = lacivert;
            dgvVerim.DefaultCellStyle.SelectionBackColor = mavi;
            dgvVerim.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvVerim.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 241, 247);

            dgvVerim.RowTemplate.Height = 35;
        }
        private void HayvanlariYukle()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sorgu =
                        "SELECT HayvanID, KupeNo FROM Hayvanlar ORDER BY HayvanID";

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
                MessageBox.Show("Hayvan yükleme hatası: " + ex.Message);
            }
        }
        private void VerimleriListele()
        {
            if (cmbHayvan.SelectedIndex == -1 ||
                !(cmbHayvan.SelectedValue is int))
                return;

            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sorgu = @"SELECT DISTINCT
                HayvanID,
                Tarih,
                SutMiktari
                FROM VerimKayitlari
                WHERE HayvanID = @HayvanID
                ORDER BY Tarih DESC";

                    SqlCommand cmd = new SqlCommand(sorgu, conn);

                    cmd.Parameters.Add("@HayvanID", SqlDbType.Int)
                        .Value = cmbHayvan.SelectedValue;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvVerim.DataSource = dt;

                    dgvVerim.Columns["HayvanID"].HeaderText = "Hayvan ID";
                    dgvVerim.Columns["Tarih"].HeaderText = "Tarih";
                    dgvVerim.Columns["SutMiktari"].HeaderText = "Süt Miktarı (L)";

                    dgvVerim.Columns["Tarih"]
                        .DefaultCellStyle.Format = "dd.MM.yyyy";

                    dgvVerim.Columns["SutMiktari"]
                        .DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verim listeleme hatası: " + ex.Message);
            }
        }
        private void cmbHayvan_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            telegramDogrulandi = false;
            btnTelegram.Enabled = false;
            dgvVerim.DataSource = null;
            rtbAnalizSonucu.Clear();

            lblRisk.Text = "Risk Durumu: Bekleniyor";
            lblRisk.ForeColor = Color.FromArgb(24, 51, 75);

            VerimleriListele();
        }
        private void AIGunluguKaydet(
    string prompt,
    string cevap,
    string dogrulama)
        {
            string masaustu = Environment.GetFolderPath(
                Environment.SpecialFolder.DesktopDirectory);

            string dosyaYolu = Path.Combine(
                masaustu, "AI_Kullanim_Gunlugu.txt");

            string kayit =
                "\n====================================\n" +
                "Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") +
                "\nHayvan: " + cmbHayvan.Text +
                "\nModel: Gemini 3.5 Flash Lite" +
                "\n\nGONDERILEN PROMPT:\n" + prompt +
                "\n\nAI CEVABI:\n" + cevap +
                "\n\nDOGRULAMA SONUCU:\n" + dogrulama +
                "\n====================================\n";

            File.AppendAllText(dosyaYolu, kayit, Encoding.UTF8);
        }
        private decimal VerimDususunuHesapla()
        {
            var olcumler = new List<KeyValuePair<DateTime, decimal>>();
            foreach (DataGridViewRow row in dgvVerim.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["Tarih"].Value == null ||
                    row.Cells["Tarih"].Value == DBNull.Value ||
                    row.Cells["SutMiktari"].Value == null ||
                    row.Cells["SutMiktari"].Value == DBNull.Value)
                    throw new ArgumentException("Eksik verim kaydı.");

                DateTime tarih = Convert.ToDateTime(row.Cells["Tarih"].Value);
                decimal sut = Convert.ToDecimal(row.Cells["SutMiktari"].Value);
                olcumler.Add(new KeyValuePair<DateTime, decimal>(tarih, sut));
            }
            return Hafta13IsKurallari.VerimDususu(olcumler);
        }
        private async void btnAnalizEt_Click(object sender, EventArgs e)
        {

            {
                if (cmbHayvan.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen bir hayvan seçiniz.");
                    return;
                }

                telegramDogrulandi = false;
                btnTelegram.Enabled = false;
                rtbAnalizSonucu.Clear();

                try
                {
                    // API çağrısı yapılmadan önce tüm verim kurallarını doğrula.
                    decimal dusus = VerimDususunuHesapla();
                    string hesaplananRisk = Hafta13IsKurallari.RiskSeviyesi(dusus);

                    btnAnalizEt.Enabled = false;
                    cmbHayvan.Enabled = false;

                    lblRisk.Text = "Risk Durumu: Analiz ediliyor...";
                    lblRisk.ForeColor = Color.DarkOrange;

                    rtbAnalizSonucu.Text =
                        "Gemini yapay zeka analizi yapılıyor...";

                    StringBuilder veriler = new StringBuilder();

                    foreach (DataGridViewRow row in dgvVerim.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string tarih = Convert.ToDateTime(
                            row.Cells["Tarih"].Value)
                            .ToString("yyyy-MM-dd");

                        string sut = Convert.ToDecimal(
                            row.Cells["SutMiktari"].Value)
                            .ToString(CultureInfo.InvariantCulture);

                        veriler.AppendLine(tarih + ": " + sut + " litre");
                    }

                    string prompt =
                        "Sen bir hayvancılık verim analiz asistanısın. " +
                        "Aşağıdaki süt verimi kayıtlarını tarih sırasına göre değerlendir. " +
                        "Ani düşüşleri ve anormal değişimleri tespit et. " +
                        "Risk seviyesini DUSUK, ORTA veya YUKSEK olarak belirle. " +
                        "Türkçe açıklama ve öneri üret. " +
                        "Kesin hastalık teşhisi koyma. " +
                        "Mevsimsel değişim için veri yetersizse bunu belirt. " +
                        "Sadece aşağıdaki yapıda JSON döndür:\n" +
                        "{\"risk\":\"DUSUK\",\"analiz\":\"...\",\"oneri\":\"...\"}\n\n" +
                        "Süt verimi kayıtları:\n" +
                        veriler.ToString();

                    string cevap = await GeminiAnalizEt(prompt);

                    JObject sonuc = JObject.Parse(cevap);

                    string risk = sonuc["risk"]?.ToString();
                    string analiz = sonuc["analiz"]?.ToString();
                    string oneri = sonuc["oneri"]?.ToString();

                    // Yapay zeka çıktısını doğrula
                    if (risk != "DUSUK" &&
                        risk != "ORTA" &&
                        risk != "YUKSEK")
                    {
                        throw new Exception("Geçersiz risk seviyesi.");
                    }

                    if (string.IsNullOrWhiteSpace(analiz) ||
                        string.IsNullOrWhiteSpace(oneri))
                    {
                        throw new Exception("Yapay zeka eksik yanıt verdi.");
                    }

                    // Risk seviyesine göre renk değiştir
                    if (risk == "YUKSEK")
                    {
                        lblRisk.Text = "Risk Durumu: YÜKSEK";
                        lblRisk.ForeColor = Color.Red;
                    }
                    else if (risk == "ORTA")
                    {
                        lblRisk.Text = "Risk Durumu: ORTA";
                        lblRisk.ForeColor = Color.DarkOrange;
                    }
                    else
                    {
                        lblRisk.Text = "Risk Durumu: DÜŞÜK";
                        lblRisk.ForeColor = Color.Green;
                    }

                    rtbAnalizSonucu.Text =
                        "YAPAY ZEKA ANALİZ SONUCU\n\n" +
                        "Hayvan: " + cmbHayvan.Text + "\n\n" +
                        "ANALİZ:\n" + analiz + "\n\n" +
                        "ÖNERİ:\n" + oneri;
                    // Sayısal risk, API öncesinde doğrulanan kayıtlardan elde edildi.
                    rtbAnalizSonucu.AppendText(
                        "\n\n--- SAYISAL DOGRULAMA ---\n" +
                        "Verim dususu: %" + dusus.ToString("F2") +
                        "\nHesaplanan risk: " + hesaplananRisk);
                    AIGunluguKaydet(
    prompt,
    cevap,
    "Verim dususu: %" + dusus.ToString("F2") +
    "\nAI riski: " + risk +
    "\nHesaplanan risk: " + hesaplananRisk +
    "\nSonuc: " +
    (risk == hesaplananRisk ? "BASARILI" : "BASARISIZ")
);
                    telegramDogrulandi = Hafta13IsKurallari.TelegramGonderilebilir(risk, hesaplananRisk);
                    if (telegramDogrulandi)
                    {
                        rtbAnalizSonucu.AppendText(
                            "\nDogrulama: BASARILI");

                        btnTelegram.Enabled = true;
                    }
                    else
                    {
                        rtbAnalizSonucu.AppendText(
                            "\nDogrulama: AI sonucu ile hesaplama uyusmuyor.");

                        lblRisk.Text = "Risk Durumu: İnceleme Gerekli";
                        lblRisk.ForeColor = Color.DarkOrange;

                        btnTelegram.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    telegramDogrulandi = false;
                    btnTelegram.Enabled = false;
                    lblRisk.Text = "Risk Durumu: Belirlenemedi";
                    lblRisk.ForeColor = Color.Red;

                    rtbAnalizSonucu.Text =
                        "Analiz başarısız: " + ex.Message;
                }
                finally
                {
                    btnAnalizEt.Enabled = true;
                    cmbHayvan.Enabled = true;
                }
            }
        }
        private async Task<bool> TelegramBildirimGonder(string mesaj)
        {
            string token = Environment.GetEnvironmentVariable(
                "TELEGRAM_BOT_TOKEN",
                EnvironmentVariableTarget.User);

            string chatId = Environment.GetEnvironmentVariable(
                "TELEGRAM_CHAT_ID",
                EnvironmentVariableTarget.User);

            if (string.IsNullOrWhiteSpace(token) ||
                string.IsNullOrWhiteSpace(chatId))
            {
                throw new Exception("Telegram bilgileri bulunamadı.");
            }

            string url =
                "https://api.telegram.org/bot" + token + "/sendMessage";

            var veri = new
            {
                chat_id = chatId,
                text = mesaj
            };

            string json = JsonConvert.SerializeObject(veri);

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(15);

                using (StringContent content = new StringContent(
                    json, Encoding.UTF8, "application/json"))
                using (HttpResponseMessage response =
                    await client.PostAsync(url, content))
                {
                    if (!response.IsSuccessStatusCode)
                        return false;

                    string cevap =
                        await response.Content.ReadAsStringAsync();

                    JObject sonuc = JObject.Parse(cevap);

                    return (bool?)sonuc["ok"] == true;
                }
            }
        }
        private async void btnTelegram_Click(object sender, EventArgs e)

        {
            if (!telegramDogrulandi || string.IsNullOrWhiteSpace(rtbAnalizSonucu.Text) ||
                !rtbAnalizSonucu.Text.StartsWith("YAPAY ZEKA ANALİZ SONUCU"))
            {
                MessageBox.Show("Önce başarılı bir yapay zeka analizi yapınız.");
                return;
            }

            btnTelegram.Enabled = false;
            btnAnalizEt.Enabled = false;
            cmbHayvan.Enabled = false;

            try
            {
                string mesaj =
                    "HAYVANCILIK YAPAY ZEKA RAPORU\n\n" +
                    "Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") +
                    "\n\n" +
                    lblRisk.Text + "\n\n" +
                    rtbAnalizSonucu.Text;

                bool basarili = await TelegramBildirimGonder(mesaj);

                if (basarili)
                {
                    telegramDogrulandi = false;
                    MessageBox.Show("Telegram bildirimi gönderildi.");
                }
                else
                {
                    MessageBox.Show("Telegram bildirimi gönderilemedi.");
                    btnTelegram.Enabled = true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Telegram bağlantısı başarısız.");
                btnTelegram.Enabled = true;
            }
            finally
            {
                btnAnalizEt.Enabled = true;
                cmbHayvan.Enabled = true;
            }
        }
    }

    // HAFTA13_KURAL_BASLANGIC
    public static class Hafta13IsKurallari
    {
        // Son yedi farklı tarih içinden ilk beş ölçümün ortalamasını,
        // en son ölçüm ile karşılaştırır. Mevcut hafta 10 formülü korunur.
        public static decimal VerimDususu(
            System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.DateTime, decimal>> olcumler)
        {
            if (olcumler == null)
                throw new System.ArgumentNullException("olcumler");

            var gunler = new System.Collections.Generic.SortedDictionary<System.DateTime, decimal>();
            foreach (var olcum in olcumler)
            {
                System.DateTime tarih = olcum.Key.Date;
                if (olcum.Value < 0)
                    throw new System.ArgumentException("Süt miktarı negatif olamaz.");
                if (gunler.ContainsKey(tarih))
                    throw new System.ArgumentException("Aynı tarihte birden fazla verim kaydı var.");
                gunler.Add(tarih, olcum.Value);
            }

            if (gunler.Count < 7)
                throw new System.ArgumentException("En az 7 farklı günlük kayıt gerekli.");

            var degerler = new System.Collections.Generic.List<decimal>(gunler.Values);
            decimal toplam = 0;
            for (int i = degerler.Count - 7; i < degerler.Count - 2; i++)
                toplam += degerler[i];

            decimal ortalama = toplam / 5m;
            if (ortalama <= 0)
                throw new System.ArgumentException("Geçersiz verim ortalaması.");

            return ((ortalama - degerler[degerler.Count - 1]) / ortalama) * 100m;
        }

        public static string RiskSeviyesi(decimal dusus)
        {
            if (dusus >= 30m) return "YUKSEK";
            if (dusus >= 10m) return "ORTA";
            return "DUSUK";
        }

        public static bool TelegramGonderilebilir(string aiRisk, string hesaplananRisk)
        {
            bool tanimli = aiRisk == "DUSUK" || aiRisk == "ORTA" || aiRisk == "YUKSEK";
            return tanimli && aiRisk == hesaplananRisk;
        }

        public static System.DateTime? SonrakiAsiTarihi(System.DateTime tarih, int tekrarGun)
        {
            if (tekrarGun < 0)
                throw new System.ArgumentOutOfRangeException("tekrarGun");
            if (tekrarGun == 0) return null;
            return tarih.Date.AddDays(tekrarGun);
        }
    }
    // HAFTA13_KURAL_BITIS
}
