namespace HayvancilikSuruTakip
{
    partial class AsiTedaviForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbHayvan = new System.Windows.Forms.ComboBox();
            this.cmbIslemTuru = new System.Windows.Forms.ComboBox();
            this.txtIslemAdi = new System.Windows.Forms.TextBox();
            this.dtpIslemTarihi = new System.Windows.Forms.DateTimePicker();
            this.nudTekrarGun = new System.Windows.Forms.NumericUpDown();
            this.nudHatirlatmaGun = new System.Windows.Forms.NumericUpDown();
            this.dgvTakvim = new System.Windows.Forms.DataGridView();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudTekrarGun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHatirlatmaGun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakvim)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbHayvan
            // 
            this.cmbHayvan.FormattingEnabled = true;
            this.cmbHayvan.Location = new System.Drawing.Point(287, 472);
            this.cmbHayvan.Name = "cmbHayvan";
            this.cmbHayvan.Size = new System.Drawing.Size(166, 24);
            this.cmbHayvan.TabIndex = 0;
            // 
            // cmbIslemTuru
            // 
            this.cmbIslemTuru.FormattingEnabled = true;
            this.cmbIslemTuru.Location = new System.Drawing.Point(287, 549);
            this.cmbIslemTuru.Name = "cmbIslemTuru";
            this.cmbIslemTuru.Size = new System.Drawing.Size(166, 24);
            this.cmbIslemTuru.TabIndex = 1;
            // 
            // txtIslemAdi
            // 
            this.txtIslemAdi.Location = new System.Drawing.Point(528, 474);
            this.txtIslemAdi.Name = "txtIslemAdi";
            this.txtIslemAdi.Size = new System.Drawing.Size(188, 22);
            this.txtIslemAdi.TabIndex = 2;
            // 
            // dtpIslemTarihi
            // 
            this.dtpIslemTarihi.Location = new System.Drawing.Point(685, 12);
            this.dtpIslemTarihi.Name = "dtpIslemTarihi";
            this.dtpIslemTarihi.Size = new System.Drawing.Size(243, 22);
            this.dtpIslemTarihi.TabIndex = 3;
            // 
            // nudTekrarGun
            // 
            this.nudTekrarGun.Location = new System.Drawing.Point(8, 560);
            this.nudTekrarGun.Name = "nudTekrarGun";
            this.nudTekrarGun.Size = new System.Drawing.Size(144, 22);
            this.nudTekrarGun.TabIndex = 4;
            // 
            // nudHatirlatmaGun
            // 
            this.nudHatirlatmaGun.Location = new System.Drawing.Point(12, 474);
            this.nudHatirlatmaGun.Name = "nudHatirlatmaGun";
            this.nudHatirlatmaGun.Size = new System.Drawing.Size(140, 22);
            this.nudHatirlatmaGun.TabIndex = 5;
            // 
            // dgvTakvim
            // 
            this.dgvTakvim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTakvim.Location = new System.Drawing.Point(8, 49);
            this.dgvTakvim.Name = "dgvTakvim";
            this.dgvTakvim.RowHeadersWidth = 51;
            this.dgvTakvim.RowTemplate.Height = 24;
            this.dgvTakvim.Size = new System.Drawing.Size(859, 316);
            this.dgvTakvim.TabIndex = 6;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(561, 531);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(139, 51);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 443);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Hatırlatma günü:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 516);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Tekrar gün :";
            // 
            // AsiTedaviForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(963, 605);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.dgvTakvim);
            this.Controls.Add(this.nudHatirlatmaGun);
            this.Controls.Add(this.nudTekrarGun);
            this.Controls.Add(this.dtpIslemTarihi);
            this.Controls.Add(this.txtIslemAdi);
            this.Controls.Add(this.cmbIslemTuru);
            this.Controls.Add(this.cmbHayvan);
            this.Name = "AsiTedaviForm";
            this.Text = "AsiTedaviForm";
            this.Load += new System.EventHandler(this.AsiTedaviForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudTekrarGun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHatirlatmaGun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTakvim)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbHayvan;
        private System.Windows.Forms.ComboBox cmbIslemTuru;
        private System.Windows.Forms.TextBox txtIslemAdi;
        private System.Windows.Forms.DateTimePicker dtpIslemTarihi;
        private System.Windows.Forms.NumericUpDown nudTekrarGun;
        private System.Windows.Forms.NumericUpDown nudHatirlatmaGun;
        private System.Windows.Forms.DataGridView dgvTakvim;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}