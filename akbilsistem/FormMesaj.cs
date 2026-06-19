using System;
using System.Drawing;
using System.Windows.Forms;

namespace akbilsistem
{
    public partial class FormMesaj : Form
    {
        public FormMesaj()
        {
            InitializeComponent();
        }
        public void MesajSetEt(string mesaj, Color arkaPlanRengi, string altBilgi)
        {
            this.BackColor = arkaPlanRengi;
            lblMesaj.Text = mesaj;      // FormMesaj üzerine eklediğin büyük label
            lblAltBilgi.Text = altBilgi; // FormMesaj üzerine eklediğin küçük label
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormMesaj_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void lblMesaj_Click(object sender, EventArgs e)
        {

        }
    }
}
