using System;
using Xunit;
using BMB203_1250606016;

namespace tests
{
    public class KursMerkeziTests
    {
        [Fact]
        public void YuzYuzeKurs_NormalTarife_UcretDogruHesaplanmali()
        {
            // Arrange (10 saat * 100 TL * 1.0 + 250 TL materyal = 1250 TL)
            var kurs = new YuzYuzeKurs("CS101", "C# Programlama", 20, 10, 100m, "A-101");
            var tarife = new NormalTarife();
            var tarih = new DateTime(2026, 11, 25, 14, 0, 0);

            // Act
            decimal ucret = kurs.UcretHesapla(tarife, tarih);

            // Assert
            Assert.Equal(1250m, ucret);
        }

        [Fact]
        public void OnlineKurs_GeceTarifesi_IndirimlerUygulanmali()
        {
            // Arrange (10 saat * 100 TL * 0.70 gece * 0.85 dijital = 595 TL)
            var kurs = new OnlineKurs("WEB101", "Web Tasarım", 30, 10, 100m, "Zoom");
            var tarife = new GeceTarifesi();
            var geceSaati = new DateTime(2026, 11, 25, 23, 30, 0);

            // Act
            decimal ucret = kurs.UcretHesapla(tarife, geceSaati);

            // Assert
            Assert.Equal(595m, ucret);
        }

        [Fact]
        public void HibritKurs_HaftaSonuTarifesi_ZamVeAltyapiPayiEklenmeli()
        {
            // Arrange (10 saat * 100 TL * 1.30 hafta sonu + 100 TL altyapı = 1400 TL)
            var kurs = new HibritKurs("AI101", "Yapay Zeka", 15, 10, 100m, "LAB-1", "Teams");
            var tarife = new HaftaSonuTarifesi();
            var cumartesi = new DateTime(2026, 11, 28, 10, 0, 0);

            // Act
            decimal ucret = kurs.UcretHesapla(tarife, cumartesi);

            // Assert
            Assert.Equal(1400m, ucret);
        }

        [Fact]
        public void AyniOgrenci_AyniKursa_CiftKayitExceptionFirlatmali()
        {
            // Arrange
            var merkez = new KursMerkezi("Test Merkezi");
            var kurs = new OnlineKurs("DB101", "Veritabanı", 10, 8, 100m, "Meet");
            var ogrenci = new Ogrenci("1001", "Eren Canbay", "eren@test.com");

            merkez.KursEkle(kurs);
            merkez.OgrenciEkle(ogrenci);
            merkez.KayitOlustur("1001", "DB101");

            // Act & Assert
            Assert.Throws<CiftKayitException>(() => merkez.KayitOlustur("1001", "DB101"));
        }

        [Fact]
        public void BaslamisKursa_KayitYapilmayaCalisildiginda_KursBasladiExceptionFirlatmali()
        {
            // Arrange
            var merkez = new KursMerkezi("Test Merkezi");
            var kurs = new YuzYuzeKurs("ALG101", "Algoritmalar", 10, 8, 100m, "B-102");
            var ogrenci = new Ogrenci("1002", "Ayşe Yılmaz", "ayse@test.com");

            merkez.KursEkle(kurs);
            merkez.OgrenciEkle(ogrenci);
            kurs.KursuBaslat();

            // Act & Assert
            Assert.Throws<KursBasladiException>(() => merkez.KayitOlustur("1002", "ALG101"));
        }

        [Fact]
        public void KontenjanDoluyken_YeniKayit_InvalidOperationExceptionFirlatmali()
        {
            // Arrange
            var merkez = new KursMerkezi("Test Merkezi");
            var kurs = new OnlineKurs("NET101", ".NET Core", 1, 8, 100m, "Zoom");
            var ogr1 = new Ogrenci("1001", "Ali Veli", "ali@test.com");
            var ogr2 = new Ogrenci("1002", "Zeynep Kaya", "zeynep@test.com");

            merkez.KursEkle(kurs);
            merkez.OgrenciEkle(ogr1);
            merkez.OgrenciEkle(ogr2);
            merkez.KayitOlustur("1001", "NET101");

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => merkez.KayitOlustur("1002", "NET101"));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(51)]
        public void GecersizKapasite_ArgumentOutOfRangeExceptionFirlatmali(int gecersizKapasite)
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new OnlineKurs("ERR101", "Hatalı Kurs", gecersizKapasite, 10, 100m, "Zoom"));
        }

        [Fact]
        public void YediSaattenAzKurs_ArgumentOutOfRangeExceptionFirlatmali()
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new YuzYuzeKurs("ERR102", "Kısa Kurs", 10, 6, 100m, "A-1"));
        }
    }
}