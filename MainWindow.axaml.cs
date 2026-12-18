using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using KutuphaneApp.Models;

namespace KutuphaneApp;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<KutuphaneOgesi> _kitaplar = new();
    private CancellationTokenSource? _muzikCts;
    private Process? _muzikSureci;

    public MainWindow()
    {
        InitializeComponent();
        LstKitaplar.ItemsSource = _kitaplar;
        ArkaPlanMuziginiBaslat();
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
}
