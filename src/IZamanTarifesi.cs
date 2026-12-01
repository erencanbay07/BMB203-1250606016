using System;

namespace BMB203_1250606016
{
    /// <summary>
    /// Kayıt zamanına göre uygulanacak dinamik fiyatlandırma stratejilerini tanımlayan arayüz.
    /// </summary>
    public interface IZamanTarifesi
    {
        string TarifeAdi { get; }
        decimal CarpanHesapla(DateTime islemZamani);
    }
}