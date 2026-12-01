# Kurs Merkezi Yönetim Sistemi (BMB203-1250606016)

Bu proje, **BMB203 Nesne Yönelimli Programlama** dersi kapsamında C# (.NET 8) kullanılarak geliştirilmiş bir **Kurs Merkezi Yönetim Sistemi** uygulamasıdır. Sistem; farklı kurs türlerinin yönetimini, dinamik zaman tarifesi stratejilerini ve iş kurallarına dayalı özel istisna (exception) kontrollerini nesne yönelimli tasarım prensiplerine uygun olarak uygular.

---

## Mimari ve Tasarım Desenleri

* **Kalıtım (Inheritance) ve Çok Biçimlilik (Polymorphism):** Soyut `Kurs` temel sınıfından türetilen `YuzYuzeKurs`, `OnlineKurs` ve `HibritKurs` sınıfları, kendi kurs türlerine özgü maliyet/indirim kurallarını `UcretHesapla` metodunu ezerek (`override`) uygular.
* **Strateji Tasarım Deseni (Strategy Pattern):** `IZamanTarifesi` arayüzü ve bunu uygulayan `NormalTarife` (%0), `GeceTarifesi` (%30 indirim) ve `HaftaSonuTarifesi` (%30 artış) sınıfları sayesinde kayıt anındaki fiyatlandırma politikası çalışma zamanında dinamik olarak değiştirilebilir.
* **Sınıf Değişmezleri ve Özel İstisnalar (Custom Exceptions):**
  * Kurs kapasitesi **1 ile 50** arasında sınırlandırılmıştır.
  * Kurs süresi en az **7 saat** olmalıdır.
  * Aynı öğrencinin aynı kursa mükerrer kaydı `CiftKayitException` ile engellenir.
  * Durumu `Basladi` olan kurslara yeni öğrenci kaydı `KursBasladiException` ile engellenir.

---

## Proje Dizin Yapısı

```text
BMB203-1250606016/
├── src/
│   ├── BMB203_1250606016.csproj
│   ├── Program.cs                 # Uçtan uca demo senaryosu ve istisna testleri
│   ├── KursMerkezi.cs             # Ana yönetici/servis sınıfı
│   ├── Kurs.cs                    # Soyut temel kurs sınıfı
│   ├── YuzYuzeKurs.cs             # Yüz yüze kurs (+250 TL materyal ücreti)
│   ├── OnlineKurs.cs              # Online kurs (%15 dijital indirim)
│   ├── HibritKurs.cs              # Hibrit kurs (+100 TL altyapı payı)
│   ├── Ogrenci.cs                 # Öğrenci model sınıfı
│   ├── Kayit.cs                   # Kayıt ve finansal işlem modeli
│   ├── KursDurumu.cs              # Kurs yaşam döngüsü durumları (Enum)
│   ├── IZamanTarifesi.cs          # Tarife stratejisi arayüzü
│   ├── NormalTarife.cs            # Standart tarife (1.0x)
│   ├── GeceTarifesi.cs            # Gece tarifesi (0.70x)
│   ├── HaftaSonuTarifesi.cs       # Hafta sonu tarifesi (1.30x)
│   ├── CiftKayitException.cs      # Mükerrer kayıt özel istisnası
│   └── KursBasladiException.cs    # Başlamış kursa kayıt özel istisnası
├── tests/
│   ├── tests.csproj               # xUnit birim test projesi
│   └── UnitTest1.cs               # İş kuralları ve tarife hesaplama testleri
├── .gitignore
└── README.md