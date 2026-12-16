# YMH219 - Chatbot: LLM ile Sohbet Botu

<div align="center">

![C#](https://img.shields.io/badge/C%23-.NET%206.0-512BD4?style=for-the-badge&logo=dotnet)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-WinForms-0078D4?style=for-the-badge)
![LLM](https://img.shields.io/badge/LLM-Ollama%20%2F%20OpenAI%20API-00897B?style=for-the-badge)
![GitHub Pages](https://img.shields.io/badge/Live%20Demo-GitHub%20Pages-222?style=for-the-badge&logo=github)

**🤖 HttpClient POST + async/await + Bağlam Yönetimi | Yerel Ollama & API Desteği**

[🌐 Canlı Demo](https://meryemmelek41-mm.github.io/YMH219-Chatbot/) | [📁 Repo](https://github.com/meryemmelek41-mm/YMH219-Chatbot)

</div>

---

## 👩‍💻 Öğrenci Bilgileri

| Alan | Bilgi |
|------|-------|
| **Ad Soyad** | Meryem Melek Şimşek |
| **Öğrenci No** | 250541017 |
| **Ders** | YMH219 - Nesne Tabanlı Programlama |
| **Ödev No** | 9 (Ek Uygulama Ödevi) |
| **Son Teslim** | 20 Aralık 2026 |

---

## 📌 Proje Açıklaması

Bu uygulama, bir büyük dil modeline (**LLM**) `HttpClient` ile **HTTP POST** isteği göndererek kullanıcıyla bağlamlı biçimde sohbet eden bir C# Windows Forms masaüstü uygulamasıdır:

- 💬 **Bağlam Yönetimi (`List<SohbetMesaji>`):** Tüm önceki kullanıcı ve asistan mesajları koleksiyonda tutulur ve her yeni istekte API'ye gönderilerek bağlam korunur
- ⚙️ **Sistem Talimatı / Rol Verme:** Bota sistem rolü (ör. *"YMH219 C# Ders Asistanı"*) tanımlanabilir
- 🔄 **Model Seçimi:** `llama3.2`, `mistral`, `gemma2`, `qwen2.5` veya OpenAI uyumlu modeller seçilebilir
- ⚡ **Asenkron İletişim (`async/await`):** Yanıt beklenirken kullanıcı arayüzü donmaz
- 🛡️ **Hata Yönetimi:** Servise erişilemediğinde (`HttpRequestException`), zaman aşımında veya geçersiz JSON yanıtında çökmeden anlaşılır hata mesajı gösterir
- 💾 **Geçmişi Kaydet / Yükle & Temizle:** Sohbet geçmişi `.json` olarak diske kaydedilebilir, geri yüklenebilir veya temizlenebilir

---

## 🤖 Kullanılan Model ve API Tercihi

- **Varsayılan Tercih:** **Ollama** (`http://localhost:11434/api/chat`, varsayılan model `llama3.2`)
- **Neden Seçildi?** Bilgisayarda yerel olarak çalışan **ücretsiz ve API anahtarı gerektirmeyen** açık kaynaklı bir LLM sunucusudur.
- **Güvenlik Notu:** Uygulama bulut tabanlı OpenAI uyumlu bir API ile de çalışabilir; ancak kaynak koda **hiçbir API anahtarı gömülmemiştir**. Kullanılmak istenirse anahtar `.gitignore` içinde hariç tutulan `appsettings.local.json` dosyasından okunur.

---

## 🖼️ Ekran Görüntüleri

### Bağlamlı Sohbet Görünümü
![Sohbet Görünümü](Chatbot/screenshots/chat_conversation.png)

### Servis Hatası Yönetimi ve Model Ayarları
![Hata Yönetimi](Chatbot/screenshots/error_and_settings.png)

---

## 🏗️ OOP Sınıf Yapısı

| Sınıf | Tür | Sorumluluk | OOP İlkeleri |
|-------|-----|------------|--------------|
| `SohbetMesaji` | Model | Mesaj rolü (`system`/`user`/`assistant`), içerik, model ve zaman bilgisi | Encapsulation, Properties, `ToString()` override |
| `ChatServisi` | Service | `HttpClient` POST istekleri, `System.Text.Json` serileştirme/çözümleme, bağlam listesi, JSON kayıt/okuma, hata yönetimi | Encapsulation, `async/await`, `IDisposable`, Event |
| `FormMain` | View | WinForms arayüzü, renkli sohbet akışı, model/rol ayarları, dosya kaydet/yükle | Composition, Event Handler, `SafeInvoke` |

---

## 📦 Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| `System.Net.Http.HttpClient` | LLM API'sine asenkron HTTP POST istekleri |
| `System.Text.Json` | İstek gövdesi serileştirme ve yanıt JSON çözümleme (`JsonDocument`) |
| `System.Collections.Generic.List<T>` | Konuşma bağlamı (`List<SohbetMesaji>`) yönetimi |
| `System.IO.File` | Sohbet geçmişini `.json` dosyasına kaydetme/yükleme |

> **Harici NuGet paketi gerekmez** — tüm bileşenler .NET 6.0 ile yerleşik gelir.

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler
- **Windows 10/11**, **Visual Studio 2022** veya üstü, **.NET 6.0 SDK**
- Yerel LLM için **Ollama** (`ollama pull llama3.2` ve `ollama serve`)

### Adımlar
```bash
# 1. Repoyu klonla
git clone https://github.com/meryemmelek41-mm/YMH219-Chatbot.git
cd YMH219-Chatbot

# 2. Visual Studio'da aç
start Chatbot.sln

# 3. Ollama'nın arka planda çalıştığından emin olun (http://localhost:11434)
# 4. F5 ile çalıştırın
```

### 🌐 Web Demo
Tarayıcı üzerinden hem **Bağlamlı Demo Modu** hem de **Yerel Ollama** ile test etmek için:  
👉 **https://meryemmelek41-mm.github.io/YMH219-Chatbot/**

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- **Yerel LLM Gereksinimi:** C# uygulaması varsayılan olarak yerel Ollama servisine bağlanır; Ollama çalışmıyorsa uygulama güvenli biçimde bağlantı hatası mesajı gösterir.
- **Bağlam Penceresi:** Çok uzun konuşmalarda tüm geçmişin gönderilmesi modelin bağlam sınırına (context window) ulaşabilir; gerektiğinde **🧹 Sohbeti Temizle** ile yeni oturum başlatılabilir.
- **Etik Kullanım:** Uygulama yalnızca eğitsel ve yasal amaçlarla kullanılmak üzere tasarlanmıştır.

---

## 📜 Lisans

Bu proje YMH219 dersi ödev amaçlı hazırlanmıştır.
