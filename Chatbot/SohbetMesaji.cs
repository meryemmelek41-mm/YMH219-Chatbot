using System;

namespace Chatbot
{
    /// <summary>
    /// Sohbet oturumundaki tek bir mesajı (kullanıcı, asistan veya sistem) temsil eden model sınıfı.
    /// OOP: Encapsulation — rol, içerik, zaman damgası ve model bilgisi burada kapsüllenir.
    /// </summary>
    public class SohbetMesaji
    {
        /// <summary>Mesaj rolü: "system", "user" veya "assistant"</summary>
        public string Rol { get; set; } = "user";

        /// <summary>Mesaj metni</summary>
        public string Icerik { get; set; } = string.Empty;

        /// <summary>Mesajın gönderildiği / alındığı zaman</summary>
        public DateTime Zaman { get; set; } = DateTime.Now;

        /// <summary>Yanıtı üreten model adı</summary>
        public string ModelAdi { get; set; } = string.Empty;

        public SohbetMesaji() { }

        public SohbetMesaji(string rol, string icerik, string modelAdi = "")
        {
            Rol = rol;
            Icerik = icerik;
            ModelAdi = modelAdi;
            Zaman = DateTime.Now;
        }

        public string GetGorunenEtiket()
        {
            return Rol switch
            {
                "user" => "👤 Sen",
                "assistant" => string.IsNullOrEmpty(ModelAdi) ? "🤖 Bot" : $"🤖 Bot ({ModelAdi})",
                "system" => "⚙️ Sistem",
                _ => Rol
            };
        }

        public override string ToString()
        {
            return $"[{Zaman:HH:mm:ss}] {GetGorunenEtiket()}: {Icerik}";
        }
    }
}
