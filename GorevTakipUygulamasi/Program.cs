using System;
using System.Collections.Generic;
using System.Linq;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;
using GorevTakipUygulamasi.Servisler;

namespace GorevTakipUygulamasi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var proje = new Proje("Görev ve Proje Takip Sistemi");
            OrnekVerileriYukle(proje);

            bool calisiyor = true;
            while (calisiyor)
            {
                Console.Clear();
                Console.WriteLine($"=== {proje.Ad} ===");
                Console.WriteLine("1. Kişi ekle (Çalışan)");
                Console.WriteLine("2. Kayıt ekle (Görev / Hata Kaydı / Araştırma)");
                Console.WriteLine("3. Tümünü listele");
                Console.WriteLine("4. Ara");
                Console.WriteLine("5. Ana işlem 1 (İş Ata)");
                Console.WriteLine("6. Ana işlem 2 (İş Tamamla)");
                Console.WriteLine("7. Rapor (Geciken İşler)");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine()?.Trim();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            KisiEkleMenu(proje);
                            break;
                        case "2":
                            KayitEkleMenu(proje);
                            break;
                        case "3":
                            TumunuListele(proje);
                            break;
                        case "4":
                            AraMenu(proje);
                            break;
                        case "5":
                            IsAtaMenu(proje);
                            break;
                        case "6":
                            IsTamamlaMenu(proje);
                            break;
                        case "7":
                            GecikenleriRaporla(proje);
                            break;
                        case "0":
                            calisiyor = false;
                            Console.WriteLine("Çıkış yapılıyor...");
                            break;
                        default:
                            Console.WriteLine("Geçersiz seçim. Lütfen 0-7 arasında bir değer girin.");
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    Console.WriteLine($"İşlem hatası: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Beklenmeyen hata: {ex.Message}");
                }

                if (calisiyor)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                    Console.ReadKey(true);
                }
            }
        }

        private static void OrnekVerileriYukle(Proje proje)
        {
            var c1 = proje.CalisanEkle("Resul Kaya", "Yazılım Geliştirici");
            var c2 = proje.CalisanEkle("Ahmet Kaya", "Test Mühendisi");

            var is1 = proje.IsKalemiEkle(new Gorev("API Entegrasyonu", "Kullanıcı servisini bağla", OncelikSeviyesi.Yuksek, DateTime.Now.AddDays(-6)));
            var is2 = proje.IsKalemiEkle(new HataKaydi("Giriş Ekranı Hatası", "Boş şifrede null hatası", true, DateTime.Now.AddDays(-3)));
            var is3 = proje.IsKalemiEkle(new Arastirma("Önbellek Stratejisi", "Redis ve bellek içi seçenekleri", "Performans", DateTime.Now.AddDays(-5)));

            proje.Ata(is1.Id, c1.Id);
            proje.Ata(is2.Id, c2.Id);
        }

        private static void KisiEkleMenu(Proje proje)
        {
            Console.Write("Çalışan Ad Soyad: ");
            string adSoyad = Console.ReadLine() ?? string.Empty;

            Console.Write("Unvan: ");
            string unvan = Console.ReadLine() ?? string.Empty;

            var calisan = proje.CalisanEkle(adSoyad, unvan);
            Console.WriteLine($"Çalışan eklendi: {calisan}");
        }

        private static void KayitEkleMenu(Proje proje)
        {
            Console.WriteLine("Tür seçin: 1-Görev, 2-Hata Kaydı, 3-Araştırma");
            Console.Write("Seçim: ");
            string? tur = Console.ReadLine()?.Trim();

            Console.Write("Başlık: ");
            string baslik = Console.ReadLine() ?? string.Empty;

            Console.Write("Açıklama: ");
            string aciklama = Console.ReadLine() ?? string.Empty;

            switch (tur)
            {
                case "1":
                    Console.Write("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
                    int oncelikSayi = TamSayiOku();
                    if (!Enum.IsDefined(typeof(OncelikSeviyesi), oncelikSayi))
                        throw new GecersizIslemException("Öncelik yalnızca 1 (Düşük), 2 (Orta) veya 3 (Yüksek) olabilir.");

                    var oncelik = (OncelikSeviyesi)oncelikSayi;
                    var gorev = proje.IsKalemiEkle(new Gorev(baslik, aciklama, oncelik));
                    Console.WriteLine($"Görev eklendi: {gorev}");
                    break;

                case "2":
                    Console.Write("Kritik mi? (e/h): ");
                    string kritikCevap = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
                    bool kritikMi = kritikCevap == "e" || kritikCevap == "evet" || kritikCevap == "1";
                    var hata = proje.IsKalemiEkle(new HataKaydi(baslik, aciklama, kritikMi));
                    Console.WriteLine($"Hata kaydı eklendi: {hata}");
                    break;

                case "3":
                    Console.Write("Konu: ");
                    string konu = Console.ReadLine() ?? string.Empty;
                    var arastirma = proje.IsKalemiEkle(new Arastirma(baslik, aciklama, konu));
                    Console.WriteLine($"Araştırma eklendi: {arastirma}");
                    break;

                default:
                    throw new GecersizIslemException("Geçersiz kayıt türü seçildi.");
            }
        }

        private static void TumunuListele(Proje proje)
        {
            Console.WriteLine("\n--- ÇALIŞANLAR ---");
            if (proje.Calisanlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı çalışan yok.");
            }
            else
            {
                foreach (var c in proje.Calisanlar)
                {
                    Console.WriteLine(c);
                }
            }

            Console.WriteLine("\n--- İŞ KALEMLERİ ---");
            if (proje.IsKalemleri.Count == 0)
            {
                Console.WriteLine("Kayıtlı iş kalemi yok.");
            }
            else
            {
                List<IsKalemi> tumIsler = proje.IsKalemleri.ToList();
                foreach (var isKalemi in tumIsler)
                {
                    Console.WriteLine(isKalemi);
                }
            }
        }

        private static void AraMenu(Proje proje)
        {
            Console.Write("Aranacak metin (ad, unvan, başlık, açıklama veya detay): ");
            string metin = Console.ReadLine() ?? string.Empty;

            var sonuclar = proje.Ara(metin);
            if (sonuclar.Count == 0)
            {
                Console.WriteLine("Eşleşen kayıt bulunamadı.");
                return;
            }

            Console.WriteLine("\n--- ARAMA SONUÇLARI ---");
            foreach (var item in sonuclar)
            {
                Console.WriteLine(item);
            }
        }

        private static void IsAtaMenu(Proje proje)
        {
            Console.Write("Atanacak İş ID: ");
            int isId = TamSayiOku();

            Console.Write("Hedef Çalışan ID: ");
            int calisanId = TamSayiOku();

            proje.Ata(isId, calisanId);
            Console.WriteLine("İş başarıyla atandı.");
        }

        private static void IsTamamlaMenu(Proje proje)
        {
            Console.Write("Tamamlanacak İş ID: ");
            int isId = TamSayiOku();

            proje.Tamamla(isId);
            Console.WriteLine("İş tamamlandı olarak işaretlendi.");
        }

        private static void GecikenleriRaporla(Proje proje)
        {
            var gecikenler = proje.GecikenleriGetir();
            Console.WriteLine("\n--- GECİKEN İŞ KALEMLERİ RAPORU ---");

            if (gecikenler.Count == 0)
            {
                Console.WriteLine("Geciken iş kalemi bulunmuyor.");
                return;
            }

            foreach (var isKalemi in gecikenler)
            {
                string calisanAd = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.AdSoyad : "Atanmadı";
                int gecikenGun = Math.Max(1, (DateTime.Now.Date - isKalemi.SonTarih.Date).Days);
                Console.WriteLine($"Tür: {isKalemi.GetType().Name} | Başlık: {isKalemi.Baslik} | Son Tarih: {isKalemi.SonTarih:dd.MM.yyyy} ({gecikenGun} gün gecikti) | Atanan: {calisanAd}");
            }
        }

        private static int TamSayiOku()
        {
            string? girdi = Console.ReadLine();
            if (!int.TryParse(girdi, out int sayi))
                throw new GecersizIslemException("Lütfen geçerli bir tam sayı girin.");

            return sayi;
        }
    }
}