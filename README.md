# Hayvancılık Sürü Takip ve Sağlık Kaydı

## Projenin Amacı
Hayvanların kimlik, aşı, sağlık ve verim bilgilerinin dijital ortamda kayıt altına alınmasını ve takip edilmesini sağlamak.

## Kullanılacak Teknolojiler
- C#
- Windows Forms
- SQL Server
- Visual Studio

## Proje Modülleri
- Hayvan kayıt ve kimlik yönetimi
- Aşı ve sağlık takibi
- Süt verimi kayıtları
- Uyarı ve hatırlatma sistemi
- Raporlama

## Proje Mimarisi
Katmanlı mimari kullanılacaktır.

- Forms: Kullanıcı arayüzü
- Models: Veri modelleri
- Data: Veritabanı işlemleri
- Services: İş kuralları

## Veritabanı Tabloları
- Hayvanlar
- AsiKayitlari
- VerimKayitlari
- Uyarilar

## Proje Durumu
## Proje Durumu

### 3. Hafta – Proje Kurulumu
- Visual Studio ile C# Windows Forms projesi oluşturuldu.
- Katmanlı mimari ve veritabanı tabloları tasarlandı.
- GitHub deposu oluşturuldu.

### 4. Hafta – Veritabanı İşlemleri
- SQL Server bağlantısı kuruldu.
- Hayvan kayıtlarını listeleme, ekleme, güncelleme ve silme işlemleri geliştirildi.
- Veritabanı SQL dosyası projeye eklendi.

### 5. Hafta – Kullanıcı Yönetimi ve Güvenlik
- Kullanıcı kayıt ve giriş ekranları oluşturuldu.
- PBKDF2-SHA256 ile güvenli parola hashleme eklendi.
- Oturum yönetimi geliştirildi.
- Çiftçi ve Uzman rolleri oluşturuldu.
- Rol bazlı erişim kontrolü uygulandı.
- 5 hatalı girişte 15 dakika hesap kilitleme testi gerçekleştirildi.
- 
- ### 6. Hafta – Hayvan Kimlik Kaydı

- Küpe numarası üzerinden hayvan kaydı arama özelliği geliştirildi.
- Arama ve filtreleme birlikte kullanılabilir hâle getirildi.
- Güncelleme işlemi listede seçilen hayvan kaydına bağlandı.

### 7. Hafta – Aşı ve Tedavi Takvimi

- Aşı ve tedavi takvimi için `AsiTedaviForm` ekranı oluşturuldu.
- Takvim ekranı ana forma bağlandı ve hayvan seçimi eklendi.
- Aşı ve tedavi kayıtlarının listelenmesi sağlandı.

### 8. Hafta – Vize Ara Sürümü

- Vize demosu için hayvan kayıt, listeleme, arama ve güncelleme akışı hazırlandı.
- Windows Forms arayüzü ile SQL Server arasındaki veri akışı dokümante edildi.
- Projenin Release derlemesi alındı ve uygulama masaüstü kısayolundan çalıştırıldı.

### 9. Hafta – Telegram Bildirim Entegrasyonu

- Aşı hatırlatmaları için Telegram botu uygulamaya bağlandı.
- Test bildiriminin Telegram üzerinden ulaştığı doğrulandı.
- Aynı hatırlatmanın tekrar gönderilmesini önlemek için bildirim akışı düzenlendi.

### 10. Hafta – Yapay Zekâ ile Süt Verimi Analizi

- Gemini ile süt verimindeki olağan dışı düşüşleri değerlendiren analiz bileşeni eklendi.
- Analiz sonucu düşük, orta veya yüksek risk olarak sınıflandırıldı ve hesaplanan verim değerleriyle doğrulandı.
- Telegram üzerinden analiz bildirimi test edildi ve yapay zekâ kullanımı `AI_Kullanim_Gunlugu.txt` dosyasına kaydedildi.

### 11. Hafta – Süt ve Verim Kaydı

- Hayvana bağlı süt verimi kayıtları için ekleme, güncelleme ve silme işlemleri geliştirildi.
- Süt miktarı için giriş doğrulaması eklendi.
- Toplam ve ortalama süt verimi hesaplandı.

### 12. Hafta – Analiz Panosu ve Raporlama

- `AnalizRaporForm` ekranında hayvan sayısı, süt verimi ve sağlık/aşı istatistikleri gösterildi.
- Günlük ve hayvan bazlı süt verimi grafikleri ile tarih filtresi eklendi.
- Raporun Excel ile açılabilen CSV biçiminde dışa aktarılması test edildi.

### 13. Hafta – Test ve Hata Ayıklama

- Hayvan kaydı, aşı takvimi ve süt verimi için kontrol edilecek test senaryoları belirlendi.
- MSTest projesi kurulumu ve otomatik testlerin çalıştırılması devam ediyor.

### 14. Hafta – Dokümantasyon ve Dağıtım Hazırlığı

- README'deki haftalık ilerleme bölümü güncellendi.
- Kurulum adımları, veritabanı yapılandırması ve ortam değişkenleri için teknik dokümantasyon hazırlanacak.
- Arayüz ve temiz kurulum kontrolleri dağıtım öncesinde yapılacak.

**Güncel Durum** — Aşı takvimi, Telegram bildirimleri, süt verimi analizi, süt kayıtları ve raporlama modülleri geliştirildi. Otomatik testler ve dağıtım hazırlıkları devam ediyor.

**Güncel Durum:** 14. hafta geliştirmeleri tamamlandı. Son güvenlik kontrolleri ve raporlama aşamasındadır.
