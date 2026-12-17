# P12 | Teknik dokümantasyon

## 1. Amaç ve kapsam

Hayvan kimlik, sağlık, aşı/tedavi ve süt verimi kayıtlarını tek masaüstü uygulamasında yönetmek; dönemsel rapor ve açıklanabilir yardımcı AI risk değerlendirmesi üretmek.

## 2. Mimari

C# Windows Forms uygulaması üç mantıksal sorumluluğa ayrılır. Mevcut kodda bazı SQL erişimleri doğrudan form sınıflarında bulunur; tüm veri erişiminin repository'ye taşındığı iddia edilmez.

```mermaid
flowchart TD
    U[Çiftçi / Uzman] --> UI[WinForms ekranları]
    UI --> R[Repository ve iş kuralları]
    UI --> SQL[ADO.NET / SQL Server]
    R --> SQL
    UI --> AI[Gemini API]
    AI --> K[Sayısal risk doğrulama]
    R --> K
    K --> TG[Telegram Bot API]
    SQL --> RAP[Rapor ve CSV]
```

- **Sunum:** Giriş, ana kayıt, aşı/tedavi, verim, AI ve rapor formu.
- **İş kuralları:** Zorunlu alan kontrolü, rol davranışı, aşı tekrar tarihi, verim risk eşikleri ve AI doğrulaması.
- **Veri erişimi:** HayvanRepository, KullaniciRepository, DatabaseConnection ve bazı formlarda SqlConnection/SqlCommand.
- **Dış servis:** Gemini ve Telegram HTTP istekleri. API anahtarları kullanıcı ortam değişkenlerinden okunur.

## 3. Modüller

| Modül | Mevcut dosya / sınıf | İşlev |
|---|---|---|
| Giriş ve kayıt | GirisForm, KayitForm, KullaniciRepository, Oturum | Giriş, kayıt, oturum kapatma, yetki |
| Hesap | HesapDegistirForm | Hesap bilgilerini değiştirme |
| Hayvan kimliği | Form1.cs (sınıf btnListele), HayvanRepository | CRUD, küpe arama, tür filtreleme, kayıt sayısı |
| Sağlık | AsiTedaviForm | Aşı ve tedavi, sonraki aşı tarihi, uyarı takvimi |
| Süt verimi | VerimKayitForm | Hayvana bağlı tarih ve süt miktarı kaydı |
| Yapay zekâ | YapayZekaAnalizForm | Verim kaydı analizi, risk ve sayısal doğrulama |
| Raporlama | AnalizRaporForm | Dönemsel istatistik, grafik ve CSV |
| Test | Hafta13IsKurallari, Hafta13_Testleri.cs | İş kuralları, SQL entegrasyonu, regresyon |

KayitForm, HesapDegistirForm, VerimKayitForm ve kullanıcı repository'sinin güncel iç kaynakları bu pakette yoktur. Tablo ve sınıf ayrıntıları gerçek proje üzerinden teyit edilmelidir.

## 4. Veri modeli

```mermaid
erDiagram
    HAYVANLAR ||--o{ ASIKAYITLARI : "aşı"
    HAYVANLAR ||--o{ SAGLIKKAYITLARI : "tedavi"
    HAYVANLAR ||--o{ VERIMKAYITLARI : "verim"
    HAYVANLAR {
        int HayvanID PK
        string KupeNo
        string HayvanAdi
        string Tur
        string Cinsiyet
    }
    ASIKAYITLARI {
        int HayvanID FK
        string AsiAdi
        date UygulamaTarihi
        date SonrakiAsiTarihi
        int TekrarAraligiGun
        int HatirlatmaGun
    }
    SAGLIKKAYITLARI {
        int HayvanID FK
        date KayitTarihi
        string Tedavi
    }
    VERIMKAYITLARI {
        int VerimID PK
        int HayvanID FK
        date Tarih
        decimal SutMiktari
    }
```

Şema, mevcut form sorgularından görülen alanları özetler; gerçek SQL veri tiplerinin uzunlukları, diğer kimlik alanları, uyarı/kullanıcı tabloları ve kısıtlar güncel SQL şemasında doğrulanır. HayvanID ilişkisi verim, aşı ve tedavi kayıtlarının doğru hayvana bağlanmasını sağlar.

## 5. İş kuralları

- Ana formda Uzman rolü ekle/güncelle/sil düğmelerini devre dışı bırakır. Veri katmanındaki yetki kontrolleri ayrıca değerlendirilmelidir.
- Aşı tekrar günü sıfırsa sonraki tarih yoktur; pozitifse tarih + gün sayısı.
- AI analizi için en az 7 farklı günlük verim kaydı gerekir. Eksik, negatif, tekrarlı tarih ve geçersiz ortalama reddedilir.
- Son yedi farklı kayıt içindeki ilk beş miktarın ortalaması referans alınır; en son ölçümle karşılaştırılır.
- Verim düşüşü (%) = (referans ortalama - son ölçüm) / referans ortalama × 100.
- Risk: %10'un altı DÜŞÜK; %10–%30 arası (30 hariç) ORTA; %30 ve üzeri YÜKSEK.
- AI sonucu geçerli JSON ve tanımlı risk içermelidir. Telegram gönderme yetkisi yalnızca hesaplanan risk ile AI riski eşleştiğinde açılır.
- Tarih aralığına göre raporlarda toplam/ortalama verim ve sağlık/aşı sayıları hesaplanır; ilgili sorgulardan grafik ve CSV üretilir.

## 6. API entegrasyonu

| Servis | Uygulamadaki işlem | Yapılandırma |
|---|---|---|
| Gemini | HTTPS POST, generativelanguage.googleapis.com v1beta/models/...:generateContent; kodda gemini-3.5-flash-lite | GEMINI_API_KEY |
| Telegram | HTTPS POST/HTTP istekleri, api.telegram.org bot sendMessage | TELEGRAM_BOT_TOKEN, TELEGRAM_CHAT_ID |

Gemini, tarih ve süt miktarı bilgisinden Türkçe analiz/öneri içeren JSON üretir. Modelin gerçek erişilebilirliği zamanla değişebilir. Başarısız istekler kullanıcıya hata olarak gösterilir. AI kesin veteriner teşhisi değildir. Telegram bildiriminde doğrulanmış analiz veya aşı hatırlatması kullanılabilir. Bu servislerin anahtarlarını veya kullanıcı verisini dokümantasyona yazma.

## 7. Erişilebilirlik ve arayüz

Lacivert zemin, zümrüt yeşili eylem düğmeleri, açık gri arka plan, okunaklı Segoe UI ve düzenli tablolar. 14. haftada ana forma Tümünü Göster düğmesi, Enter ile arama, varsayılan Tümü filtresi, görünen kayıt sayısı, Türkçe kolon başlıkları ve AccessibleName etiketleri eklendi. Önceki Aşı/Tedavi, AI ve giriş tasarımları korunur; AnalizRaporForm değiştirilmez.

## 8. Test ve güvenlik

13. hafta otomatik testleri yerel çalıştırmada öğrenci tarafından 28 PASS olarak bildirilmiştir: 22 birim, 6 entegrasyon. 14. hafta değişiklikleri sonrası yeniden test gereklidir. Test sayısı kod kapsamı yüzdesi değildir.

- Parametreli SQL sorguları ve Windows tümleşik güvenlik kullanımı.
- Anahtarların kullanıcı ortam değişkenlerine ayrılması; kaynak dosyada gerçek anahtar yazılmaması.
- Git depo ve dağıtım dosyalarında temel gizli değer desenlerini tarama. Bu tarama tüm gizli bilgi türlerini veya Git geçmişini garanti etmez.
- API anahtarları, canlı yedekler, kullanıcı bilgileri ve AI_Kullanim_Gunlugu.txt paylaşılmamalı.
- Temiz ortamda Release çalıştırma ve bütün fonksiyonları tekrar doğrulama.
