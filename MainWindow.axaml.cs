using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using KutuphaneApp.Models;

namespace KutuphaneApp;

public sealed record ApiKitapSonucu(string KitapAdi, string YazarAdi);

public partial class MainWindow : Window
{
    private readonly ObservableCollection<KutuphaneOgesi> _kitaplar = new();
    private readonly ObservableCollection<ApiKitapSonucu> _apiSonuclari = new();
    private CancellationTokenSource? _muzikCts;
    private CancellationTokenSource? _aramaCts;
    private Process? _muzikSureci;

    public MainWindow()
    {
        InitializeComponent();
        LstKitaplar.ItemsSource = _kitaplar;
        LstApiSonuclari.ItemsSource = _apiSonuclari;
        ArkaPlanMuziginiBaslat();
        _ = HavaDurumunuYukleAsync();
    }

    private async Task<(string sehir, double lat, double lon)?> MacOsKonumAlAsync()
    {
        string helperYolu = Path.Combine(AppContext.BaseDirectory, "Assets", "get_location");
        if (!File.Exists(helperYolu))
            return null;

        try
        {
            var psi = new ProcessStartInfo(helperYolu)
            {
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                UseShellExecute = false
            };
            using var proc = Process.Start(psi);
            if (proc == null)
                return null;

            string cikti = (await proc.StandardOutput.ReadToEndAsync()).Trim();
            await proc.WaitForExitAsync();

            var parcalar = cikti.Split('|');
            if (parcalar.Length == 3 &&
                double.TryParse(parcalar[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double lat) &&
                double.TryParse(parcalar[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
            {
                return (parcalar[0], lat, lon);
            }
        }
        catch
        {
            // Yedek IP konumuna düş
        }

        return null;
    }

    private async Task HavaDurumunuYukleAsync()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };

            string sehir;
            double lat;
            double lon;

            var macKonum = await MacOsKonumAlAsync();
            if (macKonum is { } k)
            {
                sehir = k.sehir;
                lat = k.lat;
                lon = k.lon;
            }
            else
            {
                string konumJson = await http.GetStringAsync("https://ipwho.is/");
                using var konumDoc = JsonDocument.Parse(konumJson);
                sehir = konumDoc.RootElement.GetProperty("region").GetString()
                    ?? konumDoc.RootElement.GetProperty("city").GetString()
                    ?? "Konum";
                lat = konumDoc.RootElement.GetProperty("latitude").GetDouble();
                lon = konumDoc.RootElement.GetProperty("longitude").GetDouble();
            }

            string url = string.Format(
                CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current_weather=true",
                lat, lon);

            string havaJson = await http.GetStringAsync(url);
            using var havaDoc = JsonDocument.Parse(havaJson);
            var current = havaDoc.RootElement.GetProperty("current_weather");
            double sicaklik = current.GetProperty("temperature").GetDouble();
            int kod = current.GetProperty("weathercode").GetInt32();

            string durum = kod switch
            {
                0 => "Açık",
                1 or 2 or 3 => "Parçalı Bulutlu",
                45 or 48 => "Sisli",
                51 or 53 or 55 or 61 or 63 or 65 => "Yağmurlu",
                71 or 73 or 75 => "Karlı",
                95 or 96 or 99 => "Fırtınalı",
                _ => "Bulutlu"
            };

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                TxtHavaDurumu.Text = $"{sehir}: {sicaklik:0.#}°C · {durum}";
            });
        }
        catch
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                TxtHavaDurumu.Text = "Hava durumu alınamadı";
            });
        }
    }

    private void ArkaPlanMuziginiBaslat()
    {
        string bgmYolu = Path.Combine(AppContext.BaseDirectory, "Assets", "bgm.wav");
        if (!File.Exists(bgmYolu))
            return;

        _muzikCts = new CancellationTokenSource();
        CancellationToken token = _muzikCts.Token;

        Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var psi = new ProcessStartInfo("afplay", $"\"{bgmYolu}\"")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    _muzikSureci = Process.Start(psi);
                    if (_muzikSureci != null)
                    {
                        await _muzikSureci.WaitForExitAsync(token);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch
                {
                    break;
                }
            }
        }, token);
    }

    protected override void OnClosed(EventArgs e)
    {
        _muzikCts?.Cancel();
        try
        {
            if (_muzikSureci is { HasExited: false })
                _muzikSureci.Kill();
        }
        catch
        {
            // Yoksay
        }
        base.OnClosed(e);
    }

    private void BtnEkle_Click(object? sender, RoutedEventArgs e)
    {
        UyariGizle();

        string kitapAdi = TxtKitapAdi.Text?.Trim() ?? string.Empty;
        string yazarAdi = TxtYazarAdi.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(kitapAdi) || string.IsNullOrWhiteSpace(yazarAdi))
        {
            UyariGoster("Lütfen hem kitap adını hem de yazar adını girin.");
            return;
        }

        try
        {
            KutuphaneOgesi yeniKitap = new Kitap(kitapAdi, yazarAdi);
            _kitaplar.Add(yeniKitap);

            TxtKitapAdi.Clear();
            TxtYazarAdi.Clear();
            TxtKitapAdi.Focus();
        }
        catch (ArgumentException ex)
        {
            UyariGoster(ex.Message);
        }
    }

    private void BtnDurumDegistir_Click(object? sender, RoutedEventArgs e)
    {
        UyariGizle();

        if (LstKitaplar.SelectedItem is not KutuphaneOgesi seciliKitap)
        {
            UyariGoster("Durumunu değiştirmek için listeden bir kitap seçin.");
            return;
        }

        seciliKitap.DurumDegistir();

        int index = _kitaplar.IndexOf(seciliKitap);
        if (index >= 0)
        {
            _kitaplar[index] = seciliKitap;
            LstKitaplar.SelectedIndex = index;
        }
    }

    private void BtnSil_Click(object? sender, RoutedEventArgs e)
    {
        UyariGizle();

        if (LstKitaplar.SelectedItem is not KutuphaneOgesi seciliKitap)
        {
            UyariGoster("Silmek için listeden bir kitap seçin.");
            return;
        }

        _kitaplar.Remove(seciliKitap);
    }

    private void UyariGoster(string mesaj)
    {
        TxtUyari.Text = mesaj;
        UyariKutusu.IsVisible = true;
    }

    private void UyariGizle()
    {
        UyariKutusu.IsVisible = false;
        TxtUyari.Text = string.Empty;
    }

    private async void TxtApiArama_TextChanged(object? sender, TextChangedEventArgs e)
    {
        _aramaCts?.Cancel();
        _aramaCts = new CancellationTokenSource();
        CancellationToken token = _aramaCts.Token;

        string sorgu = TxtApiArama.Text?.Trim() ?? string.Empty;
        if (sorgu.Length < 2)
        {
            _apiSonuclari.Clear();
            return;
        }

        try
        {
            await Task.Delay(350, token);
            await OpenLibraryAraAsync(token);
        }
        catch (OperationCanceledException)
        {
            // Yeni tuş vuruşu geldi, önceki aramayı iptal et
        }
    }

    private void TxtApiArama_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _aramaCts?.Cancel();
            _ = OpenLibraryAraAsync(CancellationToken.None);
        }
    }

    private void BtnApiAra_Click(object? sender, RoutedEventArgs e)
    {
        _aramaCts?.Cancel();
        _ = OpenLibraryAraAsync(CancellationToken.None);
    }

    private async Task OpenLibraryAraAsync(CancellationToken token)
    {
        UyariGizle();
        string sorgu = TxtApiArama.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(sorgu))
        {
            UyariGoster("Aramak için bir kitap veya yazar adı girin.");
            return;
        }

        BtnApiAra.IsEnabled = false;
        BtnApiAra.Content = "Aranıyor...";
        _apiSonuclari.Clear();

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("KutuphaneApp/2.0 (iletisim@kutuphane.local)");

            string url = $"https://openlibrary.org/search.json?q={Uri.EscapeDataString(sorgu)}&limit=40";
            string json = await http.GetStringAsync(url, token);

            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("docs", out var docs))
            {
                var gorulenler = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var item in docs.EnumerateArray())
                {
                    string baslik = item.TryGetProperty("title", out var t) ? t.GetString()?.Trim() ?? "" : "";
                    if (string.IsNullOrWhiteSpace(baslik))
                        continue;

                    string yazar = "Bilinmeyen Yazar";
                    if (item.TryGetProperty("author_name", out var authors) &&
                        authors.ValueKind == JsonValueKind.Array &&
                        authors.GetArrayLength() > 0)
                    {
                        yazar = authors[0].GetString()?.Trim() ?? yazar;
                    }

                    string anahtar = $"{baslik}|{yazar}";
                    if (!gorulenler.Add(anahtar))
                        continue;

                    _apiSonuclari.Add(new ApiKitapSonucu(baslik, yazar));
                    if (_apiSonuclari.Count >= 15)
                        break;
                }
            }

            if (_apiSonuclari.Count == 0)
            {
                UyariGoster("Aramanızla eşleşen kitap bulunamadı.");
            }
        }
        catch
        {
            UyariGoster("Open Library API'ye bağlanırken bir hata oluştu.");
        }
        finally
        {
            BtnApiAra.IsEnabled = true;
            BtnApiAra.Content = "Ara";
        }
    }

    private void BtnApiSonucEkle_Click(object? sender, RoutedEventArgs e)
    {
        UyariGizle();
        if (sender is Button { Tag: ApiKitapSonucu sonuc })
        {
            _kitaplar.Add(new Kitap(sonuc.KitapAdi, sonuc.YazarAdi));
        }
    }
}
