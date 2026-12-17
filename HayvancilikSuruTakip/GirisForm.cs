
using HayvancilikSuruTakip.Data;
using HayvancilikSuruTakip.Security;
using HayvancilikSuruTakip.Security.HayvancilikSuruTakip.Security;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HayvancilikSuruTakip
{
    public class GirisForm : Form
    {
        private TextBox txtKullaniciAdi;
        private TextBox txtParola;

        public GirisForm()
        {
            SuspendLayout();

            Color lacivert = Color.FromArgb(24, 47, 59);
            Color yesil = Color.FromArgb(16, 111, 88);
            Color acikYesil = Color.FromArgb(231, 246, 240);
            Color arkaPlan = Color.FromArgb(239, 244, 246);
            Color metin = Color.FromArgb(27, 47, 57);
            Color etiket = Color.FromArgb(83, 103, 114);

            Text = "P12 | Hayvancılık Sürü Takip - Giriş";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = arkaPlan;
            ForeColor = metin;
            ClientSize = new Size(460, 352);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Panel pnlUst = new Panel
            {
                Name = "pnlUst",
                Location = new Point(0, 0),
                Size = new Size(460, 100),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = lacivert,
                TabStop = false
            };

            Label lblMarka = new Label
            {
                Name = "lblMarka",
                Text = "P12  /  HESAP GİRİŞİ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(154, 218, 193),
                Location = new Point(24, 16),
                Size = new Size(412, 23),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblBaslik = new Label
            {
                Name = "lblBaslik",
                Text = "Hayvancılık Sürü Takip",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 38),
                Size = new Size(416, 46),
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlUst.Controls.AddRange(new Control[] { lblMarka, lblBaslik });

            Panel pnlGiris = new Panel
            {
                Name = "pnlGiris",
                Location = new Point(20, 118),
                Size = new Size(420, 214),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TabIndex = 0
            };

            Label lblKullanici = new Label
            {
                Name = "lblKullanici",
                Text = "Kullanıcı adı",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = etiket,
                Location = new Point(18, 14),
                Size = new Size(384, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                TabIndex = 0
            };

            txtKullaniciAdi = new TextBox
            {
                Name = "txtKullaniciAdi",
                AccessibleName = "Kullanıcı adı",
                Font = new Font("Segoe UI", 11F),
                Location = new Point(18, 40),
                Size = new Size(384, 28),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = metin,
                TabIndex = 1
            };

            Label lblParola = new Label
            {
                Name = "lblParola",
                Text = "Parola",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = etiket,
                Location = new Point(18, 79),
                Size = new Size(384, 22),
                TextAlign = ContentAlignment.MiddleLeft,
                TabIndex = 2
            };

            txtParola = new TextBox
            {
                Name = "txtParola",
                AccessibleName = "Parola",
                Font = new Font("Segoe UI", 11F),
                Location = new Point(18, 105),
                Size = new Size(384, 28),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = metin,
                UseSystemPasswordChar = true,
                TabIndex = 3
            };

            Button btnGiris = new Button
            {
                Name = "btnGiris",
                Text = "Giriş Yap",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(18, 151),
                Size = new Size(186, 43),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = yesil,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                TabIndex = 4
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(13, 95, 74);
            btnGiris.FlatAppearance.MouseDownBackColor = Color.FromArgb(12, 83, 65);

            Button btnKayit = new Button
            {
                Name = "btnKayit",
                Text = "Kayıt Ol",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(216, 151),
                Size = new Size(186, 43),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = acikYesil,
                ForeColor = lacivert,
                Cursor = Cursors.Hand,
                TabIndex = 5
            };
            btnKayit.FlatAppearance.BorderSize = 1;
            btnKayit.FlatAppearance.BorderColor = Color.FromArgb(215, 226, 229);
            btnKayit.FlatAppearance.MouseOverBackColor = Color.FromArgb(216, 235, 227);
            btnKayit.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 226, 218);

            btnGiris.Click += BtnGiris_Click;
            btnKayit.Click += BtnKayit_Click;

            pnlGiris.Controls.AddRange(new Control[]
            {
                lblKullanici, txtKullaniciAdi, lblParola, txtParola,
                btnGiris, btnKayit
            });

            Controls.AddRange(new Control[] { pnlUst, pnlGiris });
            AcceptButton = btnGiris;
            ResumeLayout(false);
            PerformLayout();
        }

        private void BtnKayit_Click(object sender, EventArgs e)
        {
            using (KayitForm form = new KayitForm())
            {
                form.ShowDialog(this);
            }
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                var repository = new KullaniciRepository();

                bool basarili = repository.GirisYap(
                    txtKullaniciAdi.Text,
                    txtParola.Text);

                if (!basarili)
                {
                    MessageBox.Show(
                        "Giriş başarısız. Kullanıcı adı veya parola " +
                        "hatalı olabilir ya da hesap kilitlenmiş olabilir.");
                    return;
                }

                MessageBox.Show("Giriş başarılı!");

                Hide();

                try
                {
                    using (var anaForm = new btnListele())
                    {
                        anaForm.ShowDialog();
                    }
                }
                finally
                {
                    {
                        Oturum.Kapat();
                        txtParola.Clear();
                        Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş işlemi başarısız: " + ex.Message);
            }
        }
    }
}
