using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace akbilsistem
{
    public partial class FormYukle : System.Windows.Forms.Form
    {
        // Bağlantı adresi 
        private string baglantiAdresi = @"Server=(localdb)\MSSQLLocalDB;Database=AkbilSistemi;Trusted_Connection=True;";

        public FormYukle()
        {
            InitializeComponent();
        }

        // --- FORM İLK AÇILDIĞINDA ÇALIŞACAK KOD ---
        private void FormYukle_Load(object sender, EventArgs e)
        {
            // Form açılır açılmaz arka plandaki gizli miktar kutusuna varsayılan 20 yazıyoruz
            txtMiktar.Text = "20";

            // 20 TL butonunun seçili olduğunu belli etmek için rengini yeşil yapıyoruz
            btn20.BackColor = Color.ForestGreen;

            // İmleci gizli olan txtKartID kutusuna odaklıyoruz ki RFID kartı direkt okuyabilsin
            this.ActiveControl = txtKartID;
            txtKartID.Focus();
        }

        // --- MİKTAR BUTONLARININ TIKLANMA OLAYLARI ---
        private void btn20_Click(object sender, EventArgs e) { txtMiktar.Text = "20"; ButonRenkleriniGuncelle(btn20); }
        private void btn50_Click(object sender, EventArgs e) { txtMiktar.Text = "50"; ButonRenkleriniGuncelle(btn50); }
        private void btn100_Click(object sender, EventArgs e) { txtMiktar.Text = "100"; ButonRenkleriniGuncelle(btn100); }
        private void btn200_Click(object sender, EventArgs e) { txtMiktar.Text = "200"; ButonRenkleriniGuncelle(btn200); }

        // --- BUTON RENKLERİNİ GÜNCELLEYEN YARDIMCI METOT ---
        private void ButonRenkleriniGuncelle(Button secilenButon)
        {
            // Önce tüm butonları eski orijinal rengine döndürüyoruz
            btn20.BackColor = Color.FromArgb(60, 60, 80);
            btn50.BackColor = Color.FromArgb(60, 60, 80);
            btn100.BackColor = Color.FromArgb(60, 60, 80);
            btn200.BackColor = Color.FromArgb(60, 60, 80);

            // Sadece kullanıcının tıkladığı butonu yeşil yapıyoruz
            secilenButon.BackColor = Color.ForestGreen;

            // Butona tıklandıktan sonra odağı tekrar kart kutusuna alıyoruz
            txtKartID.Focus();
        }

        // --- ANA BAKIYE YÜKLEME MEKANİZMASI ---
        private void BakiyeYukle(string id)
        {
            string miktarMetni = txtMiktar.Text.Trim().Replace('.', ',');
            if (!decimal.TryParse(miktarMetni, out decimal miktar))
            {
                MessageBox.Show("Lütfen geçerli bir miktar seçildiğinden emin olun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKartID.Clear();
                txtKartID.Focus();
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open();
                    // WHERE TRIM(KartID) ile SQL tarafındaki char(10) boşluk uyumsuzluklarını sıfırlıyoruz
                    string sorgu = "UPDATE Kartlar SET Bakiye = Bakiye + @miktar WHERE TRIM(KartID) = @id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@miktar", miktar);
                        komut.Parameters.AddWithValue("@id", id);

                        int sonuc = komut.ExecuteNonQuery();

                        if (sonuc > 0)
                        {
                            // 1. Gizli olan yeşil başarı yazısını görünür yapıyoruz
                            lblDurum.Text = $"{miktar} TL Yükleme İşleminiz Başarılı!";
                            lblDurum.Visible = true;

                            // 2. Formun ekranı anında yenilemesini sağlıyoruz ki yazı hemen gelsin
                            this.Refresh();

                            // 3. Kullanıcı yazıyı rahatça okuyabilsin diye sistemi 2 saniye (2000 milisaniye) bekletiyoruz
                            System.Threading.Thread.Sleep(2000);

                            // 4. Süre bitince formu kapatıp ana ekrana dönüyoruz
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show($"Kart bulunamadı!\nOkunan ID: [{id}]\nLütfen veri tabanındaki ID ile karşılaştırın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtKartID.Clear();
                            txtKartID.Focus();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("BAĞLANTI HATASI DETAYI:\n\n" + ex.ToString(), "Kritik Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtKartID.Clear();
                    txtKartID.Focus();
                }
            }
        }

        // --- 1. KORUMA: 10 HANELİ KART TAM OKUNDUĞU AN (ENTER GELMESE BİLE) ÇALIŞIR ---
        private void txtKartID_TextChanged(object sender, EventArgs e)
        {
            string id = txtKartID.Text.Replace("\r", "").Replace("\n", "").Trim();

            // Kart ID'n tam 10 karaktere ulaştığı an kimseyi beklemeden yükleme başlar
            if (id.Length == 10)
            {
                BakiyeYukle(id);
            }
        }

        // --- 2. KORUMA: OKUYUCU EN SONDA KENDİ ENTER'INI FIRLATIRSA ÇALIŞIR ---
        private void txtKartID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Formda "bip" sesi çıkmasını engeller
                string id = txtKartID.Text.Replace("\r", "").Replace("\n", "").Trim();
                if (id.Length >= 4)
                {
                    BakiyeYukle(id);
                }
            }
        }

        // --- DESIGNER.CS DOSYASININ ÇÖKMESİNİ ÖNLEYEN BOŞ METOTLAR (DOKUNMA) ---
        private void txtMiktar_TextChanged(object sender, EventArgs e) { }
        private void btnOnayla_Click(object sender, EventArgs e) { }
    }
}