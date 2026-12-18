using System;

namespace KutuphaneApp.Models;

/// <summary>
/// Kütüphane öğeleri için temel soyut sınıf (Kalıtım ve Kapsülleme).
/// </summary>
public abstract class KutuphaneOgesi
{
    private string _ad = string.Empty;
    private bool _oduncVerildiMi;

    public string Ad
    {
        get => _ad;
        protected set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Öğe adı boş olamaz.", nameof(Ad));
            _ad = value.Trim();
        }
    }

    public bool OduncVerildiMi
    {
        get => _oduncVerildiMi;
        protected set => _oduncVerildiMi = value;
    }

    protected KutuphaneOgesi(string ad)
    {
        Ad = ad;
        _oduncVerildiMi = false;
    }

    /// <summary>
    /// Öğenin ödünç durumunu değiştiren çok biçimli metot.
    /// </summary>
    public virtual void DurumDegistir()
    {
        OduncVerildiMi = !OduncVerildiMi;
    }

    /// <summary>
    /// Öğe bilgisini döndüren soyut metot (Çok biçimlilik).
    /// </summary>
    public abstract string BilgiGetir();

    public override string ToString() => BilgiGetir();
}
