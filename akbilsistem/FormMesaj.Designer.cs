namespace akbilsistem
{
    partial class FormMesaj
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
            components = new System.ComponentModel.Container();
            lblMesaj = new Label();
            lblAltBilgi = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblMesaj
            // 
            lblMesaj.Anchor = AnchorStyles.None;
            lblMesaj.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMesaj.ForeColor = SystemColors.ButtonHighlight;
            lblMesaj.Location = new Point(65, 96);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(1425, 232);
            lblMesaj.TabIndex = 0;
            lblMesaj.Text = "label1";
            lblMesaj.TextAlign = ContentAlignment.MiddleCenter;
            lblMesaj.Click += lblMesaj_Click;
            // 
            // lblAltBilgi
            // 
            lblAltBilgi.Anchor = AnchorStyles.None;
            lblAltBilgi.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAltBilgi.ForeColor = SystemColors.ButtonHighlight;
            lblAltBilgi.Location = new Point(74, 367);
            lblAltBilgi.Name = "lblAltBilgi";
            lblAltBilgi.Size = new Size(1439, 175);
            lblAltBilgi.TabIndex = 1;
            lblAltBilgi.Text = "label2";
            lblAltBilgi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Interval = 2500;
            timer1.Tick += timer1_Tick;
            // 
            // FormMesaj
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1815, 723);
            Controls.Add(lblAltBilgi);
            Controls.Add(lblMesaj);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormMesaj";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMesaj";
            TopMost = true;
            WindowState = FormWindowState.Maximized;
            Load += FormMesaj_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label lblMesaj;
        private Label lblAltBilgi;
        private System.Windows.Forms.Timer timer1;
    }
}