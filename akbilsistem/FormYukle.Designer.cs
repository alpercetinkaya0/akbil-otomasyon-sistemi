namespace akbilsistem
{
    partial class FormYukle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormYukle));
            txtKartID = new TextBox();
            txtMiktar = new TextBox();
            btn20 = new Button();
            btn50 = new Button();
            btn100 = new Button();
            btn200 = new Button();
            label1 = new Label();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // txtKartID
            // 
            txtKartID.Location = new Point(-100, -100);
            txtKartID.Name = "txtKartID";
            txtKartID.PasswordChar = '*';
            txtKartID.Size = new Size(125, 27);
            txtKartID.TabIndex = 0;
            txtKartID.TextChanged += txtKartID_TextChanged;
            // 
            // txtMiktar
            // 
            txtMiktar.Location = new Point(2, 1);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(125, 27);
            txtMiktar.TabIndex = 4;
            txtMiktar.Visible = false;
            // 
            // btn20
            // 
            btn20.BackColor = Color.FromArgb(20, 40, 65);
            btn20.FlatAppearance.BorderColor = Color.White;
            btn20.FlatAppearance.BorderSize = 2;
            btn20.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 70, 110);
            btn20.FlatStyle = FlatStyle.Flat;
            btn20.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn20.ForeColor = Color.White;
            btn20.Location = new Point(240, 151);
            btn20.Name = "btn20";
            btn20.Size = new Size(150, 100);
            btn20.TabIndex = 5;
            btn20.Text = "20 TL";
            btn20.UseVisualStyleBackColor = false;
            btn20.Click += btn20_Click;
            // 
            // btn50
            // 
            btn50.BackColor = Color.FromArgb(20, 40, 65);
            btn50.FlatAppearance.BorderColor = Color.White;
            btn50.FlatAppearance.BorderSize = 2;
            btn50.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 70, 110);
            btn50.FlatStyle = FlatStyle.Flat;
            btn50.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn50.ForeColor = Color.White;
            btn50.Location = new Point(453, 151);
            btn50.Name = "btn50";
            btn50.Size = new Size(150, 100);
            btn50.TabIndex = 6;
            btn50.Text = "50 TL";
            btn50.UseVisualStyleBackColor = false;
            btn50.Click += btn50_Click;
            // 
            // btn100
            // 
            btn100.BackColor = Color.FromArgb(20, 40, 65);
            btn100.FlatAppearance.BorderColor = Color.White;
            btn100.FlatAppearance.BorderSize = 2;
            btn100.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 70, 110);
            btn100.FlatStyle = FlatStyle.Flat;
            btn100.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn100.ForeColor = Color.White;
            btn100.Location = new Point(240, 275);
            btn100.Name = "btn100";
            btn100.Size = new Size(150, 100);
            btn100.TabIndex = 7;
            btn100.Text = "100 TL";
            btn100.UseVisualStyleBackColor = false;
            btn100.Click += btn100_Click;
            // 
            // btn200
            // 
            btn200.BackColor = Color.FromArgb(25, 40, 65);
            btn200.FlatAppearance.BorderColor = Color.White;
            btn200.FlatAppearance.BorderSize = 2;
            btn200.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 70, 110);
            btn200.FlatStyle = FlatStyle.Flat;
            btn200.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btn200.ForeColor = Color.White;
            btn200.Location = new Point(453, 275);
            btn200.Name = "btn200";
            btn200.Size = new Size(150, 100);
            btn200.TabIndex = 8;
            btn200.Text = "200 TL";
            btn200.UseVisualStyleBackColor = false;
            btn200.Click += btn200_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(62, 82);
            label1.Name = "label1";
            label1.Size = new Size(692, 31);
            label1.TabIndex = 9;
            label1.Text = "LÜTFEN ÖNCE MİKTARI SEÇİNİZ SONRA KARTINIZI OKUTUNUZ";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblDurum.ForeColor = Color.FromArgb(0, 200, 100);
            lblDurum.Location = new Point(192, 27);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(318, 31);
            lblDurum.TabIndex = 10;
            lblDurum.Text = "YÜKLEME İŞLEMİ BAŞARILI !";
            lblDurum.Visible = false;
            // 
            // FormYukle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 25, 45);
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(label1);
            Controls.Add(btn200);
            Controls.Add(btn100);
            Controls.Add(btn50);
            Controls.Add(btn20);
            Controls.Add(txtMiktar);
            Controls.Add(txtKartID);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormYukle";
            Text = "Form2";
            Load += FormYukle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtKartID;
        private TextBox txtMiktar;
        private Button btn20;
        private Button btn50;
        private Button btn100;
        private Button btn200;
        private Label label1;
        private Label lblDurum;
    }
}