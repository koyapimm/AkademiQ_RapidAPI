# AkademiQRapidApi — NEXUS RapidAPI Dashboard

**ASP.NET Core 8 MVC** ile geliştirilmiş, **RapidAPI** üzerinden canlı veri çeken tek sayfa ve modül tabanlı **kontrol paneli** uygulaması. Arayüz **NEXUS** adlı koyu tema (cam kartlar, neon vurgular, arka plan canvas) ile sunulur; dashboard bileşenleri **widget** düzeninde gruplanmıştır.

**AkademiQ — Rapid API Dashboard Case** · [GitHub Repository](https://github.com/koyapimm/AkademiQ_RapidAPI)

---

## Ekran görüntüleri

Görseller **`wwwroot`** klasöründedir; aşağıda GitHub üzerinden doğrudan gösterilir.

### Kontrol paneli (NEXUS)

![Kontrol paneli — NEXUS dashboard](wwwroot/hero.png)

### Modül sayfaları

| Kripto | Hava durumu |
|:---:|:---:|
| ![Kripto modülü](wwwroot/kripto.png) | ![Hava durumu](wwwroot/weather.png) |

| Tarifler | Alıntılar |
|:---:|:---:|
| ![Tarifler](wwwroot/recipes.png) | ![Alıntılar](wwwroot/quotes.png) |

| Filmler | YouTube MP3 |
|:---:|:---:|
| ![Filmler](wwwroot/movies.png) | ![YouTube MP3](wwwroot/youtubetomp3.png) |

---

## Özellikler

### Kontrol paneli (Ana sayfa)

- **Paralel veri toplama** — `HomeDashboardService` ile hava, kripto, alıntı, haber, tarif, film özetleri tek yüklemede toplanır.
- **Bellek önbelleği (`IMemoryCache`)** — Kota dostu kullanım için tam panel sonucu ve akaryakıt (`/Fuel`) yanıtları yapılandırılabilir süreyle önbelleğe alınır (`HomeDashboardCacheMinutes`, `GasPriceCacheMinutes`).
- **Widget düzeni** — Her veri türü için ayrı kart; haber bandı tam genişlik satırda; üst sırada hava · kripto · alıntı yerleşimi.

### Modül sayfaları

| Modül | Rota | Açıklama |
|--------|------|----------|
| **Hava** | `/Weather` | Şehir bazlı anlık hava (Open Weather · RapidAPI). |
| **Kripto** | `/Crypto` | Piyasa değerine göre üst coinler (Coinranking). |
| **Akaryakıt** | `/Fuel` | Avrupa ülke fiyatları (Gas Price); ana sayfada istek yok, sadece bu rota + önbellek. |
| **Tarif** | `/Recipe` | Tasty tarifleri; günün önerisi / liste. |
| **Haberler** | `/News` | Konu, dil, bölge parametreleri (NewsAPI90). |
| **Alıntılar** | `/Quotes` | Motivasyon / alıntı havuzu (Quotes API10). |
| **Filmler** | `/Movie` | IMDb tabanlı liste (imdb236). |
| **YouTube MP3** | `/YoutubeMp3` | Video URL’sinden MP3 dönüştürücü arayüzü (youtube-mp310). |

### Arayüz ve UX

- **Yan menü + üst bar** — Modüllere hızlı geçiş, canlı saat, NEXUS başlığı.
- **Responsive** — Dar ekranda yan menü toggle; grid kartları `auto-fit` ile kırılır.
- **Türkçe etiketler** — Panel ve formlarda Türkçe metinler.

---

## Kullanılan RapidAPI servisleri

Tüm dış veri **RapidAPI** anahtarı (`RapidApi:Key`) ile istenir. Repoda **gerçek anahtar tutulmamalıdır**; aşağıdaki host alanları `appsettings.json` içinde yapılandırılabilir.

| Modül | Varsayılan host (RapidAPI) | Özet |
|--------|----------------------------|------|
| Kripto | `coinranking1.p.rapidapi.com` | Coinranking — üst coinler, fiyat / değişim. |
| Akaryakıt | `gas-price.p.rapidapi.com` | Avrupa ülkeleri benzin / dizel / LPG. |
| Hava | `open-weather13.p.rapidapi.com` | Şehir hava durumu. |
| Tarif | `tasty.p.rapidapi.com` | Tasty tarif listesi / rastgele örnekler. |
| Haber | `newsapi90.p.rapidapi.com` | Topic + dil + bölge. |
| Film | `imdb236.p.rapidapi.com` | Film listesi / poster. |
| YouTube MP3 | `youtube-mp310.p.rapidapi.com` | Dönüştürücü API. |
| Alıntı | `quotes-api10.p.rapidapi.com` | Alıntı havuzu. |

> RapidAPI’de her API için ayrı abonelik / kota uygulanır; ücretsiz planda **429** (çok istek) alırsanız önbellek sürelerini artırın veya istek sıklığını azaltın.

---

## Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| **Runtime** | .NET 8 |
| **Web** | ASP.NET Core MVC, Razor Views |
| **HTTP** | `IHttpClientFactory` + servis başına `HttpClient` |
| **Yapılandırma** | `IOptions<RapidApiOptions>` — `appsettings.json` bölümü `RapidApi` |
| **Önbellek** | `IMemoryCache` — kontrol paneli + Gas Price |
| **UI** | Bootstrap 5, özel `nexus.css`, `site.css`, `nexus-ui.js` |

---

## Proje yapısı

```
AkademiQRapidApi/
├── Configuration/
│   └── RapidApiOptions.cs          # Tüm host, kota, cache ve varsayılan parametreler
├── Controllers/                    # Home, Crypto, Fuel, Weather, Recipe, News, Quotes, Movie, YoutubeMp3
├── Models/                         # View model + API DTO’ları (modül klasörleri)
├── Services/                       # RapidAPI çağrıları + HomeDashboardService
├── Views/
│   ├── Home/Index.cshtml           # Kontrol paneli (widget’lar)
│   ├── Shared/_Layout.cshtml       # NEXUS layout + sidebar
│   └── …                           # Modül başına Index.cshtml
├── wwwroot/
│   ├── css/nexus.css               # Tema ve widget stilleri
│   └── js/nexus-ui.js              # Canvas / saat vb.
├── Program.cs                      # DI, HttpClient, MemoryCache, routing
├── appsettings.json                # Key boş bırakılmalı; host ve cache dakikaları
├── appsettings.Development.json    # Geliştirme overrides (anahtar yazmayın)
└── README.md
```

---

## Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Git
- RapidAPI hesabı ve **tek bir** RapidAPI anahtarı (abone olunan API’ler için geçerli)

### 1 — Repoyu alın

```bash
git clone https://github.com/koyapimm/AkademiQ_RapidAPI.git
cd AkademiQ_RapidAPI
```

### 2 — RapidAPI anahtarını bağlayın (repoya yazmayın)

**Önerilen:** User Secrets

```bash
dotnet user-secrets set "RapidApi:Key" "BURAYA_RAPIDAPI_ANAHTARINIZ" --project AkademiQRapidApi.csproj
```

**Kontrol:**

```bash
dotnet user-secrets list --project AkademiQRapidApi.csproj
```

**PowerShell (tek oturum):**

```powershell
$env:RapidApi__Key="BURAYA_ANAHTAR"
dotnet run
```

`appsettings.json` içinde `"Key": ""` bırakın; gerçek değeri sadece secrets veya ortam değişkeninde tutun.

### 3 — Çalıştırma

```bash
dotnet restore
dotnet run
```

Geliştirme için:

```bash
dotnet watch run
```

Tarayıcıda `Properties/launchSettings.json` içindeki URL’yi açın (genelde `https://localhost:7xxx` veya `http://localhost:5xxx`).

---

## Önemli rotalar

| Amaç | Rota |
|------|------|
| Kontrol paneli | `/` veya `/Home/Index` |
| Gizlilik | `/Home/Privacy` |
| Modüller | `/Crypto`, `/Fuel`, `/Weather`, `/Recipe`, `/News`, `/Quotes`, `/Movie`, `/YoutubeMp3` |

---

## Yapılandırma (`RapidApi`)

| Anahtar | Açıklama |
|---------|-----------|
| `Key` | RapidAPI anahtarı (**boş + User Secrets önerilir**). |
| `*Host` | İlgili API RapidAPI host’u (varsayılanlar genelde yeterli). |
| `WeatherDefaultCity` | Varsayılan şehir (örn. Nazilli). |
| `NewsDefaultTopic` / `Language` / `Region` | Haber listesi parametreleri. |
| `HomeDashboardCacheMinutes` | Ana panel önbelleği (dakika, 1–1440). |
| `GasPriceCacheMinutes` | `/Fuel` yanıt önbelleği (dakika). |

---

## Akademik ödev notu (dürüstlük)

Ödev metinlerinde sık geçen **döviz kurları**, **canlı futbol maç sonucu** ve **“günün en çok dinlenen şarkısı”** için ayrı RapidAPI entegrasyonları bu repoda **yer almayabilir** veya farklı modül (ör. YouTube MP3) ile sınırlıdır. Teslim raporunuzda hangi maddelerin karşılandığını tablo ile belirtmeniz önerilir.

---

## Tasarım ve AI kullanımı

Dashboard görünümü ve NEXUS arayüzü geliştirilirken **Claude / yapay zekâ destekli** tasarım ve kod önerilerinden yararlanılmıştır; nihai yapı ASP.NET Core MVC ve proje kurallarına uyarlanmıştır.

---

## Güvenlik ve teslim checklist

- [ ] `appsettings.json` ve repodaki hiçbir dosyada **gerçek RapidAPI key** yok.
- [ ] `git status` / diff ile son kontrol.
- [ ] `.env` kullanıyorsanız `.gitignore` ile hariç tutulduğundan emin olun.

---

## Lisans / not

Bu proje **eğitim / akademik case** kapsamında geliştirilmiştir. Kullanılan üçüncü parti API’lerin kullanım şartları RapidAPI ve ilgili sağlayıcılara aittir.

---

`#AspNetCore` `#DotNet8` `#RapidAPI` `#MVC` `#Dashboard` `#NEXUS`
