# Sürüm Notları

## Yapılan Güncellemeler (v2.0)
- **Open Library API & Spotify Tarzı Arama**: Ücretsiz Open Library API (`openlibrary.org/search.json`) entegre edildi. Aynı kitabın farklı baskılarının tekrar etmemesi için benzersiz (tekil) sonuç filtrelemesi eklendi. Spotify tarzı koyu tema arama sonuç listesinde kitap adı, yazar adı ve tek tıkla `+ Ekle` butonu yer alır.
- **Karşılama Modülü**: Uygulama açılışında `"Hoş geldiniz"` mesajını gösteren ve 3 saniye sonra otomatik kapanarak ana forma (`MainWindow`) geçen `SplashWindow` eklendi.
- **Doğru Konum & Hava Durumu**: `ipwho.is` (ve macOS `CoreLocation` desteği) ile `open-meteo.com` üzerinden güncel şehir ve sıcaklık gösterimi eklendi.
- **Arka Plan Müziği**: Uygulama açıldığında otomatik olarak döngüde çalan yumuşak ambiyans müziği (`Assets/bgm.wav`) eklendi; pencere kapatıldığında müzik otomatik durdurulur.
- **Logo Tasarımı**: Başlık alanına özel vektörel açık kitap logosu eklendi.
- **Buton Renkleri**: `Ekle` (yeşil `#10B981`), `Ödünç Ver / İade Et` (kehribar `#F59E0B`) ve `Sil` (kırmızı `#EF4444`) butonları mavi arka planla uyumlu renklerle güncellendi.
- **Görünüm**: Form arka planı mavi (`#1E3A8A`), başlık metni beyaz olarak ayarlandı.
- **OOP Kitap Modeli & Arayüz**: `KutuphaneOgesi` ve `Kitap` sınıfları ile kitap ekleme, ödünç/iade ve silme işlevleri oluşturuldu.
