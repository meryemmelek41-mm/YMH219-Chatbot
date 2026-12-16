using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Chatbot
{
    /// <summary>
    /// Büyük Dil Modeline (LLM) HTTP POST istekleri gönderen, konuşma bağlamını yöneten
    /// ve sohbet geçmişini dosya ile saklayan servis sınıfı.
    /// OOP: Encapsulation & IDisposable.
    /// </summary>
    public class ChatServisi : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly List<SohbetMesaji> _gecmis = new();
        private bool _disposed;

        // ===== Ayarlar (Varsayılan: Yerel Ollama - Ücretsiz & Anahtarsız) =====
        public string EndpointUrl { get; set; } = "http://localhost:11434/api/chat";
        public string SeciliModel { get; set; } = "llama3.2";
        public string SistemTalimati { get; set; } =
            "Sen YMH219 Nesne Tabanlı Programlama dersi için yardımcı bir C# ve yazılım asistanısın. Kısa, net ve Türkçe yanıt ver.";

        /// <summary>
        /// Bulut API kullanılırsa anahtar yalnızca çalışma zamanında kullanıcıdan veya yerel ayar dosyasından alınır.
        /// Kaynak koda sabit API anahtarı gömülmez.
        /// </summary>
        public string ApiAnahtari { get; set; } = string.Empty;

        public bool OpenAiUyumluMod { get; set; } = false;

        // ===== Events =====
        public event Action<string>? OnDurumDegisti;
        public event Action<string>? OnHata;

        // ===== Properties =====
        public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();

        public ChatServisi()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(45)
            };
            YerelAyarlariYukle();
        }

        /// <summary>
        /// İsteğe bağlı olarak .gitignore içindeki appsettings.local.json dosyasından ayar okur.
        /// </summary>
        private void YerelAyarlariYukle()
        {
            try
            {
                string ayarDosyasi = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.local.json");
                if (!File.Exists(ayarDosyasi)) return;

                string json = File.ReadAllText(ayarDosyasi, Encoding.UTF8);
                using JsonDocument doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("EndpointUrl", out var ep) && !string.IsNullOrWhiteSpace(ep.GetString()))
                    EndpointUrl = ep.GetString()!;
                if (root.TryGetProperty("Model", out var mdl) && !string.IsNullOrWhiteSpace(mdl.GetString()))
                    SeciliModel = mdl.GetString()!;
                if (root.TryGetProperty("ApiKey", out var key) && !string.IsNullOrWhiteSpace(key.GetString()))
                    ApiAnahtari = key.GetString()!;
            }
            catch
            {
                // Yerel ayar dosyası yoksa veya bozuksa varsayılan Ollama ayarlarıyla devam edilir.
            }
        }

        /// <summary>
        /// Kullanıcı mesajını geçmişe ekler, tüm bağlamı JSON POST gövdesiyle LLM servisine yollar
        /// ve dönen asistan yanıtını geçmişe kaydeder.
        /// </summary>
        public async Task<SohbetMesaji?> MesajGonderAsync(string kullaniciMesaji)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            {
                OnHata?.Invoke("Lütfen boş olmayan bir mesaj yazın.");
                return null;
            }

            var yeniKullaniciMesaji = new SohbetMesaji("user", kullaniciMesaji.Trim());
            _gecmis.Add(yeniKullaniciMesaji);

            try
            {
                OnDurumDegisti?.Invoke($"⏳ {SeciliModel} modeline istek gönderiliyor...");

                // Bağlamı koru: sistem talimatı + tüm önceki konuşma geçmişi
                var istekMesajlari = new List<object>();
                if (!string.IsNullOrWhiteSpace(SistemTalimati))
                {
                    istekMesajlari.Add(new { role = "system", content = SistemTalimati.Trim() });
                }

                foreach (var m in _gecmis)
                {
                    istekMesajlari.Add(new { role = m.Rol, content = m.Icerik });
                }

                object payload = OpenAiUyumluMod
                    ? new { model = SeciliModel, messages = istekMesajlari }
                    : new { model = SeciliModel, messages = istekMesajlari, stream = false };

                string jsonBody = JsonSerializer.Serialize(payload);
                using var request = new HttpRequestMessage(HttpMethod.Post, EndpointUrl)
                {
                    Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
                };

                if (!string.IsNullOrWhiteSpace(ApiAnahtari))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ApiAnahtari.Trim());
                }

                using HttpResponseMessage response = await _httpClient.SendAsync(request);
                string yanitJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _gecmis.Remove(yeniKullaniciMesaji);
                    OnHata?.Invoke($"LLM servisi hata döndürdü (HTTP {(int)response.StatusCode}): {response.ReasonPhrase}");
                    return null;
                }

                string botYaniti = YanitMetniniCozumle(yanitJson);
                if (string.IsNullOrWhiteSpace(botYaniti))
                {
                    _gecmis.Remove(yeniKullaniciMesaji);
                    OnHata?.Invoke("Servisten geçerli bir yanıt metni alınamadı.");
                    return null;
                }

                var botMesaji = new SohbetMesaji("assistant", botYaniti.Trim(), SeciliModel);
                _gecmis.Add(botMesaji);

                OnDurumDegisti?.Invoke($"✓ Yanıt alındı ({_gecmis.Count} mesaj bağlamda).");
                return botMesaji;
            }
            catch (HttpRequestException)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                OnHata?.Invoke($"Servise erişilemedi ({EndpointUrl}). Ollama'nın çalıştığından veya internet bağlantınızdan emin olun.");
                return null;
            }
            catch (TaskCanceledException)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                OnHata?.Invoke("LLM servisi zaman aşımına uğradı. Lütfen tekrar deneyin.");
                return null;
            }
            catch (JsonException)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                OnHata?.Invoke("Servisten gelen JSON yanıtı çözümlenemedi.");
                return null;
            }
            catch (Exception ex)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                OnHata?.Invoke($"Beklenmeyen hata: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Hem Ollama (/api/chat -> message.content) hem OpenAI (/v1/chat/completions -> choices[0].message.content)
        /// JSON yanıt formatlarını çözümler.
        /// </summary>
        private static string YanitMetniniCozumle(string json)
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            // Ollama formatı: { "message": { "role": "assistant", "content": "..." } }
            if (root.TryGetProperty("message", out var msgEl) &&
                msgEl.TryGetProperty("content", out var contentEl))
            {
                return contentEl.GetString() ?? string.Empty;
            }

            // OpenAI uyumlu format: { "choices": [ { "message": { "content": "..." } } ] }
            if (root.TryGetProperty("choices", out var choicesEl) &&
                choicesEl.ValueKind == JsonValueKind.Array &&
                choicesEl.GetArrayLength() > 0)
            {
                var first = choicesEl[0];
                if (first.TryGetProperty("message", out var cMsg) &&
                    cMsg.TryGetProperty("content", out var cContent))
                {
                    return cContent.GetString() ?? string.Empty;
                }
            }

            return string.Empty;
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
            OnDurumDegisti?.Invoke("Sohbet geçmişi temizlendi (yeni bağlam).");
        }

        public bool GecmisiKaydet(string dosyaYolu)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string json = JsonSerializer.Serialize(_gecmis, options);
                File.WriteAllText(dosyaYolu, json, Encoding.UTF8);
                OnDurumDegisti?.Invoke($"Sohbet geçmişi kaydedildi: {Path.GetFileName(dosyaYolu)}");
                return true;
            }
            catch (Exception ex)
            {
                OnHata?.Invoke($"Dosya kaydetme hatası: {ex.Message}");
                return false;
            }
        }

        public bool GecmisiYukle(string dosyaYolu)
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                {
                    OnHata?.Invoke($"Dosya bulunamadı: {dosyaYolu}");
                    return false;
                }

                string json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
                var liste = JsonSerializer.Deserialize<List<SohbetMesaji>>(json);
                if (liste == null) return false;

                _gecmis.Clear();
                _gecmis.AddRange(liste);
                OnDurumDegisti?.Invoke($"Geçmiş yüklendi ({_gecmis.Count} mesaj).");
                return true;
            }
            catch (Exception ex)
            {
                OnHata?.Invoke($"Geçmiş okunamadı: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
