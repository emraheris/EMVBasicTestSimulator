# EMV Basic Test Simulator

C# ve Windows Forms kullanılarak hazırlanmış, başlangıç seviyesinde bir EMV POS test simülasyonu.

## Özellikler
- Örnek POS test senaryolarını listeleme
- Tüm testleri veya seçili testi çalıştırma
- PASS / FAIL / Bekliyor durumlarını gösterme
- Test sonuçlarını sıfırlama
- Sonuçları TXT raporu olarak kaydetme
- Türkçe arayüz ve basit koyu tema

## Kullanılan Teknolojiler
- C#
- .NET 8
- Windows Forms

## Çalıştırma
1. Bilgisayarınızda .NET 8 SDK ve Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü) kurulu olmalıdır.
2. `EMVBasicTestSimulator.csproj` dosyasını Visual Studio ile açın.
3. Projeyi çalıştırın.

## Önemli Not
Bu proje eğitim amaçlı bir simülasyondur. Gerçek bir POS cihazına bağlanmaz, gerçek kart verisi kullanmaz ve EMV kernel doğrulaması yapmaz. Test sonuçları temel arayüz ve raporlama akışını göstermek için simüle edilir.

## Geliştirme Fikirleri
- Yeni test senaryoları eklemek
- Test sonuçlarını SQL Server'a kaydetmek
- NUnit ile otomatik test eklemek
