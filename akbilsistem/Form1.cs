using System;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Linq;

namespace akbilsistem
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        //  VERİ TABANI BAĞLANTI ADRESİ: Yerel SQL Server (LocalDB) üzerindeki veri tabanımızın yolu
        string baglantiAdresi = @"Server=(localdb)\MSSQLLocalDB;Database=AkbilSistemi;Trusted_Connection=True;";

        //  SES SENTEZLEYİCİ NESNESİ: Yetersiz bakiye durumunda sesli uyarı vermek için kullanılan asenkron nesne
        SpeechSynthesizer synth = new SpeechSynthesizer();

        public Form1()
        {
            InitializeComponent();
        }

        /// Ana turnike formu ilk açıldığında çalışan başlangıç fonksiyonu.
        private void Form1_Load(object sender, EventArgs e)
        {
            // Panel arka planını başlangıçta gri yapıyoruz
            pnlEkran.BackColor = Color.Gray;

            // Form tamamen görünür ve hazır olduğunda imleci (odağı) otomatik olarak RFID okuyucu kutusuna kilitler
            this.BeginInvoke(new Action(() => txtKartOkuyucu.Focus()));
        }

        /// RFID kart okuyucunun bağlı olduğu metin kutusunda klavyeden Enter tuşu (veya cihaz sinyali) tetiklendiğinde çalışan olay.
        private void txtKartOkuyucu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Kutudaki boşlukları temizleyerek okunan kart ID'sini alıyoruz
                string okunanID = txtKartOkuyucu.Text.Trim();

                // Kartı SQL kontrolüne ve ücret kesme işlemine gönderiyoruz
                KartIslemiYap(okunanID);

                // Bir sonraki yolcu için metin kutusunu temizleyip odağı tekrar buraya çekiyoruz
                txtKartOkuyucu.Clear();
                txtKartOkuyucu.Focus();
            }
        }

        /// Okutulan kartın veri tabanındaki kaydını kontrol eden, tarifeyi hesaplayan ve bakiyeyi düşen ana kontrol fonksiyonu.
        private void KartIslemiYap(string id)
        {
            // SQL bağlantısını güvenli kilit bloğu (using) ile açıyoruz, işlem bitince otomatik kapanır
            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                try
                {
                    baglanti.Open(); // Veri tabanı kapısını aç

                    // Kart ID'sine ait Kart Tipi ve Bakiye bilgilerini getiren sorgu
                    string sorgu = "SELECT KartTipi, Bakiye FROM Kartlar WHERE KartID = @id";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@id", id);

                    SqlDataReader dr = komut.ExecuteReader();

                    // Eğer kart veri tabanında kayıtlıysa
                    if (dr.Read())
                    {
                        string tip = dr["KartTipi"]?.ToString() ?? "";
                        decimal bakiye = Convert.ToDecimal(dr["Bakiye"]);
                        decimal ucret = 0;

                        // TARİFE FİYATLANDIRMASI: Kart tipine göre turnike geçiş ücretini belirliyoruz
                        if (tip == "Ögrenci") ucret = 20;
                        else if (tip == "Tam") ucret = 32;
                        else if (tip == "Yaşlı" || tip == "ŞehitGazi" || tip == "Şehit / Gazi") ucret = 0;

                        dr.Close(); // Güncelleme (UPDATE) sorgusu yapabilmek için mevcut okuyucuyu (Reader) kapatıyoruz

                        // YOLCUNUN PARASI YETERLİYSE (GEÇİŞ BAŞARILI SENARYOSU)
                        if (bakiye >= ucret)
                        {
                            // 1. Yeni bakiyeyi yerel değişken üzerinde hesapla
                            bakiye -= ucret;

                            // 2. Yeni bakiyeyi SQL veri tabanına kalıcı olarak kaydet
                            BakiyeGuncelle(id, bakiye);

                            // 3. FormMesaj kioskumuzu oluşturuyoruz
                            FormMesaj frm = new FormMesaj();

                            // Alt bilgi etiketine gelecek olan metni alt alta kırarak dikey düzende hazırlıyoruz
                            string bilgi = "KART TİPİ: " + tip.ToUpper() + "\nÜCRET: " + ucret.ToString("N2") + " TL\nKALAN BAKİYE: " + bakiye.ToString("N2") + " TL";

                            // Üst büyük başlık metnini belirliyoruz
                            string baslikMetni = "GEÇİŞ ONAYLANDI";

                            // Bilgileri yeşil arka plan rengiyle kioska fırlatıyoruz
                            frm.MesajSetEt(baslikMetni, Color.Green, bilgi);

                            // ShowDialog kullanarak ekran kapanana kadar arkadaki akışı askıya alıyoruz
                            frm.ShowDialog();
                        }
                        // YOLCUNUN PARASI YETERSİZSE (YETERSİZ BAKİYE SENARYOSU)
                        else
                        {
                            FormMesaj frm = new FormMesaj();

                            // Detayları aynı dikey düzende hazırlıyoruz
                            string bilgi = "KART TİPİ:" + tip.ToUpper() + "\nÜCRET: " + ucret.ToString("N2") + " TL\nKALAN BAKİYE: " + bakiye.ToString("N2") + " TL";

                            string baslikMetni = " YETERSİZ BAKİYE";

                            // Bilgileri kırmızı arka plan rengiyle kioska fırlatıyoruz
                            frm.MesajSetEt(baslikMetni, Color.Red, bilgi);

                            // Sistemdeki yüklü ses motorlarını tarayıp Türkçe dil desteğini (tr-TR) seçiyoruz
                            foreach (var voice in synth.GetInstalledVoices())
                            {
                                if (voice.VoiceInfo.Culture.Name.Contains("tr-TR"))
                                {
                                    synth.SelectVoice(voice.VoiceInfo.Name);
                                    break;
                                }
                            }

                            // Ekranda donma olmaması için önceki sesleri iptal edip asenkron olarak "Yetersiz Bakiye" uyarısını seslendiriyoruz
                            synth.SpeakAsyncCancelAll();
                            synth.SpeakAsync("YETERSİZ BAKİYE ");

                            // Kırmızı uyarı ekranını kilitli olarak açıyoruz
                            frm.ShowDialog();
                        }
                    }
                    // KART VERİ TABANINDA HİÇ KAYITLI DEĞİLSEYSE
                    else
                    {
                        // BOŞ VERİ SIZINTISI ENGELLEYİCİ:
                        // Eğer kart okuyucu kutusu o an boşsa veya gürültüden dolayı 4 karakterden az veri sızdıysa
                        // ekrana "Geçersiz Kart" uyarısı fırlatmadan bu fonksiyonu sessizce bitiriyoruz!
                        if (string.IsNullOrWhiteSpace(id) || id.Length < 4)
                        {
                            return;
                        }

                        // Kart sistemde tamamen yabancıysa koyu kırmızı arka planla uyarı formunu açıyoruz
                        FormMesaj frm = new FormMesaj();
                        frm.MesajSetEt("GEÇERSİZ KART", Color.DarkRed, "Lütfen kartınızı sisteme kaydettiriniz.");
                        frm.ShowDialog();
                    }
                }
                catch (Exception ex)
                {
                    // Herhangi bir bağlantı veya kod hatasında kriz yönetimi için hata mesajını basıyoruz
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Turnike geçişi sonrası güncellenen güncel bakiyeyi SQL veri tabanına yazan fonksiyon.
        /// </summary>
        private void BakiyeGuncelle(string id, decimal yeniBakiye)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiAdresi))
            {
                baglanti.Open();
                string updateSorgu = "UPDATE Kartlar SET Bakiye = @bakiye WHERE KartID = @id";
                SqlCommand upKomut = new SqlCommand(updateSorgu, baglanti);
                upKomut.Parameters.AddWithValue("@bakiye", yeniBakiye);
                upKomut.Parameters.AddWithValue("@id", id);
                upKomut.ExecuteNonQuery(); // Güncelleme sorgusunu SQL tarafında yürüt
            }
        }

        /// Bakiye yükleme ekranına geçiş butonunun tıklanma olayı.
        private void btnYukle_Click(object sender, EventArgs e)
        {
            // 1. KİLİT: Yeni form açıldığında arkadan RFID verisi sızıp çakışma yaratmasın diye tuş dinleme olayını söküyoruz
            txtKartOkuyucu.KeyDown -= txtKartOkuyucu_KeyDown;

            FormYukle yukleFormu = new FormYukle();
            yukleFormu.ShowDialog(); // Yükleme formunu ön planda kilitli olarak aç

            // 2. TEMİZLİK: Araya sızmış olabilecek tüm hayalet veya hatalı kart ID'lerini temizliyoruz
            txtKartOkuyucu.Clear();

            // 3. KİLİDİ AÇ: Form kapandığı için tuş dinleme olayını tekrar aktif hale getiriyoruz
            txtKartOkuyucu.KeyDown += txtKartOkuyucu_KeyDown;

            // İmleci tekrar kart okuma kutusuna konumlandırıyoruz
            txtKartOkuyucu.Focus();
        }

        /// Form açıldıktan kısa süre sonra arka planı şeffaflaştıran görsel zamanlayıcı (Timer) olayı.
        private void timer1_Tick(object sender, EventArgs e)
        {
            pnlEkran.BackColor = Color.Transparent; // Kampüs resmini netleştirir
            timer1.Stop(); // Görevini tamamladığı için zamanlayıcıyı durdurur
        }

        /// Ekranda duran canlı tarih ve saat bilgisini her saniye güncelleyen zamanlayıcı olayı.
        private void timerSaat_Tick(object sender, EventArgs e)
        {
            // Saati 24 saatlik zaman formatında günceller (Örn: 14:30:05)
            lblSaat.Text = DateTime.Now.ToString("HH:mm:ss");

            // Tarihi gün ismiyle birlikte detaylı metin olarak günceller (Örn: 25 Nisan 2026 Cumartesi)
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy dddd");
        }

        private void pnlEkran_Paint(object sender, PaintEventArgs e)
        {
            // Özel çizim alanı, boş bırakılmıştır
        }

        /// Alt şeritteki bilgilendirme yazısını SOLDAN SAĞA DOĞRU akıtan zamanlayıcı olayı.
        private void timerKayanYazi_Tick(object sender, EventArgs e)
        {
            // Yazıyı 3 er 3 er sola kaydırıyoz
            lblMesaj.Left-= 3;

            // Yazının en sağ ucu
            if (lblMesaj.Right < 0)
            {
                // Yazıyı tekrar sağdan başlat
                lblMesaj.Left =pnlAltCubuk.Width;
            }
        }

        /// Kart/Kişi Yönetim paneline geçiş sağlayan yönetim butonunun tıklanma olayı.
        private void button1_Click(object sender, EventArgs e)
        {
            // Kart okuyucunun araya veri sızdırmasını engellemek için olay dinleyicisini geçici olarak söküyoruz
            txtKartOkuyucu.KeyDown -= txtKartOkuyucu_KeyDown;

            FormKartYonetimi frm = new FormKartYonetimi();
            frm.ShowDialog(); // Yönetim formunu ön planda aç

            // Form kapandıktan sonra temizlik yapıp kilitleri geri açıyoruz
            txtKartOkuyucu.Clear();
            txtKartOkuyucu.KeyDown += txtKartOkuyucu_KeyDown;
            txtKartOkuyucu.Focus();
        }

        //  MİDAS TARZI FLAT HOVER EFEKTLERİ (FARE HAREKETLERİNE GÖRE RENK DEĞİŞİMİ)
        private void button1_MouseEnter(object sender, EventArgs e)
        {
            // Fare butonun üzerine geldiğinde altındaki etiketin rengini Gold (Altın Sarısı) yapıp parlatır
            lblKartEkleSil.ForeColor = Color.Gold;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            // Fare butonun üzerinden çekildiğinde etiketi eski asil beyaz rengine geri döndürür
            lblKartEkleSil.ForeColor = Color.White;
        }

        private void btnYukle_MouseEnter(object sender, EventArgs e)
        {
            // Fare bakiye yükleme alanına yaklaştığında yazıyı Gold rengine boyayarak parlatır
            lblBakiyeYukle.ForeColor = Color.Gold;
        }

        private void btnYukle_MouseLeave(object sender, EventArgs e)
        {
            // Fare çekildiğinde yazıyı tekrar stabil beyaz rengine geri çeker
            lblBakiyeYukle.ForeColor = Color.White;
        }
    }
}