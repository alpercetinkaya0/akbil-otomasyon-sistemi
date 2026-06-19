namespace akbilsistem
{
    partial class FormKartYonetimi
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
            cmbKartTipi = new ComboBox();
            txtBaslangicBakiye = new TextBox();
            btnSilModu = new Button();
            lblKartTipi = new Label();
            txtKartID = new TextBox();
            lblYonetimBaslik = new Label();
            label1 = new Label();
            lblDurum = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // cmbKartTipi
            // 
            cmbKartTipi.BackColor = Color.FromArgb(52, 72, 85);
            cmbKartTipi.FlatStyle = FlatStyle.Flat;
            cmbKartTipi.FormattingEnabled = true;
            cmbKartTipi.Location = new Point(289, 254);
            cmbKartTipi.Name = "cmbKartTipi";
            cmbKartTipi.Size = new Size(125, 28);
            cmbKartTipi.TabIndex = 0;
            cmbKartTipi.SelectedIndexChanged += cmbKartTipi_SelectedIndexChanged;
            // 
            // txtBaslangicBakiye
            // 
            txtBaslangicBakiye.Location = new Point(289, 185);
            txtBaslangicBakiye.Name = "txtBaslangicBakiye";
            txtBaslangicBakiye.Size = new Size(36, 27);
            txtBaslangicBakiye.TabIndex = 1;
            txtBaslangicBakiye.KeyDown += txtBaslangicBakiye_KeyDown;
            // 
            // btnSilModu
            // 
            btnSilModu.BackColor = Color.Lime;
            btnSilModu.FlatAppearance.BorderColor = Color.LimeGreen;
            btnSilModu.FlatAppearance.BorderSize = 0;
            btnSilModu.FlatStyle = FlatStyle.Flat;
            btnSilModu.ForeColor = Color.White;
            btnSilModu.Location = new Point(113, 122);
            btnSilModu.Name = "btnSilModu";
            btnSilModu.Size = new Size(301, 29);
            btnSilModu.TabIndex = 2;
            btnSilModu.Text = "Mod:Kart Ekleme";
            btnSilModu.UseVisualStyleBackColor = false;
            btnSilModu.Click += btnSilModu_Click;
            // 
            // lblKartTipi
            // 
            lblKartTipi.AutoSize = true;
            lblKartTipi.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblKartTipi.ForeColor = Color.White;
            lblKartTipi.Location = new Point(113, 254);
            lblKartTipi.Name = "lblKartTipi";
            lblKartTipi.Size = new Size(138, 25);
            lblKartTipi.TabIndex = 3;
            lblKartTipi.Text = "Kart Tipi Seçiniz:";
            // 
            // txtKartID
            // 
            txtKartID.Location = new Point(-100, -100);
            txtKartID.Name = "txtKartID";
            txtKartID.Size = new Size(125, 27);
            txtKartID.TabIndex = 0;
            txtKartID.TextChanged += txtKartID_TextChanged;
            txtKartID.KeyDown += txtKartID_KeyDown;
            // 
            // lblYonetimBaslik
            // 
            lblYonetimBaslik.AutoSize = true;
            lblYonetimBaslik.BackColor = Color.FromArgb(25, 35, 55);
            lblYonetimBaslik.Dock = DockStyle.Top;
            lblYonetimBaslik.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblYonetimBaslik.ForeColor = Color.White;
            lblYonetimBaslik.Location = new Point(0, 0);
            lblYonetimBaslik.Name = "lblYonetimBaslik";
            lblYonetimBaslik.Size = new Size(263, 38);
            lblYonetimBaslik.TabIndex = 6;
            lblYonetimBaslik.Text = "Kart Ekleme Paneli";
            lblYonetimBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(113, 184);
            label1.Name = "label1";
            label1.Size = new Size(156, 25);
            label1.TabIndex = 7;
            label1.Text = "Başlangıç Bakiyesi:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.BackColor = Color.FromArgb(15, 25, 45);
            lblDurum.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDurum.ForeColor = Color.White;
            lblDurum.Location = new Point(113, 297);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(287, 28);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Kart Okutulması Bekleniyor...";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(331, 185);
            label2.Name = "label2";
            label2.Size = new Size(32, 25);
            label2.TabIndex = 9;
            label2.Text = "TL";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(131, 223);
            label3.Name = "label3";
            label3.Size = new Size(242, 28);
            label3.TabIndex = 10;
            label3.Text = "Silinecek kartı okutunuz";
            label3.Visible = false;
            // 
            // FormKartYonetimi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 25, 45);
            ClientSize = new Size(530, 453);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblDurum);
            Controls.Add(label1);
            Controls.Add(lblYonetimBaslik);
            Controls.Add(txtKartID);
            Controls.Add(lblKartTipi);
            Controls.Add(btnSilModu);
            Controls.Add(txtBaslangicBakiye);
            Controls.Add(cmbKartTipi);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormKartYonetimi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kart Yönetim Paneli";
            Load += FormKartYonetimi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbKartTipi;
        private TextBox txtBaslangicBakiye;
        private Button btnSilModu;
        private Label lblKartTipi;
        private TextBox txtKartID;
        private Label lblYonetimBaslik;
        private Label label1;
        private Label lblDurum;
        private Label label2;
        private Label label3;
    }
}