namespace HayvancilikSuruTakip
{
    partial class YapayZekaAnalizForm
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
            this.pnlSecim = new System.Windows.Forms.Panel();
            this.lblHayvan = new System.Windows.Forms.Label();
            this.cmbHayvan = new System.Windows.Forms.ComboBox();
            this.btnAnalizEt = new System.Windows.Forms.Button();
            this.pnlVerim = new System.Windows.Forms.Panel();
            this.lblVerimBaslik = new System.Windows.Forms.Label();
            this.dgvVerim = new System.Windows.Forms.DataGridView();
            this.pnlSonuc = new System.Windows.Forms.Panel();
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.pnlRisk = new System.Windows.Forms.Panel();
            this.lblRisk = new System.Windows.Forms.Label();
            this.rtbAnalizSonucu = new System.Windows.Forms.RichTextBox();
            this.btnTelegram = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerim)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.pnlSecim.SuspendLayout();
            this.pnlVerim.SuspendLayout();
            this.pnlSonuc.SuspendLayout();
            this.pnlRisk.SuspendLayout();
            this.SuspendLayout();

            // pnlUst
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Size = new System.Drawing.Size(1050, 92);
            this.pnlUst.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlUst.TabIndex = 0;
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(24, 47, 59);
            this.pnlUst.TabStop = false;
            // lblMarka
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Location = new System.Drawing.Point(24, 13);
            this.lblMarka.Size = new System.Drawing.Size(650, 21);
            this.lblMarka.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblMarka.TabIndex = 0;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMarka.ForeColor = System.Drawing.Color.FromArgb(154, 218, 193);
            this.lblMarka.Text = "P12  /  AKILLI SÜRÜ TAKİBİ";
            this.lblMarka.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblBaslik
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Location = new System.Drawing.Point(22, 35);
            this.lblBaslik.Size = new System.Drawing.Size(1000, 43);
            this.lblBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblBaslik.Text = "Yapay zekâ verim ve sağlık analizi";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // pnlSecim
            this.pnlSecim.Name = "pnlSecim";
            this.pnlSecim.Location = new System.Drawing.Point(20, 108);
            this.pnlSecim.Size = new System.Drawing.Size(1010, 84);
            this.pnlSecim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlSecim.TabIndex = 0;
            this.pnlSecim.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlSecim.TabStop = false;
            // lblHayvan
            this.lblHayvan.Name = "lblHayvan";
            this.lblHayvan.Location = new System.Drawing.Point(16, 10);
            this.lblHayvan.Size = new System.Drawing.Size(400, 22);
            this.lblHayvan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblHayvan.TabIndex = 0;
            this.lblHayvan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHayvan.ForeColor = System.Drawing.Color.FromArgb(83, 103, 114);
            this.lblHayvan.Text = "Hayvan seçiniz (küpe numarası)";
            this.lblHayvan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cmbHayvan
            this.cmbHayvan.Name = "cmbHayvan";
            this.cmbHayvan.Location = new System.Drawing.Point(16, 39);
            this.cmbHayvan.Size = new System.Drawing.Size(694, 30);
            this.cmbHayvan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cmbHayvan.TabIndex = 0;
            this.cmbHayvan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHayvan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbHayvan.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.cmbHayvan.FormattingEnabled = true;
            this.cmbHayvan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbHayvan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // btnAnalizEt
            this.btnAnalizEt.Name = "btnAnalizEt";
            this.btnAnalizEt.Location = new System.Drawing.Point(738, 30);
            this.btnAnalizEt.Size = new System.Drawing.Size(256, 40);
            this.btnAnalizEt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAnalizEt.TabIndex = 1;
            this.btnAnalizEt.BackColor = System.Drawing.Color.FromArgb(16, 111, 88);
            this.btnAnalizEt.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAnalizEt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAnalizEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalizEt.FlatAppearance.BorderSize = 0;
            this.btnAnalizEt.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(5, 100, 77);
            this.btnAnalizEt.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(0, 91, 68);
            this.btnAnalizEt.UseVisualStyleBackColor = false;
            this.btnAnalizEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnalizEt.Text = "Yapay Zekâ ile Analiz Et";
            this.btnAnalizEt.Click += new System.EventHandler(this.btnAnalizEt_Click);
            // pnlVerim
            this.pnlVerim.Name = "pnlVerim";
            this.pnlVerim.Location = new System.Drawing.Point(20, 208);
            this.pnlVerim.Size = new System.Drawing.Size(458, 382);
            this.pnlVerim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.pnlVerim.TabIndex = 0;
            this.pnlVerim.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlVerim.TabStop = false;
            // lblVerimBaslik
            this.lblVerimBaslik.Name = "lblVerimBaslik";
            this.lblVerimBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblVerimBaslik.Size = new System.Drawing.Size(426, 33);
            this.lblVerimBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblVerimBaslik.TabIndex = 0;
            this.lblVerimBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVerimBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.lblVerimBaslik.Text = "Süt verim kayıtları";
            this.lblVerimBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // dgvVerim
            this.dgvVerim.Name = "dgvVerim";
            this.dgvVerim.Location = new System.Drawing.Point(16, 58);
            this.dgvVerim.Size = new System.Drawing.Size(426, 308);
            this.dgvVerim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvVerim.TabIndex = 0;
            this.dgvVerim.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvVerim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvVerim.GridColor = System.Drawing.Color.FromArgb(215, 226, 229);
            this.dgvVerim.AllowUserToAddRows = false;
            this.dgvVerim.AllowUserToDeleteRows = false;
            this.dgvVerim.AllowUserToResizeRows = false;
            this.dgvVerim.ReadOnly = true;
            this.dgvVerim.MultiSelect = false;
            this.dgvVerim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVerim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVerim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVerim.ColumnHeadersHeight = 40;
            this.dgvVerim.EnableHeadersVisualStyles = false;
            this.dgvVerim.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvVerim.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvVerim.RowTemplate.Height = 36;
            this.dgvVerim.RowHeadersVisible = false;
            this.dgvVerim.RowHeadersWidth = 55;
            System.Windows.Forms.DataGridViewCellStyle dgvVerimColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvVerimColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvVerimColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvVerimColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvVerimColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvVerimColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dgvVerimColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dgvVerimColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVerim.ColumnHeadersDefaultCellStyle = dgvVerimColumnHeadersDefaultCellStyle;
            System.Windows.Forms.DataGridViewCellStyle dgvVerimDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvVerimDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            dgvVerimDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            dgvVerimDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 237, 226);
            dgvVerimDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvVerimDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dgvVerimDefaultCellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.dgvVerim.DefaultCellStyle = dgvVerimDefaultCellStyle;
            System.Windows.Forms.DataGridViewCellStyle dgvVerimAlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvVerimAlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 249, 249);
            this.dgvVerim.AlternatingRowsDefaultCellStyle = dgvVerimAlternatingRowsDefaultCellStyle;
            System.Windows.Forms.DataGridViewCellStyle dgvVerimRowHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            dgvVerimRowHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(231, 239, 242);
            dgvVerimRowHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvVerimRowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 237, 226);
            dgvVerimRowHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(24, 47, 59);
            dgvVerimRowHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvVerim.RowHeadersDefaultCellStyle = dgvVerimRowHeadersDefaultCellStyle;
            // pnlSonuc
            this.pnlSonuc.Name = "pnlSonuc";
            this.pnlSonuc.Location = new System.Drawing.Point(494, 208);
            this.pnlSonuc.Size = new System.Drawing.Size(536, 382);
            this.pnlSonuc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlSonuc.TabIndex = 0;
            this.pnlSonuc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlSonuc.TabStop = false;
            // lblSonucBaslik
            this.lblSonucBaslik.Name = "lblSonucBaslik";
            this.lblSonucBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblSonucBaslik.Size = new System.Drawing.Size(504, 33);
            this.lblSonucBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblSonucBaslik.TabIndex = 0;
            this.lblSonucBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSonucBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.lblSonucBaslik.Text = "Analiz sonucu";
            this.lblSonucBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // pnlRisk
            this.pnlRisk.Name = "pnlRisk";
            this.pnlRisk.Location = new System.Drawing.Point(16, 54);
            this.pnlRisk.Size = new System.Drawing.Size(504, 38);
            this.pnlRisk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlRisk.TabIndex = 0;
            this.pnlRisk.BackColor = System.Drawing.Color.FromArgb(231, 246, 240);
            this.pnlRisk.TabStop = false;
            // lblRisk
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Location = new System.Drawing.Point(10, 3);
            this.lblRisk.Size = new System.Drawing.Size(484, 32);
            this.lblRisk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblRisk.TabIndex = 0;
            this.lblRisk.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRisk.ForeColor = System.Drawing.Color.FromArgb(24, 47, 59);
            this.lblRisk.Text = "Risk Durumu: Bekleniyor";
            this.lblRisk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // rtbAnalizSonucu
            this.rtbAnalizSonucu.Name = "rtbAnalizSonucu";
            this.rtbAnalizSonucu.Location = new System.Drawing.Point(16, 104);
            this.rtbAnalizSonucu.Size = new System.Drawing.Size(504, 202);
            this.rtbAnalizSonucu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.rtbAnalizSonucu.TabIndex = 0;
            this.rtbAnalizSonucu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rtbAnalizSonucu.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.rtbAnalizSonucu.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.rtbAnalizSonucu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbAnalizSonucu.ReadOnly = true;
            this.rtbAnalizSonucu.Text = "";
            // btnTelegram
            this.btnTelegram.Name = "btnTelegram";
            this.btnTelegram.Location = new System.Drawing.Point(16, 322);
            this.btnTelegram.Size = new System.Drawing.Size(504, 44);
            this.btnTelegram.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnTelegram.TabIndex = 1;
            this.btnTelegram.BackColor = System.Drawing.Color.FromArgb(24, 47, 59);
            this.btnTelegram.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnTelegram.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTelegram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTelegram.FlatAppearance.BorderSize = 0;
            this.btnTelegram.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(13, 36, 48);
            this.btnTelegram.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(4, 27, 39);
            this.btnTelegram.UseVisualStyleBackColor = false;
            this.btnTelegram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTelegram.Text = "Telegram Bildirimi Gönder";
            this.btnTelegram.Click += new System.EventHandler(this.btnTelegram_Click);
            this.pnlUst.Controls.Add(this.lblMarka);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlSecim.Controls.Add(this.lblHayvan);
            this.pnlSecim.Controls.Add(this.cmbHayvan);
            this.pnlSecim.Controls.Add(this.btnAnalizEt);
            this.pnlVerim.Controls.Add(this.lblVerimBaslik);
            this.pnlVerim.Controls.Add(this.dgvVerim);
            this.pnlSonuc.Controls.Add(this.lblSonucBaslik);
            this.pnlSonuc.Controls.Add(this.pnlRisk);
            this.pnlSonuc.Controls.Add(this.rtbAnalizSonucu);
            this.pnlSonuc.Controls.Add(this.btnTelegram);
            this.pnlRisk.Controls.Add(this.lblRisk);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 610);
            this.MinimumSize = new System.Drawing.Size(1016, 640);
            this.BackColor = System.Drawing.Color.FromArgb(239, 244, 246);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ForeColor = System.Drawing.Color.FromArgb(27, 47, 57);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "YapayZekaAnalizForm";
            this.Text = "P12 | Yapay Zekâ Verim ve Sağlık Analizi";
            this.Load += new System.EventHandler(this.YapayZekaAnalizForm_Load);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlSecim);
            this.Controls.Add(this.pnlVerim);
            this.Controls.Add(this.pnlSonuc);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerim)).EndInit();
            this.pnlRisk.ResumeLayout(false);
            this.pnlRisk.PerformLayout();
            this.pnlSonuc.ResumeLayout(false);
            this.pnlSonuc.PerformLayout();
            this.pnlVerim.ResumeLayout(false);
            this.pnlVerim.PerformLayout();
            this.pnlSecim.ResumeLayout(false);
            this.pnlSecim.PerformLayout();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlSecim;
        private System.Windows.Forms.Label lblHayvan;
        private System.Windows.Forms.ComboBox cmbHayvan;
        private System.Windows.Forms.Button btnAnalizEt;
        private System.Windows.Forms.Panel pnlVerim;
        private System.Windows.Forms.Label lblVerimBaslik;
        private System.Windows.Forms.DataGridView dgvVerim;
        private System.Windows.Forms.Panel pnlSonuc;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Panel pnlRisk;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.RichTextBox rtbAnalizSonucu;
        private System.Windows.Forms.Button btnTelegram;
    }
}
