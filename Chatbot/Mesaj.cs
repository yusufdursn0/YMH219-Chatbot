namespace Chatbot
{
    /// <summary>
    /// Sohbetteki tek bir mesaj. Rol: "user" (kullanici) veya "assistant" (bot).
    /// Sohbet dosyasina da bu sinif JSON olarak yazilir.
    /// </summary>
    public class Mesaj
    {
        public const string Kullanici = "user";
        public const string Bot = "assistant";

        public string Rol { get; set; }
        public string Icerik { get; set; }
        public DateTime Tarih { get; set; }

        // JSON'dan okurken gerekli
        public Mesaj()
        {
        }

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
            Tarih = DateTime.Now;
        }
    }
}
