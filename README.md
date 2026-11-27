# YMH219-KeyEventLogger

Klavye olaylarının (`KeyDown` ve `KeyUp`) nasıl yakalandığını ve işlendiğini gösteren **eğitsel** bir Windows Forms uygulaması.
Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında hazırlanmıştır.

- **Öğrenci:** Zehra Özdemir
- **Öğrenci No:** 250541082

## Projenin Amacı

Klavye olaylarının uygulama içinde nasıl yakalandığını, tarih ve saat bilgisiyle nasıl kayıt altına alındığını
ve dosyaya nasıl yazıldığını göstermek.

## Kapsam ve Güvenlik Sınırı

Bu uygulama **gerçek bir keylogger değildir**.

- Yalnızca **kendi penceresi aktifken** yapılan tuş girişlerini görür.
- Sistem geneli klavye dinleme (global hook) **yoktur**.
- Arka planda veya gizli çalışmaz, kendiliğinden başlamaz.
- Başka uygulamalardan veri toplamaz, hiçbir bilgiyi ağ üzerinden göndermez.
- Kayıtlar yalnızca kullanıcı **Kaydet** düğmesine bastığında, kullanıcının seçtiği dosyaya yazılır.

## Kullanılan Teknolojiler

- C# ve .NET (Windows Forms)
- `KeyDown` ve `KeyUp` olayları, `System.IO.StreamWriter` ile dosya yazma
- Harici paket (NuGet) kullanılmamıştır

## Kurulum ve Çalıştırma

1. Depoyu indirin: `git clone https://github.com/250541082-Zehra/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
3. `F5` ile çalıştırın.

Not: Windows Forms kullandığı için yalnızca Windows'ta çalışır.

## Kullanım

1. **Başlat**'a basın. Durum etiketi kırmızı **KAYIT AÇIK** olur.
2. Pencere içindeki yazı kutusuna yazın. Basılan ve bırakılan her tuş zamanıyla birlikte listeye eklenir.
3. **Durdur** kaydı durdurur, **Temizle** listeyi siler.
4. **Kaydet (.txt)** kayıtları seçtiğiniz bir metin dosyasına yazar.

## Temel Özellikler

- Basılan ve bırakılan tuşlar tarih ve saat (milisaniye) bilgisiyle listelenir.
- Başlat ve Durdur ile kayıt durumu kontrol edilir. Durum etiketi ve buton pasifliği kayıt durumunu gösterir.
- Temizle butonu ekrandaki kayıtları siler.
- Kayıtlar kullanıcı isteğiyle `.txt` dosyasına (UTF-8) kaydedilir. Dosya yazılamazsa uygulama çökmeden hata mesajı gösterir.
- Tuş basılı tutulunca oluşan tekrarlar tek kayıt olarak sayılır.
- **İstatistik:** toplam tuş sayısı ve en sık kullanılan 5 tuş canlı gösterilir.

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `KeyRecord` | Bir klavye olayını temsil eder: zaman, tuş adı, olay türü |
| `KeyEventType` | Olay türü: `Pressed` (basıldı), `Released` (bırakıldı) |
| `KeyLogger` | Kayıt durumunu ve listesini yönetir, tekrarları eler, istatistik hesaplar |
| `LogStorage` | Kayıtları `.txt` dosyasına yazar, hataları yönetir |
| `Form1` | Arayüz ve klavye olayları |

## Ekran Görüntüleri

<img width="765" height="603" alt="Ekran görüntüsü 2026-11-27 222948" src="https://github.com/user-attachments/assets/9cffc118-0a22-4b19-b0ac-b7dfadae28ff" />

<img width="716" height="718" alt="Ekran görüntüsü 2026-11-27 223036" src="https://github.com/user-attachments/assets/5b3b53b0-9853-4b94-9a3e-0d4f8e9b88e3" />


## Bilinen Sınırlamalar / Geliştirme Notları

- Tuşlar `KeyCode` adıyla kaydedilir. Shift gibi değiştirici tuşlar ayrı kayıt olarak görünür, büyük ve küçük harf ayrımı yapılmaz.
- Bazı tuş adları İngilizce klavye adlarıyla görünür (ör. `OemSemicolon`).
- Kayıtlar bellekte tutulur, **Kaydet**'e basılmazsa uygulama kapanınca kaybolur.
- Tarih ve saat aralığına göre filtreleme yoktur.
- Geliştirme fikirleri: tarih/saat filtresi, CSV olarak dışa aktarma.
