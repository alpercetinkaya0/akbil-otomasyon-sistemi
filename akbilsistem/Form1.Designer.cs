namespace akbilsistem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtKartOkuyucu = new TextBox();
            pnlEkran = new Panel();
            lblKartEkleSil = new Label();
            button1 = new Button();
            pnlAltCubuk = new Panel();
            lblMesaj = new Label();
            lblBakiyeYukle = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnYukle = new Button();
            lblTarih = new Label();
            lblSaat = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            timerSaat = new System.Windows.Forms.Timer(components);
            timerKayanYazi = new System.Windows.Forms.Timer(components);
            pnlEkran.SuspendLayout();
            pnlAltCubuk.SuspendLayout();
            SuspendLayout();
            // 
            // txtKartOkuyucu
            // 
            txtKartOkuyucu.Location = new Point(608, 307);
            txtKartOkuyucu.Name = "txtKartOkuyucu";
            txtKartOkuyucu.Size = new Size(0, 27);
            txtKartOkuyucu.TabIndex = 0;
            txtKartOkuyucu.KeyDown += txtKartOkuyucu_KeyDown;
            // 
            // pnlEkran
            // 
            pnlEkran.BackgroundImage = Properties.Resources._582bd664_e78f_4915_b6f4_a8ae0d33e398;
            pnlEkran.BackgroundImageLayout = ImageLayout.Stretch;
            pnlEkran.Controls.Add(lblKartEkleSil);
            pnlEkran.Controls.Add(button1);
            pnlEkran.Controls.Add(pnlAltCubuk);
            pnlEkran.Controls.Add(lblBakiyeYukle);
            pnlEkran.Controls.Add(flowLayoutPanel1);
            pnlEkran.Controls.Add(btnYukle);
            pnlEkran.Controls.Add(lblTarih);
            pnlEkran.Controls.Add(lblSaat);
            pnlEkran.Controls.Add(txtKartOkuyucu);
            pnlEkran.Dock = DockStyle.Fill;
            pnlEkran.Location = new Point(0, 0);
            pnlEkran.Name = "pnlEkran";
            pnlEkran.Size = new Size(1407, 657);
            pnlEkran.TabIndex = 3;
            pnlEkran.Paint += pnlEkran_Paint;
            // 
            // lblKartEkleSil
            // 
            lblKartEkleSil.AutoSize = true;
            lblKartEkleSil.BackColor = Color.Transparent;
            lblKartEkleSil.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKartEkleSil.ForeColor = Color.White;
            lblKartEkleSil.Location = new Point(75, 478);
            lblKartEkleSil.Name = "lblKartEkleSil";
            lblKartEkleSil.Size = new Size(139, 25);
            lblKartEkleSil.TabIndex = 12;
            lblKartEkleSil.Text = "KART EKLE/SİL";
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(68, 340);
            button1.Name = "button1";
            button1.Size = new Size(136, 126);
            button1.TabIndex = 11;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            button1.MouseEnter += button1_MouseEnter;
            button1.MouseLeave += button1_MouseLeave;
            // 
            // pnlAltCubuk
            // 
            pnlAltCubuk.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAltCubuk.BackColor = Color.Navy;
            pnlAltCubuk.Controls.Add(lblMesaj);
            pnlAltCubuk.Location = new Point(0, 561);
            pnlAltCubuk.Name = "pnlAltCubuk";
            pnlAltCubuk.Size = new Size(1407, 95);
            pnlAltCubuk.TabIndex = 9;
            // 
            // lblMesaj
            // 
            lblMesaj.AutoSize = true;
            lblMesaj.BackColor = Color.Transparent;
            lblMesaj.Font = new Font("Arial Narrow", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblMesaj.ForeColor = SystemColors.ButtonFace;
            lblMesaj.Location = new Point(157, 25);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(1123, 43);
            lblMesaj.TabIndex = 0;
            lblMesaj.Text = "--- KARTINIZI OKUTUNUZ---DÜZCE BELEDİYESİ İYİ YOLCULUKLAR DİLER---";
            // 
            // lblBakiyeYukle
            // 
            lblBakiyeYukle.AutoSize = true;
            lblBakiyeYukle.BackColor = Color.Transparent;
            lblBakiyeYukle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBakiyeYukle.ForeColor = Color.White;
            lblBakiyeYukle.Location = new Point(75, 215);
            lblBakiyeYukle.Name = "lblBakiyeYukle";
            lblBakiyeYukle.Size = new Size(136, 25);
            lblBakiyeYukle.TabIndex = 5;
            lblBakiyeYukle.Text = "BAKİYE YÜKLE";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 647);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1407, 10);
            flowLayoutPanel1.TabIndex = 8;
            // 
            // btnYukle
            // 
            btnYukle.Anchor = AnchorStyles.Left;
            btnYukle.BackColor = Color.Transparent;
            btnYukle.FlatAppearance.BorderColor = Color.White;
            btnYukle.FlatAppearance.BorderSize = 0;
            btnYukle.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnYukle.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnYukle.ForeColor = Color.White;
            btnYukle.Image = (Image)resources.GetObject("btnYukle.Image");
            btnYukle.Location = new Point(68, 50);
            btnYukle.Name = "btnYukle";
            btnYukle.Size = new Size(143, 162);
            btnYukle.TabIndex = 4;
            btnYukle.TabStop = false;
            btnYukle.UseVisualStyleBackColor = false;
            btnYukle.Click += btnYukle_Click;
            btnYukle.MouseEnter += btnYukle_MouseEnter;
            btnYukle.MouseLeave += btnYukle_MouseLeave;
            // 
            // lblTarih
            // 
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.AutoSize = true;
            lblTarih.BackColor = Color.Transparent;
            lblTarih.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblTarih.ForeColor = Color.White;
            lblTarih.Location = new Point(865, 9);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(467, 106);
            lblTarih.TabIndex = 6;
            lblTarih.Text = "dd.mm.yyyy";
            // 
            // lblSaat
            // 
            lblSaat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSaat.AutoSize = true;
            lblSaat.BackColor = Color.Transparent;
            lblSaat.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSaat.ForeColor = Color.White;
            lblSaat.Location = new Point(999, 106);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(243, 106);
            lblSaat.TabIndex = 5;
            lblSaat.Text = "xx.xx";
            lblSaat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Interval = 3000;
            timer1.Tick += timer1_Tick;
            // 
            // timerSaat
            // 
            timerSaat.Enabled = true;
            timerSaat.Interval = 1000;
            timerSaat.Tick += timerSaat_Tick;
            // 
            // timerKayanYazi
            // 
            timerKayanYazi.Enabled = true;
            timerKayanYazi.Interval = 3;
            timerKayanYazi.Tick += timerKayanYazi_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1407, 657);
            Controls.Add(pnlEkran);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Load += Form1_Load;
            pnlEkran.ResumeLayout(false);
            pnlEkran.PerformLayout();
            pnlAltCubuk.ResumeLayout(false);
            pnlAltCubuk.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtKartOkuyucu;
        private Panel pnlEkran;
        private Button btnYukle;
        private System.Windows.Forms.Timer timer1;
        private Label lblTarih;
        private Label lblSaat;
        private System.Windows.Forms.Timer timerSaat;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel pnlAltCubuk;
        private Label lblMesaj;
        private System.Windows.Forms.Timer timerKayanYazi;
        private Button button1;
        private Label lblBakiyeYukle;
        private Label lblKartEkleSil;
    }
}
