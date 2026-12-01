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
            var kurs = new YuzYuzeKurs("CS101", "C# Programlama", 20, 10, 100m, "A-101");
            decimal ucret = kurs.UcretHesapla(new NormalTarife(), new DateTime(2026, 11, 25, 14, 0, 0));
            Assert.Equal(1250m, ucret);
        }

        [Fact]
        public void OnlineKurs_GeceTarifesi_IndirimlerUygulanmali()
        {
            var kurs = new OnlineKurs("WEB101", "Web Tasarım", 30, 10, 100m, "Zoom");
            decimal ucret = kurs.UcretHesapla(new GeceTarifesi(), new DateTime(2026, 11, 25, 23, 30, 0));
            Assert.Equal(595m, ucret);
        }

        [Fact]
        public void AyniOgrenci_AyniKursa_CiftKayitExceptionFirlatmali()
        {
            var merkez = new KursMerkezi("Test Merkezi");
            var kurs = new OnlineKurs("DB101", "Veritabanı", 10, 8, 100m, "Meet");
            var ogrenci = new Ogrenci("1001", "Eren Canbay", "eren@test.com");

            merkez.KursEkle(kurs);
            merkez.OgrenciEkle(ogrenci);
            merkez.KayitOlustur("1001", "DB101");

            Assert.Throws<CiftKayitException>(() => merkez.KayitOlustur("1001", "DB101"));
        }

        [Fact]
        public void BaslamisKursa_Kayit_KursBasladiExceptionFirlatmali()
        {
            var merkez = new KursMerkezi("Test Merkezi");
            var kurs = new YuzYuzeKurs("ALG101", "Algoritmalar", 10, 8, 100m, "B-102");
            var ogrenci = new Ogrenci("1002", "Ayşe Yılmaz", "ayse@test.com");

            merkez.KursEkle(kurs);
            merkez.OgrenciEkle(ogrenci);
            kurs.KursuBaslat();

            Assert.Throws<KursBasladiException>(() => merkez.KayitOlustur("1002", "ALG101"));
        }
    }
}