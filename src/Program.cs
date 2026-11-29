using System;
using System.Text;

namespace BMB203_1250606016
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== KURS MERKEZİ YÖNETİM SİSTEMİ (BMB203-1250606016) ===\n");

            // 1. Kurs Merkezi ve Başlangıç Tarifesi (Normal Tarife)
            var merkez = new KursMerkezi("BMB Akademi Eğitim Merkezi", new NormalTarife());
            Console.WriteLine($"Merkez Oluşturuldu: {merkez.MerkezAdi} | Aktif Tarife: {merkez.AktifTarife.TarifeAdi}\n");

            // 2. Kalıtım Alan Farklı Türlerde Kursların Eklenmesi
            var yuzYuzeKurs = new YuzYuzeKurs("CS101", "Nesne Yönelimli Programlama", kapasite: 2, dersSaati: 14, tabanSaatlikUcret: 150m, sinifKodu: "B-204");
            var onlineKurs = new OnlineKurs("WEB202", "Modern Web Geliştirme", kapasite: 30, dersSaati: 20, tabanSaatlikUcret: 120m, platformAdi: "Zoom Pro");
            var hibritKurs = new HibritKurs("AI303", "Yapay Zeka Temelleri", kapasite: 15, dersSaati: 16, tabanSaatlikUcret: 200m, sinifKodu: "LAB-1", platformAdi: "Microsoft Teams");

            merkez.KursEkle(yuzYuzeKurs);
            merkez.KursEkle(onlineKurs);
            merkez.KursEkle(hibritKurs);

            Console.WriteLine("--- Tanımlı Kurslar ---");
            foreach (var kurs in merkez.Kurslar)
            {
                Console.WriteLine(kurs);
            }
            Console.WriteLine();

            // 3. Öğrencilerin Sisteme Eklenmesi
            var ogr1 = new Ogrenci("2026001", "Eren Canbay", "eren@ornek.edu.tr");
            var ogr2 = new Ogrenci("2026002", "Ayşe Yılmaz", "ayse@ornek.edu.tr");
            var ogr3 = new Ogrenci("2026003", "Mehmet Demir", "mehmet@ornek.edu.tr");

            merkez.OgrenciEkle(ogr1);
            merkez.OgrenciEkle(ogr2);
            merkez.OgrenciEkle(ogr3);

            // 4. Farklı Stratejiler (Tarifeler) ile Kayıt Senaryoları
            Console.WriteLine("--- Kayıt ve Strateji Hesaplamaları ---");

            // Normal Tarife ile Yüz Yüze Kurs Kaydı (14 * 150 * 1.0 + 250 = 2350 TL)
            var kayit1 = merkez.KayitOlustur("2026001", "CS101", new DateTime(2026, 11, 25, 14, 0, 0));
            Console.WriteLine($"[Başarılı] {kayit1}");

            // Gece Tarifesine Geçiş (%30 İndirim - Saat 23:30)
            merkez.TarifeDegistir(new GeceTarifesi());
            // Online Kurs: 20 * 120 * 0.70 * 0.85 = 1428 TL
            var kayit2 = merkez.KayitOlustur("2026002", "WEB202", new DateTime(2026, 11, 25, 23, 30, 0));
            Console.WriteLine($"[Başarılı] {kayit2}");

            // Hafta Sonu Tarifesine Geçiş (%30 Zam - Cumartesi)
            merkez.TarifeDegistir(new HaftaSonuTarifesi());
            // Hibrit Kurs: 16 * 200 * 1.30 + 100 = 4260 TL
            var kayit3 = merkez.KayitOlustur("2026003", "AI303", new DateTime(2026, 11, 28, 11, 0, 0));
            Console.WriteLine($"[Başarılı] {kayit3}\n");

            // 5. İş Kuralları ve Özel İstisna (Exception) Testleri
            Console.WriteLine("--- İş Kuralları ve Özel Hata Kontrolleri ---");

            // Test A: Çift Kayıt Hatası (CiftKayitException)
            try
            {
                merkez.KayitOlustur("2026001", "CS101");
            }
            catch (CiftKayitException ex)
            {
                Console.WriteLine($"[Beklenen Hata - Çift Kayıt]: {ex.Message}");
            }

            // Test B: Kontenjan Dolumu Hatası
            try
            {
                merkez.KayitOlustur("2026002", "CS101"); // 2. kişi yerleşir (kapasite 2/2 olur)
                merkez.KayitOlustur("2026003", "CS101"); // 3. kişi kontenjan hatası alır
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"[Beklenen Hata - Kontenjan]: {ex.Message}");
            }

            // Test C: Başlamış Kursa Kayıt Hatası (KursBasladiException)
            try
            {
                onlineKurs.KursuBaslat();
                merkez.KayitOlustur("2026001", "WEB202");
            }
            catch (KursBasladiException ex)
            {
                Console.WriteLine($"[Beklenen Hata - Kurs Başladı]: {ex.Message}");
            }

            // 6. Raporlama ve Finansal Özet
            Console.WriteLine("\n--- Finansal ve Durum Özeti ---");
            Console.WriteLine($"Toplam Kayıt Sayısı : {merkez.Kayitlar.Count}");
            Console.WriteLine($"Toplam Merkez Geliri: {merkez.ToplamGelirHesapla():C2}");
            Console.WriteLine($"Kayıt Açık Kurslar  : {merkez.MusaitKurslariListele().Count} adet");
        }
    }
}
