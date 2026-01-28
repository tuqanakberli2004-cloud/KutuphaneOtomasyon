# Kutuphane — Kısa Proje Dokümantasyonu

## Genel Tanım
Katmanlı mimariyle (UI / BLL / DAL) geliştirilmiş, Microsoft Access veritabanı kullanan C# WinForms kütüphane yönetim uygulaması.

## Mimari (Katmanlar)
- **UI (WinForms)**: Formlar ve kullanıcı etkileşimi.
- **BLL**: İş kuralları (servisler).
- **DAL**: Access ile veri erişimi (OLE DB).

## Temel Özellikler
- Öğrenci ekleme/güncelleme/silme (CRUD).
- Kitap ekleme/güncelleme/silme (CRUD).
- Ödünç verme ve iade işlemleri (tarihsel).
- Öğrencinin aldığı/teslim ettiği kitapların listesi.
- Gecikmiş kitaplar kırmızı, teslim edilmiş kitaplar yeşil, süresi dolmamış (iade bekleyen) kitaplar mavi renkte.
- Kitap takibi: Kitap kodu/adı ile detay bilgi ve geçmiş listeleme.
- Ceza: Geciken her gün için 1 Manat borç (Ogrenciler.Borc alanına yazılır).
- Dashboard: Toplam kitap, ödünçte olan, müsait kitap sayıları için ZedGraph grafik.

## Kullanılan Teknolojiler / Kütüphaneler
- **.NET Framework 4.8** (WinForms)
- **System.Data.OleDb** (Access bağlantısı)
- **ZedGraph** (Grafik)
- **Microsoft.ACE.OLEDB.12.0** (Access sağlayıcısı)

## Veritabanı
- Dosya: **Kutuphane1.accdb**
- Tablolar:
   - **Ogrenciler** (OgrenciID, OgrenciNo, Isim, Soyisim, Bolum, Telefon, Borc)
   - **Kitaplar** (KitapId, KitapKodu, KitabinIsmi, Yazar, Kategori, SayfaSayisi, BasimTarihi, MevcutMu)
   - **Borclar** (BorcId, OgrenciID, KitapID, OduncalmaT, IadeetmeTar, Iadeedildimi)

## Gereksinimler
- Windows
- .NET Framework 4.8 (SDK/Runtime)
- Microsoft Access Database Engine 2010/2016 (ACE OLEDB Provider)

## Çalıştırma (Kısa)
1) **Kutuphane1.accdb** dosyası `Kutuphane.UI` içinde olmalı.
2) Uygulamayı çalıştır:
```powershell
cd "C:\Users\tuqan\OneDrive\Desktop\final projesi Tuqan ve Guluzar\Kutuphane.UI"
dotnet run
```
3) Visual Studio ile de `Kutuphane.UI.sln` açıp `Kutuphane.UI` projesini başlatabilirsiniz.

## Kullanım (Kısa Rehber)
- **Öğrenciler**: Öğrenci ekle/düzenle/sil.
- **Kitaplar**: Kitap ekle/düzenle/sil.
- **Ödünç / İade**: Öğrenci seç → kitap ver → iade et.
- **Kitap Takip**: Kitap seç → geçmişini ve alan/verenleri gör.
- **Dashboard**: Grafik ile kitap istatistiklerini görüntüle.

## Notlar
- Eğer veri gelmiyorsa: `Kutuphane1.accdb` dosyası uygulamanın çalıştığı klasörde olmalı.
- OLE DB hatası varsa: ACE provider yüklenmelidir.
