namespace HayvancilikSuruTakip
{
    partial class VerimKayitForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblHayvan;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label lblSut;
        private System.Windows.Forms.ComboBox cmbHayvan;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.NumericUpDown nudSutMiktari;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvVerim;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Label lblOrtalama;
        private System.Windows.Forms.Label lblKayitSayisi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblHayvan = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblSut = new System.Windows.Forms.Label();
            this.cmbHayvan = new System.Windows.Forms.ComboBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.nudSutMiktari = new System.Windows.Forms.NumericUpDown();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvVerim = new System.Windows.Forms.DataGridView();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblOrtalama = new System.Windows.Forms.Label();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudSutMiktari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerim)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(51)))), ((int)(((byte)(75)))));
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(1000, 75);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "SÜT / VERİM KAYIT SİSTEMİ";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHayvan
            // 
            this.lblHayvan.AutoSize = true;
            this.lblHayvan.Location = new System.Drawing.Point(30, 100);
            this.lblHayvan.Name = "lblHayvan";
            this.lblHayvan.Size = new System.Drawing.Size(152, 25);
            this.lblHayvan.TabIndex = 1;
            this.lblHayvan.Text = "Hayvan Küpe No";
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new System.Drawing.Point(350, 100);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(104, 25);
            this.lblTarih.TabIndex = 2;
            this.lblTarih.Text = "Kayıt Tarihi";
            // 
            // lblSut
            // 
            this.lblSut.AutoSize = true;
            this.lblSut.Location = new System.Drawing.Point(670, 100);
            this.lblSut.Name = "lblSut";
            this.lblSut.Size = new System.Drawing.Size(157, 25);
            this.lblSut.TabIndex = 3;
            this.lblSut.Text = "Süt Miktarı (Litre)";
            // 
            // cmbHayvan
            // 
            this.cmbHayvan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHayvan.Location = new System.Drawing.Point(30, 130);
            this.cmbHayvan.Name = "cmbHayvan";
            this.cmbHayvan.Size = new System.Drawing.Size(280, 33);
            this.cmbHayvan.TabIndex = 4;
            // 
            // dtpTarih
            // 
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(350, 130);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(280, 32);
            this.dtpTarih.TabIndex = 5;
            // 
            // nudSutMiktari
            // 
            this.nudSutMiktari.DecimalPlaces = 2;
            this.nudSutMiktari.Location = new System.Drawing.Point(670, 130);
            this.nudSutMiktari.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.nudSutMiktari.Name = "nudSutMiktari";
            this.nudSutMiktari.Size = new System.Drawing.Size(280, 32);
            this.nudSutMiktari.TabIndex = 6;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(30, 190);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(210, 45);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(265, 190);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(210, 45);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(500, 190);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(210, 45);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(740, 190);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(210, 45);
            this.btnTemizle.TabIndex = 10;
            this.btnTemizle.Text = "TEMİZLE";
            this.btnTemizle.UseVisualStyleBackColor = false;
            // 
            // dgvVerim
            // 
            this.dgvVerim.AllowUserToAddRows = false;
            this.dgvVerim.AllowUserToDeleteRows = false;
            this.dgvVerim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVerim.BackgroundColor = System.Drawing.Color.White;
            this.dgvVerim.ColumnHeadersHeight = 29;
            this.dgvVerim.Location = new System.Drawing.Point(35, 342);
            this.dgvVerim.MultiSelect = false;
            this.dgvVerim.Name = "dgvVerim";
            this.dgvVerim.ReadOnly = true;
            this.dgvVerim.RowHeadersVisible = false;
            this.dgvVerim.RowHeadersWidth = 51;
            this.dgvVerim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVerim.Size = new System.Drawing.Size(920, 280);
            this.dgvVerim.TabIndex = 14;
            // 
            // lblToplam
            // 
            this.lblToplam.BackColor = System.Drawing.Color.White;
            this.lblToplam.Location = new System.Drawing.Point(30, 260);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(290, 65);
            this.lblToplam.TabIndex = 11;
            this.lblToplam.Text = "Toplam Verim: 0 L";
            this.lblToplam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrtalama
            // 
            this.lblOrtalama.BackColor = System.Drawing.Color.White;
            this.lblOrtalama.Location = new System.Drawing.Point(350, 260);
            this.lblOrtalama.Name = "lblOrtalama";
            this.lblOrtalama.Size = new System.Drawing.Size(290, 65);
            this.lblOrtalama.TabIndex = 12;
            this.lblOrtalama.Text = "Ortalama Verim: 0 L";
            this.lblOrtalama.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.BackColor = System.Drawing.Color.White;
            this.lblKayitSayisi.Location = new System.Drawing.Point(670, 260);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(280, 65);
            this.lblKayitSayisi.TabIndex = 13;
            this.lblKayitSayisi.Text = "Kayıt Sayısı: 0";
            this.lblKayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VerimKayitForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1000, 660);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblHayvan);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.lblSut);
            this.Controls.Add(this.cmbHayvan);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.nudSutMiktari);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.lblOrtalama);
            this.Controls.Add(this.lblKayitSayisi);
            this.Controls.Add(this.dgvVerim);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "VerimKayitForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Süt / Verim Kayıt Sistemi";
            this.Load += new System.EventHandler(this.VerimKayitForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSutMiktari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}