<img width="1487" height="843" alt="image" src="https://github.com/user-attachments/assets/3a76daa1-1ebe-4c8d-a145-01a08b164b6d" /><img width="1487" height="843" alt="image" src="https://github.com/user-attachments/assets/29ce108a-ff6b-4c0d-9d4f-cdbfa5ca2bd5" /># Görev ve Proje Takip Uygulaması

Nesne Yönelimli Programlama Dönem Ödevi kapsamında geliştirilen C# konsol uygulamasıdır.

## Seçilen Konu
Görev ve Proje Takip Uygulaması — Bir yazılım ekibinin tek bir projedeki iş kalemlerini (`Gorev`, `HataKaydi`, `Arastirma`) çalışanlara atamasını, tamamlamasını, aramasını ve geciken işleri raporlamasını sağlayan konsol uygulaması.

## Grup Üyeleri
* Muhammet Resul Kaya — Öğrenci No: `251109011` — GitHub: `muhammetresulkaya` (Bireysel çalışma)

## Çalıştırma Adımları
1. Depoyu bilgisayarına klonla veya indir:
   ```bash
git clone [https://github.com/muhammetresulkaya/Task-Tracking-Application.git](https://github.com/muhammetresulkaya/Task-Tracking-Application.git)
```
2. `GorevTakipUygulamasi.slnx` dosyasını Visual Studio ile aç (veya proje klasöründe komut satırı aç).
3. .NET 8 veya üzeri SDK ile uygulamayı çalıştır:
dotnet run --project GorevTakipUygulamasi

## Sınıfların Kısa Açıklaması
* **IsKalemi** (`abstract`, `IAranabilir`): Ortak iş kalemi özelliklerini (`Id`, `Baslik`, `Aciklama`, `OlusturmaTarihi`, `Durum`, `AtananCalisan`), `TeslimSuresiGun()` soyut metodunu, `SonTarih` ve `GeciktiMi()` kontrolünü ve arama eşleşmesini barındırır.
* **Gorev**: Öncelik seviyesine (`1` düşük: 14 gün, `2` orta: 7 gün, `3` yüksek: 3 gün) göre teslim süresini belirleyen iş kalemi alt sınıfıdır.
* **HataKaydi**: Kritik olma durumuna göre (`kritikse 1 gün, değilse 3 gün`) teslim süresini hesaplayan iş kalemi alt sınıfıdır.
* **Arastirma**: Konu bilgisi içeren ve teslim süresi `14` gün olan iş kalemi alt sınıfıdır.
* **Calisan** (`IAranabilir`): Çalışan bilgilerini (`Id`, `AdSoyad`, `Unvan`) ve yalnızca okunabilir atanan işler listesini tutar.
* **IsDurumu** (`enum`): İş kaleminin durumunu `Yapilacak`, `DevamEdiyor` ve `Tamamlandi` olarak tanımlar.
* **IAranabilir**: Metin araması için `bool Eslesir(string metin)` metodunu tanımlar.
* **GecersizIslemException**: İş kuralları ihlallerinde fırlatılan özel hata sınıfıdır.
* **Proje**: Çalışan ve iş kalemi listelerini yönetir; ekleme, arama, atama, tamamlama ve geciken iş raporu metotlarını içerir.
* **Program**: Konsol menüsünü, kullanıcı girişlerini ve `try-catch` ile hata yakalama akışını yönetir.
## Görev Dağılımı
* **Muhammet Resul Kaya (`251109011`)**: Projenin tamamı (sınıf hiyerarşisi, kapsülleme, iş kuralları, `GecersizIslemException`, konsol menüsü, raporlama ve Git/GitHub yönetimi).
