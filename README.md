# P12 | Hayvancılık Sürü Takip ve Sağlık Kaydı

Bingöl Üniversitesi · Bilgisayar Uygulamaları I · Proje P12

C# ve SQL Server tabanlı Windows masaüstü uygulaması. Hayvan kimlik kayıtlarını, aşı/tedavi takvimini ve süt verimini tek sistemde birleştirir; Gemini ile verim analizi yapar ve doğrulanmış sonuçlar için Telegram bildirimi gönderebilir.

## Özellikler

- Kullanıcı girişi, kayıt, oturum ve rol bazlı işlem kontrolü
- Hayvan ekleme, listeleme, küpe numarası ile arama, tür filtreleme, güncelleme ve silme
- Aşı/tedavi ve aşı tekrar/hatırlatma tarihleri
- Süt/verim kayıtları (litre)
- Dönemsel istatistik, grafik ve CSV dışa aktarma
- Gemini analizi, sayısal risk doğrulaması ve Telegram bildirimi
- Türkçe, tutarlı lacivert/yeşil arayüz; kayıt sayısı, klavye ile arama ve tek tıkla tüm kayıtları gösterme

## Teknoloji

| Bileşen | Kullanım |
|---|---|
| C# / Windows Forms | Masaüstü kullanıcı arayüzü |
| Visual Studio | Geliştirme ve Release derleme |
| SQL Server / ADO.NET | Kalıcı veri, parametreli sorgular |
| Newtonsoft.Json | Gemini JSON sonuçlarını ayrıştırma |
| Gemini HTTP API | Yardımcı verim analizi |
| Telegram Bot API | Bildirim |
| Git / GitHub | Sürüm kontrolü ve haftalık teslim |

.NET Framework hedef sürümü, mevcut `HayvancilikSuruTakip.csproj` içerisindeki TargetFrameworkVersion değerine göre kurulur; değişiklik gerekmedikçe mevcut hedef korunur.

## Hızlı kurulum

1. Windows'ta Visual Studio'nun .NET masaüstü geliştirme iş yükünü ve projenin hedef .NET sürümünü kur.
2. SQL Server Express ve SSMS hazırla. Mevcut proje varsayılan olarak `localhost\SQLEXPRESS21` üzerindeki `HayvancilikDB` veritabanını ve Windows tümleşik kimlik doğrulamasını kullanır.
3. Boş veritabanı için güncel, yalnızca şema içeren SQL dosyasını çalıştır. Gerçek üretim verilerini veya kişisel bilgileri paylaşma.
4. `HayvancilikSuruTakip.sln` dosyasını aç. NuGet paketlerini geri yükle, derle ve F5 ile başlat.
5. Kayıt Ol ekranından test kullanıcısı oluştur; yetkili hesabınla giriş yap.
6. Yapay zekâ ve Telegram kullanılacaksa aşağıdaki kullanıcı ortam değişkenlerini tanımla.

Ayrıntılar: [Kurulum yönergesi](Kurulum.md) · [Teknik dokümantasyon](Teknik_Dokumantasyon.md)

## Ortam değişkenleri

| Ad | Açıklama |
|---|---|
| `GEMINI_API_KEY` | Gemini için kişisel API anahtarı |
| `TELEGRAM_BOT_TOKEN` | Telegram bot erişim anahtarı |
| `TELEGRAM_CHAT_ID` | Bildirim alınacak yetkili sohbet kimliği |

Değerler Windows'ta **kullanıcı** ortam değişkeni olarak saklanır. Bu değişkenler Git depo dosyalarına veya örnek SQL verisine yazılmaz. Hafta 14 paketindeki ORTAM_AYARLA.cmd ile değer girişi maskeli yapılabilir. Mevcut değerler boş Enter ile korunur. Anahtarlar daha önce paylaşıldıysa ilgili serviste yenilenmelidir. Ortam değişkenleri gizli değerleri kaynak koddan ayırır ancak Windows'ta tam bir gizli kasa değildir.

## Test

13. haftada hazırlanan 22 birim ve 6 SQL entegrasyon testi, öğrencinin yerel çalıştırmasında bildirildiği üzere 28/28 başarılı oldu. Sonuç dosyası `Hafta13_TestSonuclari.txt` ile saklanır. Bu test sayısı %100 kod kapsamı anlamına gelmez. Her yeni derlemeden sonra otomatik testleri ve kullanıcı akışlarını yeniden kontrol et.

## Dağıtım

14. haftanın DAGITIM_PAKETLE.cmd aracı, mevcut gerçek Visual Studio projesini Release olarak derleyip uygulama EXE'si, gerekli bağımlılıklar ve kurulum dokümanlarını ZIP içine koyar. Güncel şema dosyası ayrıca eklenir. Başka bilgisayarda SQL Server kurulumu, şema ve ortam değişkenleri yapılandırması gerekir.

## Güvenlik ve sınırlar

- SQL sorgularında parametre kullanılır. Windows tümleşik kimlik doğrulaması tercih edilir.
- AI sonucu kesin veteriner teşhisi değildir ve sayısal risk kontrolünden geçirilir.
- Doğrulanmış risk sonucu dışında analiz bildirimi gönderilmemelidir.
- Canlı veritabanı, kişisel hesap bilgileri, bot/API anahtarları ve AI günlükleri GitHub'a eklenmemelidir.
- Hata mesajları ve yeni kurulum koşulları gerçek ortamda doğrulanmalıdır.

**Hafta 14 hedefi:** güncel teknik dokümantasyon, kullanılabilir arayüz ve tekrarlanabilir kurulum.
