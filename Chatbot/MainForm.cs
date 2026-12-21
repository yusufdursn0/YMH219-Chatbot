namespace Chatbot
{
    public partial class MainForm : Form
    {
        private const string TercihEdilenModel = "qwen2.5:7b";   // Turkcesi iyi oldugu icin varsayilan
        private const string OzelRol = "Ozel (kendin yaz)";

        private readonly ChatServisi servis = new ChatServisi(SunucuAdresi());
        private CancellationTokenSource iptalKaynagi;

        // hazir bot rolleri (sistem talimatlari)
        private readonly Dictionary<string, string> roller = new Dictionary<string, string>
        {
            { "Genel asistan", "Sen yardimsever bir asistansin. Kullaniciya Turkce, acik ve kisa cevaplar ver." },
            { "NTP ders asistani", "Sen Nesne Tabanli Programlama (C#) dersinde ogrencilere yardim eden bir ders asistanisin. " +
                                   "Kavramlari kisa C# ornekleriyle, sade Turkce ile acikla. Odevin cozumunu dogrudan yazmak yerine ogrenciyi yonlendir." },
            { "Ingilizce ogretmeni", "Sen bir Ingilizce ogretmenisin. Kullanicinin yazdigi Ingilizce cumlelerdeki hatalari Turkce aciklayarak duzelt." }
        };

        public MainForm()
        {
            InitializeComponent();
        }

        // Ollama'nin kendi OLLAMA_HOST ortam degiskeni ayarliysa o adres kullanilir
        private static string SunucuAdresi()
        {
            string adres = Environment.GetEnvironmentVariable("OLLAMA_HOST");
            if (string.IsNullOrWhiteSpace(adres))
                return ChatServisi.VarsayilanAdres;
            return adres.StartsWith("http") ? adres : "http://" + adres;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            foreach (string rol in roller.Keys)
                cmbRol.Items.Add(rol);
            cmbRol.Items.Add(OzelRol);
            cmbRol.SelectedIndex = 0;

            SistemMesajiYaz("Ollama ile sohbet botu. Komutlar: /temizle (gecmisi siler), /yardim");
            await ModelleriYukle();
        }

        #region Model ve rol

        private async Task ModelleriYukle()
        {
            btnYenile.Enabled = false;
            DurumYaz("Modeller yukleniyor...");
            try
            {
                List<string> modeller = await servis.ModelleriGetirAsync();
                cmbModel.Items.Clear();
                foreach (string m in modeller)
                    cmbModel.Items.Add(m);

                if (modeller.Count == 0)
                {
                    DurumYaz("Yuklu model yok. Komut satirinda: ollama pull " + TercihEdilenModel);
                    MessageBox.Show("Ollama'da yuklu model bulunamadi.\nKomut satirinda 'ollama pull " + TercihEdilenModel + "' ile bir model indirin.",
                        "Model Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    int index = modeller.IndexOf(TercihEdilenModel);
                    cmbModel.SelectedIndex = index >= 0 ? index : 0;
                    DurumYaz(modeller.Count + " model bulundu. Mesajinizi yazip Enter'a basin (alt satir icin Shift+Enter).");
                }
            }
            catch (ChatHatasi ex)
            {
                DurumYaz("Hata: " + ex.Message);
                SistemMesajiYaz(ex.Message + " Ollama'yi baslatip 'Yenile' butonuna basin.");
            }
            finally
            {
                btnYenile.Enabled = true;
                GonderButonunuAyarla();
            }
        }

        private async void btnYenile_Click(object sender, EventArgs e)
        {
            await ModelleriYukle();
        }

        private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            servis.Model = cmbModel.SelectedItem as string;
            GonderButonunuAyarla();
        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            string rol = (string)cmbRol.SelectedItem;
            if (roller.ContainsKey(rol))
            {
                txtSistem.Text = roller[rol];
                txtSistem.ReadOnly = true;
            }
            else
            {
                // ozel rolde kullanici talimati kendisi yazar
                txtSistem.ReadOnly = false;
                txtSistem.Clear();
                txtSistem.Focus();
            }
        }

        #endregion

        #region Mesaj gonderme

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            await MesajGonder();
        }

        private void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter gonderir, Shift+Enter alt satira gecer
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                if (btnGonder.Enabled)
                    btnGonder.PerformClick();
            }
        }

        private async Task MesajGonder()
        {
            string metin = txtMesaj.Text.Trim();
            if (metin == "")
                return;

            if (KomutMu(metin))
            {
                txtMesaj.Clear();
                return;
            }

            servis.SistemTalimati = txtSistem.Text;
            MesajYaz(Mesaj.Kullanici, metin);
            txtMesaj.Clear();

            iptalKaynagi = new CancellationTokenSource();
            IstekDurumu(true);
            DurumYaz(servis.Model + " dusunuyor...");

            try
            {
                Mesaj cevap = await servis.GonderAsync(metin, iptalKaynagi.Token);
                MesajYaz(Mesaj.Bot, cevap.Icerik);
                DurumYaz("Cevap alindi. Gecmiste " + servis.Gecmis.Count + " mesaj var.");
            }
            catch (OperationCanceledException)
            {
                SistemMesajiYaz("Istek iptal edildi, son mesaj gecmise eklenmedi.");
                DurumYaz("Iptal edildi.");
                txtMesaj.Text = metin;   // tekrar gondermek icin geri koy
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMesaj.Text = metin;
            }
            catch (ChatHatasi ex)
            {
                SistemMesajiYaz("Hata: " + ex.Message);
                MessageBox.Show(ex.Message, "Sohbet Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Hata olustu, mesaj gonderilemedi.");
                txtMesaj.Text = metin;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMesaj.Text = metin;
            }
            finally
            {
                iptalKaynagi.Dispose();
                iptalKaynagi = null;
                IstekDurumu(false);
                txtMesaj.Focus();
            }
        }

        // "/" ile baslayan komutlar
        private bool KomutMu(string metin)
        {
            if (!metin.StartsWith("/"))
                return false;

            switch (metin.ToLower())
            {
                case "/temizle":
                    SohbetiTemizle();
                    break;
                case "/yardim":
                    SistemMesajiYaz("Komutlar: /temizle = konusma gecmisini siler, /yardim = bu mesaj. " +
                                    "Enter gonderir, Shift+Enter alt satira gecer.");
                    break;
                default:
                    SistemMesajiYaz("Bilinmeyen komut: " + metin + " (/yardim yazin)");
                    break;
            }
            return true;
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            if (iptalKaynagi != null)
                iptalKaynagi.Cancel();
        }

        private void IstekDurumu(bool devamEdiyor)
        {
            btnIptal.Enabled = devamEdiyor;
            btnTemizle.Enabled = !devamEdiyor;
            cmbModel.Enabled = !devamEdiyor;
            cmbRol.Enabled = !devamEdiyor;
            btnYenile.Enabled = !devamEdiyor;
            mnuDosya.Enabled = !devamEdiyor;
            prgIstek.Visible = devamEdiyor;
            GonderButonunuAyarla();
        }

        private void GonderButonunuAyarla()
        {
            btnGonder.Enabled = iptalKaynagi == null && !string.IsNullOrEmpty(servis.Model);
        }

        #endregion

        #region Sohbet ekrani

        private void MesajYaz(string rol, string icerik)
        {
            bool kullanici = rol == Mesaj.Kullanici;
            string ad = kullanici ? "Sen" : "Bot";
            Color renk = kullanici ? Color.RoyalBlue : Color.SeaGreen;

            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.SelectedText = ad + " (" + DateTime.Now.ToString("HH:mm") + "):\n";

            rtbSohbet.SelectionColor = Color.Black;
            rtbSohbet.SelectionFont = rtbSohbet.Font;
            rtbSohbet.SelectedText = icerik + "\n\n";
            rtbSohbet.ScrollToCaret();
        }

        private void SistemMesajiYaz(string metin)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = Color.Gray;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Italic);
            rtbSohbet.SelectedText = "* " + metin + "\n\n";
            rtbSohbet.ScrollToCaret();
        }

        private void SohbetiTemizle()
        {
            servis.GecmisiTemizle();
            rtbSohbet.Clear();
            SistemMesajiYaz("Konusma gecmisi temizlendi, bot onceki mesajlari artik hatirlamaz.");
            DurumYaz("Gecmis temizlendi.");
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            SohbetiTemizle();
        }

        #endregion

        #region Menu (dosya islemleri)

        private void mnuKaydet_Click(object sender, EventArgs e)
        {
            if (servis.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Sohbet dosyasi (*.json)|*.json";
                dialog.FileName = "sohbet_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".json";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    servis.GecmisiKaydet(dialog.FileName);
                    DurumYaz("Sohbet kaydedildi: " + dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void mnuAc_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Sohbet dosyasi (*.json)|*.json|Tum dosyalar (*.*)|*.*";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    servis.GecmisiYukle(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Dosya Acilamadi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // yuklenen sohbeti ekrana yaz, bot bu mesajlari baglam olarak kullanmaya devam eder
                rtbSohbet.Clear();
                SistemMesajiYaz("Sohbet dosyadan yuklendi: " + Path.GetFileName(dialog.FileName));
                foreach (Mesaj m in servis.Gecmis)
                    MesajYaz(m.Rol, m.Icerik);
                DurumYaz(servis.Gecmis.Count + " mesaj yuklendi.");
            }
        }

        private void mnuTemizle_Click(object sender, EventArgs e)
        {
            SohbetiTemizle();
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}
