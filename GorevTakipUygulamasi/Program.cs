using System;
using System.Collections.Generic;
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
            GorevServisi gorevServisi = new GorevServisi();

            bool calisiyor = true;
            while (calisiyor)
            {
                Console.Clear();
                Console.WriteLine("=== GÖREV TAKİP UYGULAMASI ===");
                Console.WriteLine("1. Görev Ekle");
                Console.WriteLine("2. Görevleri Listele");
                Console.WriteLine("3. Görev Tamamla");
                Console.WriteLine("4. Görev Sil");
                Console.WriteLine("5. Görev Ara");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            Console.Write("Görev başlığı: ");
                            string baslik = Console.ReadLine() ?? string.Empty;

                            Console.Write("Görev açıklaması: ");
                            string aciklama = Console.ReadLine() ?? string.Empty;

                            Console.WriteLine("Öncelik seçin (0: Düşük, 1: Orta, 2: Yüksek): ");
                            string oncelikGiris = Console.ReadLine() ?? "1";
                            if (!int.TryParse(oncelikGiris, out int oncelikDeger) ||
                                !Enum.IsDefined(typeof(OncelikSeviyesi), oncelikDeger))
                            {
                                throw new GecersizIslemException("Geçersiz öncelik değeri girdiniz.");
                            }

                            OncelikSeviyesi oncelik = (OncelikSeviyesi)oncelikDeger;
                            Gorev eklenen = gorevServisi.GorevEkle(baslik, aciklama, oncelik);
                            Console.WriteLine($"Görev eklendi (#{eklenen.Id} - {eklenen.Baslik}).");
                            break;

                        case "2":
                            List<Gorev> gorevler = gorevServisi.TumGorevleriGetir();
                            if (gorevler.Count == 0)
                            {
                                Console.WriteLine("Kayıtlı görev bulunmuyor.");
                            }
                            else
                            {
                                foreach (var g in gorevler)
                                {
                                    string durum = g.TamamlandiMi ? "[Tamamlandı]" : "[Bekliyor]";
                                    Console.WriteLine($"#{g.Id} | {durum} | Öncelik: {g.Oncelik} | {g.Baslik} - {g.Aciklama}");
                                }
                            }
                            break;

                        case "3":
                            Console.Write("Tamamlanacak görev ID: ");
                            if (!int.TryParse(Console.ReadLine(), out int tamamId))
                            {
                                throw new GecersizIslemException("Geçerli bir sayısal ID girin.");
                            }

                            gorevServisi.GorevTamamla(tamamId);
                            Console.WriteLine($"#{tamamId} numaralı görev tamamlandı olarak işaretlendi.");
                            break;

                        case "4":
                            Console.Write("Silinecek görev ID: ");
                            if (!int.TryParse(Console.ReadLine(), out int silId))
                            {
                                throw new GecersizIslemException("Geçerli bir sayısal ID girin.");
                            }

                            gorevServisi.GorevSil(silId);
                            Console.WriteLine($"#{silId} numaralı görev silindi.");
                            break;

                        case "5":
                            Console.Write("Aranacak kelime: ");
                            string kelime = Console.ReadLine() ?? string.Empty;
                            List<Gorev> bulunanlar = gorevServisi.GorevAra(kelime);

                            if (bulunanlar.Count == 0)
                            {
                                Console.WriteLine("Eşleşen görev bulunamadı.");
                            }
                            else
                            {
                                foreach (var g in bulunanlar)
                                {
                                    string durum = g.TamamlandiMi ? "[Tamamlandı]" : "[Bekliyor]";
                                    Console.WriteLine($"#{g.Id} | {durum} | Öncelik: {g.Oncelik} | {g.Baslik} - {g.Aciklama}");
                                }
                            }
                            break;

                        case "0":
                            calisiyor = false;
                            Console.WriteLine("Çıkış yapılıyor...");
                            break;

                        default:
                            Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    Console.WriteLine($"İşlem Hatası: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Beklenmeyen Hata: {ex.Message}");
                }

                if (calisiyor)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                    Console.ReadKey();
                }
            }
        }
    }
}