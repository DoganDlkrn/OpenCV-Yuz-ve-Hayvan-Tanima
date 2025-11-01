# 📸 Profesyonel Yüz Tespiti Sistemi

[![.NET](https://img.shields.io/badge/.NET-8.0-purple)](https://dotnet.microsoft.com/)
[![OpenCV](https://img.shields.io/badge/OpenCV-4.9-blue)](https://opencv.org/)
[![macOS](https://img.shields.io/badge/macOS-Apple%20M-blue)](https://www.apple.com/macos/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean-green)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

OpenCV ve Haar Cascade algoritması kullanarak gerçek zamanlı yüz tespiti yapan profesyonel bir konsol uygulaması.

## 🎯 Özellikler

### ✨ Teknik Özellikler
- **Clean Architecture** - Katmanlı ve modüler yapı
- **SOLID Prensipleri** - Sürdürülebilir kod
- **Dependency Injection** - Gevşek bağlı bileşenler
- **OpenCV 4.9** - Endüstri standartı görüntü işleme
- **Haar Cascade** - Hızlı ve etkili yüz tespiti
- **Real-time Processing** - 30+ FPS performans
- **Configuration Management** - Esnek yapılandırma sistemi

### 💬 Kullanıcı Özellikleri
- Gerçek zamanlı yüz tespiti
- Çoklu yüz desteği
- FPS göstergesi
- Canlı istatistikler
- Ekran görüntüsü alma (S tuşu)
- Profesyonel ve renkli UI

## 📁 Proje Yapısı

```
NesneTanimaOpenCV/
├── Interfaces/                      # Soyutlama katmanı
│   ├── IFaceDetector.cs             # Yüz tespiti interface
│   ├── IVideoCapture.cs             # Video yakalama interface
│   ├── IRenderer.cs                 # Render interface
│   └── ILogger.cs                   # Loglama interface
│
├── Models/                          # Veri modelleri
│   ├── DetectionConfig.cs           # Yapılandırma modeli
│   └── DetectionResult.cs           # Tespit sonuç modeli
│
├── Services/                        # İş mantığı katmanı
│   ├── HaarCascadeFaceDetector.cs   # Haar Cascade implementasyonu
│   ├── OpenCVVideoCapture.cs        # OpenCV video capture wrapper
│   ├── OpenCVRenderer.cs            # OpenCV render servisi
│   └── ConsoleLogger.cs             # Console logger
│
├── Program.cs                       # Ana giriş noktası
├── appsettings.json                 # Yapılandırma dosyası
├── haarcascade_frontalface_default.xml  # Haar Cascade modeli ✅
└── README.md                        # Bu dosya
```

## 🚀 Hızlı Başlangıç

### Gereksinimler
- .NET 8.0 SDK veya üzeri
- OpenCV kütüphanesi (Homebrew ile kurulacak)
- macOS (Kamera erişimi gerekli)
- Terminal erişimi

### 1. OpenCV Kurulumu (ZORUNLU)

macOS'ta OpenCV'yi Homebrew ile kurun:

```bash
# Homebrew yoksa önce kurun
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# OpenCV'yi kurun
brew install opencv
```

**Önemli:** Bu adım zorunludur! OpenCvSharp4 paketi, yerel OpenCV kütüphanesine ihtiyaç duyar.

### 2. Proje Kurulumu

```bash
cd '/Users/dogandalkiran/Desktop/C#ödevlerim/NesneTanimaOpenCV'

# Paketleri yükle
dotnet restore

# Projeyi derle
dotnet build

# Çalıştır
dotnet run
```

### 3. İlk Kullanım

Program başladığında:
1. ✅ Haar Cascade dosyası otomatik yüklenir
2. 📷 Kamera otomatik açılır
3. 🎯 Yüz tespiti başlar
4. **ESC** tuşu ile çıkabilirsiniz

## 📖 Kullanım Kılavuzu

### Klavye Kısayolları

| Tuş | Açıklama |
|-----|----------|
| **ESC** | Programdan çık |
| **S** | Ekran görüntüsü al (PNG olarak kaydeder) |
| **H** | Yardım menüsünü göster |

### Yapılandırma (appsettings.json)

```json
{
  "CascadePath": "haarcascade_frontalface_default.xml",
  "CameraIndex": 0,
  "ScaleFactor": 1.1,
  "MinNeighbors": 5,
  "MinSize": 30,
  "ShowFPS": true,
  "ShowStatistics": true,
  "DrawThickness": 2,
  "EnableLogging": true
}
```

#### Parametre Açıklamaları

| Parametre | Açıklama | Önerilen Değerler |
|-----------|----------|-------------------|
| `ScaleFactor` | Her ölçekte görüntünün ne kadar küçültüleceği | 1.05-1.3 (düşük = hassas, yüksek = hızlı) |
| `MinNeighbors` | Yanlış pozitifleri azaltır | 3-10 (yüksek = az yanlış pozitif) |
| `MinSize` | Minimum yüz boyutu (piksel) | 20-50 (küçük = uzaktaki yüzler) |
| `DrawThickness` | Dikdörtgen kalınlığı | 1-5 |

## 🏗️ Mimari Detayları

### Dependency Injection Akışı

```
Program.cs
    ↓
InitializeServices()
    ├── ConsoleLogger implements ILogger
    ├── HaarCascadeFaceDetector(ILogger, DetectionConfig) implements IFaceDetector
    ├── OpenCVVideoCapture(ILogger) implements IVideoCapture
    └── OpenCVRenderer(ILogger, DetectionConfig) implements IRenderer
```

### İşleme Akışı

```
Kamera Frame
    ↓
VideoCapture.Read()
    ↓
FaceDetector.DetectFaces()
    ├── Gri tonlamaya çevir
    ├── Histogram eşitleme
    └── Haar Cascade tespiti
    ↓
Renderer.DrawFaces()
    ├── Dikdörtgen çiz
    └── İstatistikleri çiz
    ↓
Renderer.Show()
    ↓
Kullanıcıya Göster
```

### Haar Cascade Algoritması

Haar Cascade, nesne tespiti için kullanılan machine learning tabanlı bir algoritmadır:

1. **Haar-like özellikler:** Görüntüde belirli desenleri arar
2. **Cascade classifier:** Çoklu aşamalı filtreleme
3. **Fast rejection:** Yüz olmayan bölgeleri hızlıca eler
4. **Multi-scale detection:** Farklı boyutlarda yüzleri tespit eder

## 🧪 Test Senaryoları

### Senaryo 1: Tek Kişi
```bash
dotnet run
# Kameraya tek kişi bakın
# Beklenen: 1 yeşil dikdörtgen
```

### Senaryo 2: Çoklu Kişi
```bash
dotnet run
# Birden fazla kişi görünsün
# Beklenen: Her yüz için ayrı dikdörtgen
```

### Senaryo 3: Farklı Açılar
```bash
dotnet run
# Başınızı sağa-sola, yukarı-aşağı çevirin
# Beklenen: Hafif açılanmalarda tespit devam eder
```

### Senaryo 4: Uzaklık Testi
```bash
# MinSize'ı 20'ye düşürün
dotnet run
# Kameradan uzaklaşın
# Beklenen: Uzak mesafede bile tespit
```

## 🔧 Sorun Giderme

### "Kamera açılamadı" Hatası
**Çözüm:**
1. Başka uygulamaların kamerayı kullanmadığından emin olun
2. macOS kamera izni verin:
```bash
# System Settings
System Settings → Privacy & Security → Camera → Terminal ✅
```
3. Kamera bağlantısını kontrol edin

### "libopencv_core.dylib bulunamadı" Hatası
**Çözüm:**
```bash
# OpenCV'yi yükleyin
brew install opencv

# Yüklü mü kontrol edin
brew list opencv

# Çalışmazsa
brew reinstall opencv
```

### "Cascade classifier yüklenemedi" Hatası
**Çözüm:**
- `haarcascade_frontalface_default.xml` dosyasının proje dizininde olduğunu kontrol edin
- Dosya izinlerini kontrol edin:
```bash
ls -la haarcascade_frontalface_default.xml
# -rw-r--r-- gibi olmalı
```

### Düşük FPS (< 15)
**Çözüm:**
1. `ScaleFactor`'ü artırın (1.2 veya 1.3)
2. `MinNeighbors`'ı azaltın (3 veya 4)
3. Aydınlatmayı iyileştirin
4. Arka plan programları kapatın

### Yanlış Pozitif Tespitler
**Çözüm:**
- `MinNeighbors`'ı artırın (6-8)
- `MinSize`'ı artırın (40-50)
- Aydınlatmayı iyileştirin

## 📊 Performans

- **FPS:** 30-60 (M1/M2/M3 Mac)
- **Latency:** < 33ms (30 FPS'de)
- **CPU Usage:** %15-30 (tek thread)
- **Memory:** ~50-100 MB
- **Resolution:** 640x480 (kamera varsayılan)

### Performans Optimizasyonu

```json
// Hızlı mod (FPS > 60)
{
  "ScaleFactor": 1.3,
  "MinNeighbors": 3,
  "MinSize": 40
}

// Hassas mod (FPS > 30)
{
  "ScaleFactor": 1.05,
  "MinNeighbors": 8,
  "MinSize": 20
}

// Dengeli mod (Önerilen)
{
  "ScaleFactor": 1.1,
  "MinNeighbors": 5,
  "MinSize": 30
}
```

## 🎓 Öğrenilen Teknolojiler

- OpenCV Görüntü İşleme
- Haar Cascade Algorithm
- Computer Vision Basics
- Clean Architecture
- SOLID Prensipleri
- Dependency Injection
- Real-time Processing
- Performance Optimization

## 🌟 İleri Düzey Özellikler

Gelecekte eklenebilecek özellikler:

- [ ] Deep learning tabanlı tespit (YOLO, SSD)
- [ ] Yüz tanıma (Face Recognition)
- [ ] Emotion detection (Duygu analizi)
- [ ] Age/Gender estimation
- [ ] Multiple camera support
- [ ] Video dosyası desteği
- [ ] Cloud storage entegrasyonu
- [ ] GUI (Avalonia UI)

## 📚 Kaynaklar

- [OpenCV Documentation](https://docs.opencv.org/)
- [OpenCvSharp GitHub](https://github.com/shimat/opencvsharp)
- [Haar Cascade Paper](https://www.cs.cmu.edu/~efros/courses/LBMV07/Papers/viola-cvpr-01.pdf)
- [OpenCV Tutorials](https://docs.opencv.org/4.x/d6/d00/tutorial_py_root.html)

## 🤝 Katkıda Bulunma

Bu proje eğitim amaçlıdır.

## 📄 Lisans

Eğitim amaçlı proje - Tüm hakları saklıdır.

## ⚙️ Teknik Notlar

### OpenCV Kütüphanesi

OpenCV (Open Source Computer Vision Library), bilgisayar görüşü ve makine öğrenimi için 2500'den fazla optimize edilmiş algoritma içeren açık kaynaklı bir kütüphanedir.

### Haar Cascade Hakkında

- **Eğitim:** Pre-trained model (opencv tarafından sağlanır)
- **Dosya boyutu:** ~930 KB
- **Tespit hızı:** Çok hızlı (real-time)
- **Doğruluk:** Orta (%70-90)
- **Alternatifler:** DNN (Deep Neural Networks), HOG, YOLO

### macOS Özel Notları

- **Rosetta 2:** M çip'te x64 paketleri otomatik çevrilir
- **Kamera İzni:** İlk çalıştırmada sistem izni ister
- **Homebrew:** ARM64 native veya x64 uyumlu

---

**Geliştirici:** C# Ödevleri  
**Versiyon:** 1.0.0  
**Son Güncelleme:** 2025  
**Platform:** macOS (Apple M çip)




