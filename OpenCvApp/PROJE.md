# OpenCV Görüntü İşleme Uygulaması (C# / Windows Forms)

## Proje Yapısı

```
OpenCvApp/
├── OpenCvApp.csproj       ← Proje dosyası (NuGet paketleri burada)
├── Form1.cs               ← Tüm mantık (event handler, filtreler)
├── Form1.Designer.cs      ← UI layout (butonlar, paneller, boyutlar)
└── Program.cs             ← Başlangıç noktası
```

### NuGet Paketleri (3 adet)

| Paket | Amaç |
|-------|------|
| `OpenCvSharp4` | OpenCV C# sarmalayıcısı |
| `OpenCvSharp4.runtime.win` | Windows için native DLL'ler |
| `OpenCvSharp4.Extensions` | `Mat` → `Bitmap` dönüşümü |

---

## Arayüz Tasarımı

```
┌──────────────────────────────────────────────────────┐
│  SOL PANEL (220px)   │  SAĞ PANEL (860px)            │
│  ─────────────────   │  ──────────────────────────   │
│  [Dosya İşlemleri]   │  Orijinal   │  İşlenmiş       │
│    [Resim Aç]        │  ┌────────┐ │ ┌────────┐      │
│    [Kamera Aç]       │  │        │ │ │        │      │
│    [Kapat]           │  │ resim  │ │ │ resim  │      │
│                      │  │        │ │ │        │      │
│  [Filtreler]         │  └────────┘ │ └────────┘      │
│    [Gri Ton]         │                               │
│    [Bulanıklaştır]   │                               │
│    [Kenar Tespiti]   │                               │
│    [Histogram Eşit]  │                               │
│    [90° Döndür]      │                               │
│    [Yatay Çevir]     │                               │
│                      │                               │
│  [Görüntü Bilgisi]   │                               │
│    Dosya: ...        │                               │
│    Boyut: ...        │                               │
│    Kanal: ...        │                               │
│    Tip:   ...        │                               │
│                      │                               │
│  [Sıfırla] [Kaydet]  │                               │
├──────────────────────────────────────────────────────┤
│  ALT DURUM ÇUBUĞU: "Hazır"           [ProgressBar]   │
└──────────────────────────────────────────────────────┘
```

---

## Kullanılan UI Elemanları

| Eleman | Adet | Amaç |
|--------|------|------|
| `Panel` | 3 | Sol, Sağ, Alt bölümler |
| `GroupBox` | 3 | Dosya, Filtreler, Bilgi grupları |
| `Button` | 9 | Aç, Kamera, Kapat, 6 filtre, Sıfırla, Kaydet |
| `PictureBox` | 2 | Orijinal ve işlenmiş görüntü |
| `Label` | 7 | Başlıklar + bilgi etiketleri + durum |
| `ProgressBar` | 1 | İleride uzun işlemler için |

---

## Buton Açıklamaları

| Buton | Ne Yapar |
|-------|----------|
| **Resim Aç** | JPG/PNG/BMP dosyası seçer, sol panele yükler |
| **Kamera Aç** | Webcam açar, her 33ms'de kare çeker; tekrar basınca kapatır |
| **Kapat** | Tüm görüntüleri ve kamerayı temizler |
| **Gri Ton** | BGR → Gri dönüşümü |
| **Bulanıklaştır** | Gaussian Blur (15×15 kernel) |
| **Kenar Tespiti** | Canny algoritması (eşik: 50-150) |
| **Histogram Eşitle** | Kontrastı artırır |
| **90° Döndür** | Saat yönünde döndürür |
| **Yatay Çevir** | Ayna efekti |
| **Sıfırla** | İşlenmiş görüntüyü orijinaline döndürür |
| **Kaydet** | İşlenmiş görüntüyü PNG/JPG/BMP olarak kaydeder |

---

## Çalıştırmak İçin

```powershell
cd c:\Repos\oop-projects\openCv\OpenCvApp
dotnet run
```
