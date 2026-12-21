using System.Net.Http.Json;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chatbot
{
    /// <summary>
    /// Bilgisayarda calisan Ollama sunucusu ile konusan sohbet servisi.
    /// Konusma gecmisini tutar ve her istekte modele gonderir, boylece bot onceki mesajlari hatirlar.
    /// </summary>
    public class ChatServisi
    {
        public const string VarsayilanAdres = "http://localhost:11434";
        public const int MaksimumGecmis = 20;   // modele en fazla son 20 mesaj gonderilir

        private readonly HttpClient istemci;
        private readonly List<Mesaj> gecmis = new List<Mesaj>();

        public string Model { get; set; }
        public string SistemTalimati { get; set; }

        public IReadOnlyList<Mesaj> Gecmis
        {
            get { return gecmis; }
        }

        public ChatServisi(string adres)
        {
            istemci = new HttpClient
            {
                BaseAddress = new Uri(adres),
                // model ilk kez yuklenirken cevap gec gelebiliyor
                Timeout = TimeSpan.FromMinutes(3)
            };
        }

        #region Ollama'ya gonderilen / gelen JSON siniflari

        private class OllamaMesaj
        {
            [JsonPropertyName("role")]
            public string Role { get; set; }

            [JsonPropertyName("content")]
            public string Content { get; set; }
        }

        private class OllamaIstek
        {
            [JsonPropertyName("model")]
            public string Model { get; set; }

            [JsonPropertyName("messages")]
            public List<OllamaMesaj> Messages { get; set; }

            [JsonPropertyName("stream")]
            public bool Stream { get; set; }
        }

        private class OllamaCevap
        {
            [JsonPropertyName("message")]
            public OllamaMesaj Message { get; set; }

            [JsonPropertyName("error")]
            public string Error { get; set; }
        }

        private class ModelListesi
        {
            [JsonPropertyName("models")]
            public List<ModelBilgisi> Models { get; set; }
        }

        private class ModelBilgisi
        {
            [JsonPropertyName("name")]
            public string Name { get; set; }
        }

        #endregion

        /// <summary>
        /// Kullanicinin mesajini gecmisle birlikte modele gonderir, botun cevabini dondurur.
        /// </summary>
        public async Task<Mesaj> GonderAsync(string metin, CancellationToken iptal)
        {
            metin = (metin ?? "").Trim();
            if (metin == "")
                throw new ArgumentException("Bos mesaj gonderilemez.");
            if (string.IsNullOrEmpty(Model))
                throw new ArgumentException("Once bir model secilmelidir.");

            Mesaj kullaniciMesaji = new Mesaj(Mesaj.Kullanici, metin);
            gecmis.Add(kullaniciMesaji);

            try
            {
                OllamaIstek istek = new OllamaIstek
                {
                    Model = Model,
                    Messages = IstekMesajlariniHazirla(),
                    Stream = false   // cevabi parca parca degil tek seferde al
                };

                OllamaCevap cevap = await PostAsync(istek, iptal);
                Mesaj botMesaji = new Mesaj(Mesaj.Bot, cevap.Message.Content.Trim());
                gecmis.Add(botMesaji);
                return botMesaji;
            }
            catch
            {
                // cevap alinamadiysa kullanicinin mesajini gecmisten cikar, gecmis tutarli kalsin
                gecmis.Remove(kullaniciMesaji);
                throw;
            }
        }

        // sistem talimati + son MaksimumGecmis mesaj
        private List<OllamaMesaj> IstekMesajlariniHazirla()
        {
            List<OllamaMesaj> liste = new List<OllamaMesaj>();

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                liste.Add(new OllamaMesaj { Role = "system", Content = SistemTalimati });

            foreach (Mesaj m in gecmis.Skip(Math.Max(0, gecmis.Count - MaksimumGecmis)))
                liste.Add(new OllamaMesaj { Role = m.Rol, Content = m.Icerik });

            return liste;
        }

        private async Task<OllamaCevap> PostAsync(OllamaIstek istek, CancellationToken iptal)
        {
            string json;
            try
            {
                using (HttpResponseMessage yanit = await istemci.PostAsJsonAsync("/api/chat", istek, iptal))
                {
                    json = await yanit.Content.ReadAsStringAsync(iptal);

                    if (!yanit.IsSuccessStatusCode)
                    {
                        // Ollama hata durumunda {"error":"..."} donduruyor
                        string detay = HataMesajiniOku(json);
                        if ((int)yanit.StatusCode == 404)
                            throw new ChatHatasi("Model bulunamadi: " + Model + "\nKomut satirinda 'ollama pull " + Model + "' ile indirin.");
                        throw new ChatHatasi("Sunucu hata dondu (" + (int)yanit.StatusCode + "): " + detay);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi("Ollama sunucusuna baglanilamadi (" + istemci.BaseAddress + ").\n" +
                                     "Ollama'nin kurulu ve calisir durumda oldugunu kontrol edin.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                throw new ChatHatasi("Model zamaninda cevap vermedi (zaman asimi).", ex);
            }

            OllamaCevap cevap;
            try
            {
                cevap = JsonSerializer.Deserialize<OllamaCevap>(json);
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi("Sunucudan gelen cevap okunamadi.", ex);
            }

            if (cevap == null || cevap.Message == null || string.IsNullOrWhiteSpace(cevap.Message.Content))
                throw new ChatHatasi("Model bos bir cevap dondurdu.");

            return cevap;
        }

        private static string HataMesajiniOku(string json)
        {
            try
            {
                OllamaCevap c = JsonSerializer.Deserialize<OllamaCevap>(json);
                if (c != null && !string.IsNullOrEmpty(c.Error))
                    return c.Error;
            }
            catch (JsonException)
            {
            }
            return json;
        }

        /// <summary>
        /// Bilgisayarda yuklu olan modellerin listesini getirir (GET /api/tags).
        /// </summary>
        public async Task<List<string>> ModelleriGetirAsync()
        {
            try
            {
                ModelListesi liste = await istemci.GetFromJsonAsync<ModelListesi>("/api/tags");
                if (liste == null || liste.Models == null)
                    return new List<string>();
                return liste.Models.Select(m => m.Name).OrderBy(m => m).ToList();
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi("Ollama sunucusuna baglanilamadi (" + istemci.BaseAddress + ").", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new ChatHatasi("Ollama sunucusu cevap vermedi.", ex);
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi("Model listesi okunamadi.", ex);
            }
        }

        public void GecmisiTemizle()
        {
            gecmis.Clear();
        }

        #region Dosya islemleri

        private static readonly JsonSerializerOptions dosyaAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Turkce karakterler oldugu gibi yazilsin
        };

        public void GecmisiKaydet(string yol)
        {
            string json = JsonSerializer.Serialize(gecmis, dosyaAyarlari);
            File.WriteAllText(yol, json, Encoding.UTF8);
        }

        public void GecmisiYukle(string yol)
        {
            List<Mesaj> okunan;
            try
            {
                okunan = JsonSerializer.Deserialize<List<Mesaj>>(File.ReadAllText(yol, Encoding.UTF8));
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi("Secilen dosya gecerli bir sohbet dosyasi degil.", ex);
            }

            if (okunan == null || okunan.Any(m => m == null || (m.Rol != Mesaj.Kullanici && m.Rol != Mesaj.Bot) || m.Icerik == null))
                throw new ChatHatasi("Secilen dosya gecerli bir sohbet dosyasi degil.");

            gecmis.Clear();
            gecmis.AddRange(okunan);
        }

        #endregion
    }
}
