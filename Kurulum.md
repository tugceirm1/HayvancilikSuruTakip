# P12 | Kurulum ve dağıtım yönergesi

## 1. Gereksinimler

- Windows 10/11 veya projenin hedeflediği uyumlu Windows sürümü.
- Geliştirme için Visual Studio, .NET masaüstü geliştirme iş yükü ve csproj'daki hedef .NET Framework geliştirici paketi.
- Yayımlanmış EXE için ilgili .NET Framework çalışma zamanı (Visual Studio zorunlu değildir).
- SQL Server Express; mevcut bağlantı yerel `SQLEXPRESS21` adlı instance'a yönelir.
- Şema kurulumu ve kontrol için SQL Server Management Studio (SSMS).
- Gemini/Telegram için ağ erişimi ve kişisel servis bilgileri.

## 2. SQL Server ve güncel şema

1. SQL Server Express kurulumunda isimli instance olarak `SQLEXPRESS21` kullan. Farklı bir instance kullanıyorsan uygulamanın tüm bağlantı metinlerini gerçek sunucu adına göre yapılandır; tek bir formu değiştirmek yetmez.
2. SSMS'de Windows Authentication ile `localhost\SQLEXPRESS21` sunucusuna bağlan.
3. Temiz bilgisayarda `HayvancilikDB` yoksa oluştur. Var olan bir veritabanını silme veya üzerine yazma.
4. Güncel şema-only SQL dosyasını inceleyip yalnızca boş test veritabanında çalıştır. İlişkiler, indeksler ve varsayılan/kısıt değerleri korunmalıdır.
5. En az Hayvanlar, AsiKayitlari, SaglikKayitlari, VerimKayitlari ve kullanıcı yönetiminde kullanılan tabloların mevcut olduğunu kontrol et.
6. Uygulamanın eriştiği Windows hesabının gerekli SELECT/INSERT/UPDATE/DELETE yetkilerini kontrollü biçimde sağla. Sırf çalıştırmak için herkese yönetici yetkisi verme.

Canlı veritabanından güncel şema alma yönergesi dağıtım paketindeki Veritabani/SQL_SEMA_ALMA.txt dosyasındadır. Kaynak projedeki SQL dosyası eski olabilir; gerçek şema ile karşılaştırılmalıdır. Kayıtları, parolaları veya gizli anahtarları taşıyan veri yedeğini teslim dosyasına koyma.

## 3. Kaynak projeyi çalıştırma

1. Kaynak çözümü yerel klasöre al; `HayvancilikSuruTakip.sln` dosyasını aç.
2. NuGet paketlerini geri yükle (Newtonsoft.Json dahil mevcut projede tanımlanan bağımlılıklar).
3. Üst menüden Derle > Çözümü Temizle ve Derle > Çözümü Yeniden Derle.
4. F5 ile başlat; Kayıt Ol ekranından test hesabı oluştur veya yetkili test hesabı ile giriş yap.
5. Bir test hayvanı ekle, filtrele, verim ve sağlık işlemlerini dene.

## 4. Gizli ayarların tanımlanması

Uygulama Gemini ve Telegram değişkenlerini `EnvironmentVariableTarget.User` ile okur. Sistem düzeyine yazmak yerine Windows kullanıcı düzeyinde aşağıdaki isimleri oluştur:

- GEMINI_API_KEY
- TELEGRAM_BOT_TOKEN
- TELEGRAM_CHAT_ID

Hafta 14 paketinde ORTAM_AYARLA.cmd çalıştırılabilir. Anahtarları ekrana veya günlük dosyasına yazdırmaz; mevcut ayarı değiştirmek istemiyorsan boş Enter'a bas. İstersen Windows aramasında "Hesabınız için ortam değişkenlerini düzenleyin" ekranından da tanımlayabilirsin. CMD komutuna açık anahtar yazmak komut geçmişinde kalabileceğinden tercih edilmez. Uygulamayı yeniden aç.

Botun sahibinin izniyle yalnızca kendi test sohbetine bildirim gönder. API erişimi, model erişilebilirliği ve bot izinleri ayrı çalışma koşullarıdır; değişkenin tanımlı olması bunların başarıyla çalıştığını tek başına kanıtlamaz.

## 5. Release dağıtım

**Geliştirici bilgisayarında:** Önce VS'yi kaydet/kapat. Hafta 14 paketindeki ORTAM_KONTROL.cmd ile hazırlığı kontrol et. DAGITIM_PAKETLE.cmd, Visual Studio MSBuild ile Release derler; masaüstünde tarihli P12_Release_... klasörü ve aynı adlı ZIP üretir. EXE tek başına taşınmaz; DLL ve config dosyaları da korunur.

**Hedef bilgisayarda:**

1. Release ZIP'i ayıkla. Uygulama klasörünü bütünüyle koru.
2. Uygun .NET Framework çalışma zamanının ve SQL Server'ın kurulu olduğunu doğrula.
3. Boş HayvancilikDB üzerinde güncel şemayı kur.
4. Gerekliyse ORTAM_AYARLA.cmd ile servis ayarlarını kullanıcı düzeyinde gir.
5. Uygulama/HayvancilikSuruTakip.exe dosyasına çift tıkla.
6. Giriş, hayvan listesi, aşı/tedavi, verim, rapor ve isteğe bağlı dış servisleri test et.

SQL şeması henüz eklenmediyse ZIP bir uygulama dağıtım paketi olup kendiliğinden boş veritabanı oluşturmaz. Kurulum raporundaki uyarıyı kapatmak için güncel şemayı alıp paketlemeyi yeniden çalıştır.

## 6. Sorun giderme

| Belirti | Kontrol |
|---|---|
| Eski arayüz açılıyor | Gerçek .csproj klasörüne yeni Form1 dosyalarının kopyalandığını kontrol et; Clean/Rebuild yap. |
| SQL bağlantısı başarısız | SQL hizmetini, SQLEXPRESS21 instance adını, HayvancilikDB ve Windows yetkisini kontrol et. |
| EXE açılmıyor | Doğru .NET çalışma zamanını ve ZIP içindeki tüm DLL/config dosyalarını kontrol et. |
| Gemini hata veriyor | Kullanıcı ortam değişkeni, internet, kota ve kodda kullanılan model erişimini kontrol et. |
| Telegram mesajı gelmiyor | Bot/sohbet izinleri, ağ erişimi ve sayısal risk doğrulaması. |
| MSBuild bulunamadı | Visual Studio'da .NET masaüstü geliştirme iş yükünün kurulu olduğunu kontrol et. |

## 7. Temiz ortam doğrulama

İkinci Windows bilgisayarı veya izole test ortamında yukarıdaki adımları baştan uygula. Ekran görüntülerini, derleme/kurulum raporunu ve gerçek sonuçları kaydet. Çalışmamış bir adımı başarılı olarak işaretleme.
