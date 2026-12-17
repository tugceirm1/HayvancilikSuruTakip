namespace HayvancilikSuruTakip
{
    partial class AsiTedaviForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblMarka = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlTakvim = new System.Windows.Forms.Panel();
            this.lblTakvimBaslik = new System.Windows.Forms.Label();
            this.lblTakvimBilgi = new System.Windows.Forms.Label();
            this.dgvTakvim = new System.Windows.Forms.DataGridView();
            this.pnlKayit = new System.Windows.Forms.Panel();
            this.lblKayitBaslik = new System.Windows.Forms.Label();
            this.lblHayvan = new System.Windows.Forms.Label();
            this.cmbHayvan = new System.Windows.Forms.ComboBox();
            this.lblIslemTuru = new System.Windows.Forms.Label();
            this.cmbIslemTuru = new System.Windows.Forms.ComboBox();
            this.lblIslemAdi = new System.Windows.Forms.Label();
            this.txtIslemAdi = new System.Windows.Forms.TextBox();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpIslemTarihi = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudTekrarGun = new System.Windows.Forms.NumericUpDown();
            this.nudHatirlatmaGun = new System.Windows.Forms.NumericUpDown();
            this.lblHatirlatmaBilgi = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakvim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTekrarGun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHatirlatmaGun)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.pnlTakvim.SuspendLayout();
            this.pnlKayit.SuspendLayout();
            this.SuspendLayout();

            // pnlUst
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Size = new System.Drawing.Size(1120, 92);
            this.pnlUst.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlUst.TabIndex = 0;
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(24, 47, 59);
            this.pnlUst.TabStop = false;
            // lblMarka
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Location = new System.Drawing.Point(24, 13);
            this.lblMarka.Size = new System.Drawing.Size(600, 21);
            this.lblMarka.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblMarka.TabIndex = 0;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMarka.ForeColor = System.Drawing.Color.FromArgb(154, 218, 193);
            this.lblMarka.Text = "P12  /  SAĞLIK YÖNETİMİ";
            this.lblMarka.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblBaslik
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Location = new System.Drawing.Point(22, 35);
            this.lblBaslik.Size = new System.Drawing.Size(650, 43);
            this.lblBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblBaslik.Text = "Aşı ve tedavi takvimi";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // pnlTakvim
            this.pnlTakvim.Name = "pnlTakvim";
            this.pnlTakvim.Location = new System.Drawing.Point(20, 108);
            this.pnlTakvim.Size = new System.Drawing.Size(708, 482);
            this.pnlTakvim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlTakvim.TabIndex = 0;
            this.pnlTakvim.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlTakvim.TabStop = false;
            // lblTakvimBaslik
            this.lblTakvimBaslik.Name = "lblTakvimBaslik";
            this.lblTakvimBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblTakvimBaslik.Size = new System.Drawing.Size(570, 35);
            this.lblTakvimBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblTakvimBaslik.TabIndex = 0;
            this.lblTakvimBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTakvimBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.lblTakvimBaslik.Text = "Sağlık kayıtları";
            this.lblTakvimBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblTakvimBilgi
            this.lblTakvimBilgi.Name = "lblTakvimBilgi";
            this.lblTakvimBilgi.Location = new System.Drawing.Point(16, 49);
            this.lblTakvimBilgi.Size = new System.Drawing.Size(600, 26);
            this.lblTakvimBilgi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblTakvimBilgi.TabIndex = 0;
            this.lblTakvimBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTakvimBilgi.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.lblTakvimBilgi.Text = "Uygulanan işlemler ve sonraki aşı tarihleri";
            this.lblTakvimBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // dgvTakvim
            this.dgvTakvim.Name = "dgvTakvim";
            this.dgvTakvim.Location = new System.Drawing.Point(16, 88);
            this.dgvTakvim.Size = new System.Drawing.Size(676, 378);
            this.dgvTakvim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvTakvim.TabIndex = 0;
            this.dgvTakvim.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvTakvim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvTakvim.GridColor = System.Drawing.Color.FromArgb(215, 226, 229);
            this.dgvTakvim.AllowUserToAddRows = false;
            this.dgvTakvim.AllowUserToDeleteRows = false;
            this.dgvTakvim.AllowUserToResizeRows = false;
            this.dgvTakvim.ReadOnly = true;
            this.dgvTakvim.MultiSelect = false;
            this.dgvTakvim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTakvim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTakvim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTakvim.ColumnHeadersHeight = 40;
            this.dgvTakvim.EnableHeadersVisualStyles = false;
            this.dgvTakvim.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvTakvim.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTakvim.RowTemplate.Height = 36;
            this.dgvTakvim.RowHeadersVisible = false;
            this.dgvTakvim.RowHeadersWidth = 55;
            System.Windows.Forms.DataGridViewCellStyle dgvTakvimColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvTakvimColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvTakvimColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvTakvimColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvTakvimColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvTakvimColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dgvTakvimColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dgvTakvimColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTakvim.ColumnHeadersDefaultCellStyle = dgvTakvimColumnHeadersDefaultCellStyle;
            System.Windows.Forms.DataGridViewCellStyle dgvTakvimDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvTakvimDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvTakvimDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            dgvTakvimDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 237, 226);
            dgvTakvimDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvTakvimDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dgvTakvimDefaultCellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.dgvTakvim.DefaultCellStyle = dgvTakvimDefaultCellStyle;
            System.Windows.Forms.DataGridViewCellStyle dgvTakvimAlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvTakvimAlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 249, 249);
            this.dgvTakvim.AlternatingRowsDefaultCellStyle = dgvTakvimAlternatingRowsDefaultCellStyle;
            System.Windows.Forms.DataGridViewCellStyle dgvTakvimRowHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvTakvimRowHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(231, 239, 242);
            dgvTakvimRowHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvTakvimRowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 237, 226);
            dgvTakvimRowHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvTakvimRowHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvTakvim.RowHeadersDefaultCellStyle = dgvTakvimRowHeadersDefaultCellStyle;
            // pnlKayit
            this.pnlKayit.Name = "pnlKayit";
            this.pnlKayit.Location = new System.Drawing.Point(744, 108);
            this.pnlKayit.Size = new System.Drawing.Size(356, 482);
            this.pnlKayit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.pnlKayit.TabIndex = 0;
            this.pnlKayit.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlKayit.TabStop = false;
            // lblKayitBaslik
            this.lblKayitBaslik.Name = "lblKayitBaslik";
            this.lblKayitBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblKayitBaslik.Size = new System.Drawing.Size(323, 35);
            this.lblKayitBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblKayitBaslik.TabIndex = 0;
            this.lblKayitBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.lblKayitBaslik.Text = "Yeni sağlık kaydı";
            this.lblKayitBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblHayvan
            this.lblHayvan.Name = "lblHayvan";
            this.lblHayvan.Location = new System.Drawing.Point(16, 57);
            this.lblHayvan.Size = new System.Drawing.Size(320, 21);
            this.lblHayvan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblHayvan.TabIndex = 0;
            this.lblHayvan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHayvan.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.lblHayvan.Text = "Hayvan";
            this.lblHayvan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cmbHayvan
            this.cmbHayvan.Name = "cmbHayvan";
            this.cmbHayvan.Location = new System.Drawing.Point(16, 80);
            this.cmbHayvan.Size = new System.Drawing.Size(324, 29);
            this.cmbHayvan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.cmbHayvan.TabIndex = 0;
            this.cmbHayvan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHayvan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbHayvan.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.cmbHayvan.FormattingEnabled = true;
            this.cmbHayvan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            // lblIslemTuru
            this.lblIslemTuru.Name = "lblIslemTuru";
            this.lblIslemTuru.Location = new System.Drawing.Point(16, 119);
            this.lblIslemTuru.Size = new System.Drawing.Size(320, 21);
            this.lblIslemTuru.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblIslemTuru.TabIndex = 0;
            this.lblIslemTuru.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIslemTuru.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.lblIslemTuru.Text = "İşlem türü";
            this.lblIslemTuru.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cmbIslemTuru
            this.cmbIslemTuru.Name = "cmbIslemTuru";
            this.cmbIslemTuru.Location = new System.Drawing.Point(16, 142);
            this.cmbIslemTuru.Size = new System.Drawing.Size(324, 29);
            this.cmbIslemTuru.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.cmbIslemTuru.TabIndex = 1;
            this.cmbIslemTuru.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbIslemTuru.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbIslemTuru.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.cmbIslemTuru.FormattingEnabled = true;
            this.cmbIslemTuru.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            // lblIslemAdi
            this.lblIslemAdi.Name = "lblIslemAdi";
            this.lblIslemAdi.Location = new System.Drawing.Point(16, 181);
            this.lblIslemAdi.Size = new System.Drawing.Size(320, 21);
            this.lblIslemAdi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblIslemAdi.TabIndex = 0;
            this.lblIslemAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIslemAdi.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.lblIslemAdi.Text = "İşlem adı";
            this.lblIslemAdi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // txtIslemAdi
            this.txtIslemAdi.Name = "txtIslemAdi";
            this.txtIslemAdi.Location = new System.Drawing.Point(16, 204);
            this.txtIslemAdi.Size = new System.Drawing.Size(324, 29);
            this.txtIslemAdi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.txtIslemAdi.TabIndex = 2;
            this.txtIslemAdi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtIslemAdi.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtIslemAdi.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.txtIslemAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblTarih
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Location = new System.Drawing.Point(16, 243);
            this.lblTarih.Size = new System.Drawing.Size(320, 21);
            this.lblTarih.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblTarih.TabIndex = 0;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.lblTarih.Text = "Uygulama tarihi";
            this.lblTarih.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // dtpIslemTarihi
            this.dtpIslemTarihi.Name = "dtpIslemTarihi";
            this.dtpIslemTarihi.Location = new System.Drawing.Point(16, 266);
            this.dtpIslemTarihi.Size = new System.Drawing.Size(324, 29);
            this.dtpIslemTarihi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dtpIslemTarihi.TabIndex = 3;
            this.dtpIslemTarihi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpIslemTarihi.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dtpIslemTarihi.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.dtpIslemTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpIslemTarihi.CustomFormat = "dd.MM.yyyy";
            // label2
            this.label2.Name = "label2";
            this.label2.Location = new System.Drawing.Point(16, 307);
            this.label2.Size = new System.Drawing.Size(156, 21);
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label2.TabIndex = 0;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.label2.Text = "Tekrar aralığı (gün)";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // label1
            this.label1.Name = "label1";
            this.label1.Location = new System.Drawing.Point(184, 307);
            this.label1.Size = new System.Drawing.Size(156, 21);
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label1.TabIndex = 0;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.label1.Text = "Hatırlatma (gün)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // nudTekrarGun
            this.nudTekrarGun.Name = "nudTekrarGun";
            this.nudTekrarGun.Location = new System.Drawing.Point(16, 331);
            this.nudTekrarGun.Size = new System.Drawing.Size(156, 29);
            this.nudTekrarGun.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.nudTekrarGun.TabIndex = 4;
            this.nudTekrarGun.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudTekrarGun.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.nudTekrarGun.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.nudTekrarGun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // nudHatirlatmaGun
            this.nudHatirlatmaGun.Name = "nudHatirlatmaGun";
            this.nudHatirlatmaGun.Location = new System.Drawing.Point(184, 331);
            this.nudHatirlatmaGun.Size = new System.Drawing.Size(156, 29);
            this.nudHatirlatmaGun.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.nudHatirlatmaGun.TabIndex = 5;
            this.nudHatirlatmaGun.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.nudHatirlatmaGun.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.nudHatirlatmaGun.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.nudHatirlatmaGun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblHatirlatmaBilgi
            this.lblHatirlatmaBilgi.Name = "lblHatirlatmaBilgi";
            this.lblHatirlatmaBilgi.Location = new System.Drawing.Point(16, 368);
            this.lblHatirlatmaBilgi.Size = new System.Drawing.Size(324, 36);
            this.lblHatirlatmaBilgi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblHatirlatmaBilgi.TabIndex = 0;
            this.lblHatirlatmaBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHatirlatmaBilgi.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.lblHatirlatmaBilgi.Text = "Aşı tekrar ve hatırlatma süreleri için gün sayısını girin.";
            this.lblHatirlatmaBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // btnKaydet
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Location = new System.Drawing.Point(16, 421);
            this.btnKaydet.Size = new System.Drawing.Size(324, 43);
            this.btnKaydet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(16, 111, 88);
            this.btnKaydet.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(5, 100, 77);
            this.btnKaydet.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 91, 68);
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.Text = "+  Kaydı Oluştur";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.pnlUst.Controls.Add(this.lblMarka);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlTakvim.Controls.Add(this.lblTakvimBaslik);
            this.pnlTakvim.Controls.Add(this.lblTakvimBilgi);
            this.pnlTakvim.Controls.Add(this.dgvTakvim);
            this.pnlKayit.Controls.Add(this.lblKayitBaslik);
            this.pnlKayit.Controls.Add(this.lblHayvan);
            this.pnlKayit.Controls.Add(this.cmbHayvan);
            this.pnlKayit.Controls.Add(this.lblIslemTuru);
            this.pnlKayit.Controls.Add(this.cmbIslemTuru);
            this.pnlKayit.Controls.Add(this.lblIslemAdi);
            this.pnlKayit.Controls.Add(this.txtIslemAdi);
            this.pnlKayit.Controls.Add(this.lblTarih);
            this.pnlKayit.Controls.Add(this.dtpIslemTarihi);
            this.pnlKayit.Controls.Add(this.label2);
            this.pnlKayit.Controls.Add(this.label1);
            this.pnlKayit.Controls.Add(this.nudTekrarGun);
            this.pnlKayit.Controls.Add(this.nudHatirlatmaGun);
            this.pnlKayit.Controls.Add(this.lblHatirlatmaBilgi);
            this.pnlKayit.Controls.Add(this.btnKaydet);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1120, 610);
            this.MinimumSize = new System.Drawing.Size(1056, 640);
            this.BackColor = System.Drawing.Color.FromArgb(239, 244, 246);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "AsiTedaviForm";
            this.Text = "P12 | Aşı ve Tedavi Takvimi";
            this.Load += new System.EventHandler(this.AsiTedaviForm_Load);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlTakvim);
            this.Controls.Add(this.pnlKayit);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakvim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTekrarGun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHatirlatmaGun)).EndInit();
            this.pnlKayit.ResumeLayout(false);
            this.pnlKayit.PerformLayout();
            this.pnlTakvim.ResumeLayout(false);
            this.pnlTakvim.PerformLayout();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlTakvim;
        private System.Windows.Forms.Label lblTakvimBaslik;
        private System.Windows.Forms.Label lblTakvimBilgi;
        private System.Windows.Forms.DataGridView dgvTakvim;
        private System.Windows.Forms.Panel pnlKayit;
        private System.Windows.Forms.Label lblKayitBaslik;
        private System.Windows.Forms.Label lblHayvan;
        private System.Windows.Forms.ComboBox cmbHayvan;
        private System.Windows.Forms.Label lblIslemTuru;
        private System.Windows.Forms.ComboBox cmbIslemTuru;
        private System.Windows.Forms.Label lblIslemAdi;
        private System.Windows.Forms.TextBox txtIslemAdi;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpIslemTarihi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudTekrarGun;
        private System.Windows.Forms.NumericUpDown nudHatirlatmaGun;
        private System.Windows.Forms.Label lblHatirlatmaBilgi;
        private System.Windows.Forms.Button btnKaydet;
    }
}
