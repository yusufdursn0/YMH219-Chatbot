namespace Chatbot
{
    /// <summary>
    /// Sohbet servisinde olusan ve kullaniciya gosterilecek hatalar.
    /// </summary>
    public class ChatHatasi : Exception
    {
        public ChatHatasi(string mesaj) : base(mesaj)
        {
        }

        public ChatHatasi(string mesaj, Exception ic) : base(mesaj, ic)
        {
        }
    }
}
