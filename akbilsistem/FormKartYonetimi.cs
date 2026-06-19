using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace akbilsistem
{
    public partial class FormKartYonetimi : System.Windows.Forms.Form
    {
        //  VERİ TABANI BAĞLANTI ADRESİ (SQL Server Yerel Veri Tabanı Yolu)
        private string baglantiAdresi = @"Server=(localdb)\MSSQLLocalDB;Database=AkbilSistemi;Trusted_Connection=True;";

        //  PANELİN ÇALIŞMA MODU BAYRAĞI (True: Kart Ekleme Modu aktif | False: Kart Silme Modu aktif)
        private bool eklemeModuAktif = true;

        public FormKartYonetimi()
        {
            InitializeComponent();
        }

        
        /// Yönetim ekranı ilk açıldığında (yüklendiğinde) çalışan başlangıç fonksiyon
        private void FormKartYonetimi_Load(object sender, EventArgs e)
        {
            //  ComboBox (Açılır Kutu) elemanlarını gelebilecek yinelenmiş verileri engellemek için önce temizliyoruz
            cmbKartTipi.Items.Clear();

            //  Sistemde geçerli olan yolcu kartı tiplerini listeye ekliyoruz
            cmbKartTipi.Items.Add("Tam");
            cmbKartTipi.Items.Add("Ögrenci");
            cmbKartTipi.Items.Add("Yaşlı");
            cmbKartTipi.Items.Add("Şehit / Gazi");

            //  Varsayılan olarak listenin ilk sırasındaki "Tam" kart seçeneğini aktif yapıyoruz
            cmbKartTipi.SelectedIndex = 0;

            //  İmleci (odağı) doğrudan RFID kart okuma kutusuna konumlandırıyoruz
            OdağıTopla();
        }

        
        /// RFID kart okuyucunun veri sızdırmasını veya odağı kaybetmesini önleyen koruma fonksiyonu.
        private void OdağıTopla()
        {
            // Kart okuma kutusunu temizle ve klavye/cihaz odağını zorla bu kutuya çivile
            txtKartID.Clear();
            this.ActiveControl = txtKartID;
            txtKartID.Focus();
        }

        /// Panel arayüzünü tek bir butonla "Kart Ekleme" ve "Kart Silme" modları arasında geçiren fonksiyon.
        private void btnSilModu_Click(object sender, EventArgs e)
        {
            // Mevcut modun tersini alıyoruz (True ise False, False ise True olur)
            eklemeModuAktif = !eklemeModuAktif;

            if (eklemeModuAktif)
            {
                //  KART EKLEME TASARIMI: Arayüz elemanlarını ekleme moduna göre görünür ve aktif 
                btnSilModu.Text = "MOD: KART EKLEME";
                btnSilModu.BackColor = Color.FromArgb(30, 50, 90); // Güvenli mavi tonu
                lblYonetimBaslik.Text = "KART EKLEME PANELİ";

                label1.Visible = true;              // Başlangıç bakiye yazısı görünür
                txtBaslangicBakiye.Visible = true;   // Bakiye kutusu görünür
                lblKartTipi.Visible = true;         // Kart tipi yazısı görünür
                cmbKartTipi.Visible = true;         // Kart tipi seçimi görünür
                label3.Visible = false;             // Silme uyarısını gizle

                cmbKartTipi.Enabled = true;         // Seçimleri kilitli olmaktan çıkar
                txtBaslangicBakiye.Enabled = true;
            }
            else
            {
                //  KART SİLME TASARIMI: Yanlışlıkla bakiye eklenmesini önlemek için bakiye ve tip kutularını gizleriz
                btnSilModu.Text = "MOD: KART SİLME";
                btnSilModu.BackColor = Color.DarkRed; // Dikkat çekici koyu kırmızı
                lblYonetimBaslik.Text = "KART SİLME PANELİ";

                label1.Visible = false;             // Bakiye alanlarını gizle
                txtBaslangicBakiye.Visible = false;
                lblKartTipi.Visible = false;        // Kart tipi alanlarını gizle
                cmbKartTipi.Visible = false;
                label2.Visible = false;
                label3.Visible = true;              // "Kartı okutursanız silinecektir" uyarısını göster

                cmbKartTipi.Enabled = false;        // Yanlış seçimi önlemek için kontrolleri kilitle
                txtBaslangicBakiye.Enabled = false;
            }

            // Mod değişiminden sonra cihazın odağını tekrar kart okuma kutusuna çekiyoruz
            OdağıTopla();
        }

        /// Kart ID'si okunduğu an aktif moda göre SQL üzerinde Ekleme veya Silme yapan ana merkez fonksiyon.
        private void KartIslemiYap(string id)
        {
            //  Güvenli bağlantı bloğu (Bağlantı işlemi bitince SQL otomatik kapanır ve RAM'den temizlenir)
            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open(); // SQL Kapısını açıyoruz

                    // 🟩 SAKLI MOD 1: KART EKLEME İŞLEMLERİ
                    if (eklemeModuAktif)
                    {
                        //  MÜKERRER KAYIT KONTROLÜ: Aynı kartın SQL veri tabanına iki kez yazılmasını engelliyoruz
                        string kontrolSorgu = "SELECT COUNT(*) FROM Kartlar WHERE TRIM(KartID) = @id";
                        using (SqlCommand kntKomut = new SqlCommand(kontrolSorgu, baglanti))
                        {
                            kntKomut.Parameters.AddWithValue("@id", id);
                            if ((int)kntKomut.ExecuteScalar() > 0)
                            {
                                MessageBox.Show("Bu kart zaten sisteme kayıtlı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                OdağıTopla();
                                return; // Aynı kart varsa işlemi burada kes, aşağıya inme
                            }
                        }

                        // Arayüzden seçilen ve girilen değerleri yerel değişkenlere topluyoruz
                        string kartTipi = cmbKartTipi.SelectedItem?.ToString() ?? "Tam";
                        decimal.TryParse(txtBaslangicBakiye.Text, out decimal bakiye);

                        //  0 TL PROBLEMİNİ ÇÖZEN VAKIF VE KALE KAPISI VALİDASYONU:
                        // Eğer seçilen kart "Şehit / Gazi" (indeks 3) DEĞİLSE, bakiye denetimleri başlar (Çünkü Şehit/Gazi kartı 0 TL kalabilir)
                        if (cmbKartTipi.SelectedIndex != 3)
                        {
                            if (bakiye <= 0)
                            {
                                // Eğer kart tipi Öğrenci ise (indeks 1) ve bakiye girilmediyse, turnike sistemimiz otomatik olarak 20 TL hediye tanımlar
                                if (cmbKartTipi.SelectedIndex == 1)
                                {
                                    bakiye = 20;
                                    txtBaslangicBakiye.Text = "20"; // Kullanıcı da görsün diye ekrandaki kutuyu güncelliyoruz
                                }
                                else
                                {
                                    // Öğrenci dışındaki türlerde (Tam, Yaşlı vb.) bakiye girilmediyse veya 0 girildiyse işlemi durduruyoruz
                                    MessageBox.Show($"{kartTipi} kartı için geçerli bir başlangıç bakiyesi girmelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    txtBaslangicBakiye.Focus();
                                    return; // Hatalı girişte işlemi burada kes
                                }
                            }
                        }

                        //  SQL'E GÜVENLİ EKLEME: Parametrik yapı kullanarak SQL Injection siber saldırılarını önlüyoruz
                        string ekleSorgu = "INSERT INTO Kartlar (KartID, KartTipi, Bakiye) VALUES (@id, @tip, @bakiye)";
                        using (SqlCommand ekleKomut = new SqlCommand(ekleSorgu, baglanti))
                        {
                            ekleKomut.Parameters.AddWithValue("@id", id);
                            ekleKomut.Parameters.AddWithValue("@tip", kartTipi);
                            ekleKomut.Parameters.AddWithValue("@bakiye", bakiye);
                            ekleKomut.ExecuteNonQuery(); // Sorguyu SQL'de yürütüyoruz
                        }

                        // Arayüzdeki bilgilendirme etiketini yeşil renkle başarılı olarak güncelliyoruz
                        lblDurum.Text = $"[{id}] Kartı ({kartTipi} - {bakiye} TL) Başarıyla Eklendi!";
                        lblDurum.ForeColor = Color.LimeGreen;
                        lblDurum.Visible = true;
                    }
                    //  SAKLI MOD 2: KART SİLME İŞLEMLERİ
                    else
                    {
                        //  KART VARLIK KONTROLÜ: Olmayan bir kartı silmeye çalışıp SQL hatası almayı önlüyoruz
                        string kontrolSorgu = "SELECT COUNT(*) FROM Kartlar WHERE TRIM(KartID) = @id";
                        using (SqlCommand kntKomut = new SqlCommand(kontrolSorgu, baglanti))
                        {
                            kntKomut.Parameters.AddWithValue("@id", id);
                            if ((int)kntKomut.ExecuteScalar() == 0)
                            {
                                MessageBox.Show("Silinmek istenen kart SQL'de bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                OdağıTopla();
                                return; // Kart yoksa işlemi burada kes
                            }
                        }

                        // SQL'DEN KART SİLME: ID'si eşleşen kartı veri tabanından kalıcı olarak kaldırıyoruz
                        string silSorgu = "DELETE FROM Kartlar WHERE TRIM(KartID) = @id";
                        using (SqlCommand silKomut = new SqlCommand(silSorgu, baglanti))
                        {
                            silKomut.Parameters.AddWithValue("@id", id);
                            silKomut.ExecuteNonQuery(); // Silme işlemini tamamla
                        }

                        // Arayüzdeki bilgilendirme etiketini kırmızı renkle güncelliyoruz
                        lblDurum.Text = $"[{id}] Kartı Sistemden SİLİNDİ!";
                        lblDurum.ForeColor = Color.Red;
                        lblDurum.Visible = true;
                    }

                    // Formun grafiksel olarak kendini tazelemesini sağlıyoruz ve odağı temizliyoruz
                    this.Refresh();
                    OdağıTopla();
                }
                catch (Exception ex)
                {
                    // Bağlantı kopması veya SQL kısıtlamalarında çalışacak kriz yönetim merkezi
                    MessageBox.Show("Veri tabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    OdağıTopla();
                }
            }
        }

        /// RFID Cihazı kartı okuduğunda (10 karaktere ulaştığı an) butona basmaya gerek kalmadan işlemi tetikler.
        private void txtKartID_TextChanged(object sender, EventArgs e)
        {
            // Görünmeyen Enter karakterlerini (\r, \n) temizliyoruz ve boşlukları kırpıyoruz
            string id = txtKartID.Text.Replace("\r", "").Replace("\n", "").Trim();

            // Standart RFID kart ID'leri 10 karakterden oluştuğu için tam 10 olduğunda otomatik işleme gönderiyoruz
            if (id.Length == 10)
            {
                KartIslemiYap(id);
            }
        }

        /// Cihazdan gelen Enter sinyalini veya manuel klavye girişlerini yakalayan tetikleyici fonksiyon.
        private void txtKartID_KeyDown(object sender, KeyEventArgs e)
        {
            // Eğer basılan tuş Enter ise turnike akışını başlatıyoruz
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Windows'un o sinir bozucu "bip" sesini susturuyoruz

                string id = txtKartID.Text.Replace("\r", "").Replace("\n", "").Trim();

                // Kısa veya hatalı okumalarda güvenlik sınırı (En az 4 karakter olmalı)
                if (id.Length >= 4)
                {
                    KartIslemiYap(id);
                }
            }
        }

        /// Yönetim paneli kapatılırken hayalet verilerin sızmasını önleyen son temizlik kapısı.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            txtKartID.Clear(); // Kapatılırken kutunun içini tamamen boşaltıyoruz
        }

        /// ComboBox üzerinde kart tipi değiştirildiğinde odağın kaybolmasını önleyen olay.
        private void cmbKartTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            OdağıTopla(); // İmleci hemen yine kart okuma kutusuna geri kilitliyoruz
        }

        /// Başlangıç bakiyesi girilip Enter'a basıldığında odağı koruyan olay.
        private void txtBaslangicBakiye_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // "Bip" sesini kapat
                OdağıTopla();              // İmleci ana karta geri gönder
            }
        }
    }
}