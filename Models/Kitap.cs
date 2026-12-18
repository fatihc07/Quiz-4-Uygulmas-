using System;

namespace KutuphaneApp.Models;

/// <summary>
/// KutuphaneOgesi sınıfından türetilmiş Kitap sınıfı.
/// </summary>
public sealed class Kitap : KutuphaneOgesi
{
    private string _yazarAdi = string.Empty;

    public string YazarAdi
    {
        get => _yazarAdi;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Yazar adı boş olamaz.", nameof(YazarAdi));
            _yazarAdi = value.Trim();
        }
    }

    public string DurumMetni => OduncVerildiMi ? "Ödünç Verildi" : "Mevcut";

    public Kitap(string kitapAdi, string yazarAdi) : base(kitapAdi)
    {
        YazarAdi = yazarAdi;
    }

    public override void DurumDegistir()
    {
        base.DurumDegistir();
    }

    public override string BilgiGetir() => $"{Ad} — {YazarAdi} [{DurumMetni}]";
}
