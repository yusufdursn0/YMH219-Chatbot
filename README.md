# YMH219 - LLM ile Sohbet Botu (Chatbot)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.
Bilgisayarda yerel olarak çalışan **Ollama** üzerinden bir büyük dil modeline (LLM) bağlanıp kullanıcıyla sohbet eden Windows Forms uygulamasıdır.
Konuşma geçmişi bir `List<Mesaj>` içinde tutulur ve her istekte modele gönderilir; böylece bot önceki mesajların bağlamını hatırlar.
Sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir.

## Kullanılan Teknolojiler

- C# / .NET 10 (net10.0-windows), Windows Forms
- `HttpClient` ile POST isteği (`PostAsJsonAsync`) ve GET isteği (`GetFromJsonAsync`)
- `async/await`, `CancellationTokenSource`: arayüzü dondurmadan istek ve iptal
- `System.Text.Json`: istek gövdesini hazırlama, cevabı çözümleme, sohbeti dosyaya kaydetme
- Harici NuGet paketi kullanılmamıştır.

### Model tercihi: Ollama (yerel, ücretsiz)

Bulut API yerine **Ollama** tercih edildi: ücretsizdir, internet gerektirmez ve **API anahtarı gerekmediği için repoda gizli bilgi yoktur**.
Varsayılan model **`qwen2.5:7b`** (Türkçe cevapları iyi olduğu için). Bilgisayarda yüklü diğer modeller de listeden seçilebilir.

Kullanılan Ollama uç noktaları:

| İstek | Adres | Görevi |
|-------|-------|--------|
| `POST` | `http://localhost:11434/api/chat` | Mesaj geçmişini gönderip cevap alma |
| `GET` | `http://localhost:11434/api/tags` | Yüklü modelleri listeleme |

Gönderilen istek gövdesi örneği:

```json
{
  "model": "qwen2.5:7b",
  "stream": false,
  "messages": [
    { "role": "system", "content": "Sen yardimsever bir asistansin..." },
    { "role": "user", "content": "Merhaba, benim adım Yusuf. Kapsülleme nedir?" },
    { "role": "assistant", "content": "Merhaba Yusuf, kapsülleme ..." },
    { "role": "user", "content": "Benim adım neydi?" }
  ]
}
```

Denediğim ortam: Ollama 0.40, `qwen2.5:7b`, NVIDIA RTX 4050 Laptop GPU. Modelin ilk yüklenmesi ~15-25 saniye, sonraki cevaplar birkaç saniye sürdü.

## Kurulum ve Çalıştırma

1. [Ollama](https://ollama.com/download)'yı kurun ve modeli indirin:
   ```
   ollama pull qwen2.5:7b
   ```
2. Ollama'nın çalıştığından emin olun (kurulumdan sonra arka planda çalışır; çalışmıyorsa `ollama serve`).
3. Depoyu klonlayın: `git clone https://github.com/yusufdursn0/YMH219-Chatbot.git`
4. `YMH219-Chatbot.sln` dosyasını Visual Studio ile açıp `F5` ile çalıştırın.

Komut satırından: `dotnet run --project Chatbot`

Ollama farklı bir adreste çalışıyorsa Ollama'nın kendi `OLLAMA_HOST` ortam değişkeni ayarlanabilir (ör. `OLLAMA_HOST=http://192.168.1.10:11434`).

## Temel Özellikler

- Mesaj yazıp **Gönder** veya `Enter` ile gönderme (`Shift+Enter` alt satır); cevap sohbet ekranında renkli ve saatli gösterilir.
- **Konuşma geçmişi (bağlam):** önceki mesajlar her istekte modele gönderilir. Çok uzamaması için son 20 mesaj gönderilir.
- İstek sürerken arayüz donmaz; durum çubuğunda ilerleme göstergesi çıkar, **İptal** ile istek iptal edilebilir.
- **Model seçme:** Ollama'da yüklü modeller listelenir, **Yenile** ile tekrar okunur.
- **Bot rolü / sistem talimatı:** Genel asistan, NTP ders asistanı, İngilizce öğretmeni veya kullanıcının kendi yazdığı talimat.
- **Geçmişi temizleme:** `/temizle` komutu, **Sohbeti Temizle** butonu veya menüden. `/yardim` komutu kullanılabilir komutları gösterir.
- **Sohbeti dosyaya kaydetme / dosyadan açma** (JSON, `Ctrl+S` / `Ctrl+O`). Açılan sohbet bağlam olarak kullanılmaya devam eder.

### Hata yönetimi

| Durum | Davranış |
|-------|----------|
| Ollama çalışmıyor / ulaşılamıyor | Sohbet ekranında ve durum çubuğunda açıklayıcı mesaj, Gönder pasif; mesaj gönderilirken olursa hata kutusu. Uygulama kapanmaz |
| Seçilen model yüklü değil (404) | `ollama pull <model>` ile indirilmesi gerektiği söylenir |
| Model 3 dakikada cevap vermedi | Zaman aşımı mesajı |
| Bozuk / boş cevap | "Sunucudan gelen cevap okunamadı" mesajı |
| Cevap alınamadı veya iptal edildi | Kullanıcının mesajı geçmişten çıkarılır ve yazı kutusuna geri konur |
| Geçersiz sohbet dosyası açıldı | Hata mesajı, mevcut sohbet korunur |

Servis hataları `ChatHatasi` adlı özel exception sınıfıyla forma iletilir.

## Sınıf Yapısı

| Sınıf | Görevi |
|-------|--------|
| `ChatServisi` | Ollama'ya istek atma, konuşma geçmişini tutma, model listesi, sistem talimatı, sohbeti kaydetme/yükleme |
| `Mesaj` | Tek bir mesaj: rol (user/assistant), içerik, tarih |
| `ChatHatasi` | Kullanıcıya gösterilecek bağlantı/servis hataları |
| `MainForm` | Arayüz, komutlar, menü ve buton olayları |

## Ekran Görüntüleri

**Sohbet: bot önceki mesajdaki adı ve konuyu hatırlıyor (bağlam)**

![Sohbet](screenshots/sohbet.png)

**Ollama'ya ulaşılamadığında**

![Bağlantı hatası](screenshots/baglanti-hatasi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Ollama'nın kurulu ve modelin indirilmiş olması gerekir (`qwen2.5:7b` yaklaşık 4.7 GB).
- Cevap tek seferde gelir (`stream: false`); uzun cevaplarda yazı parça parça akmaz, cevap bitince görünür.
- Küçük yerel modeller bazen yanlış veya eksik bilgi verebilir; cevaplar kontrol edilmeden kullanılmamalıdır.
- Bağlam için yalnızca son 20 mesaj gönderilir; daha eski mesajları bot hatırlamaz.
- Uygulama eğitsel amaçla hazırlanmıştır.

## Öğrenci

- **Ad Soyad:** Yusuf Dursun
- **Öğrenci No:** 230541104
