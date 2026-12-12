using System;
using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller
{
    public enum OncelikSeviyesi
    {
        Dusuk = 1,
        Orta = 2,
        Yuksek = 3
    }

    public class Gorev : IAranabilir
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public OncelikSeviyesi Oncelik { get; set; }
        public bool TamamlandiMi { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }

        public Gorev(int id, string baslik, string aciklama, OncelikSeviyesi oncelik)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new GecersizIslemException("Görev başlığı boş bırakılamaz.");

            Id = id;
            Baslik = baslik.Trim();
            Aciklama = aciklama?.Trim() ?? string.Empty;
            Oncelik = oncelik;
            TamamlandiMi = false;
            OlusturulmaTarihi = DateTime.Now;
        }

        public void Tamamla()
        {
            if (TamamlandiMi)
                throw new GecersizIslemException("Bu görev zaten tamamlanmış.");

            TamamlandiMi = true;
        }

        public bool EslesiyorMu(string anahtarKelime)
        {
            if (string.IsNullOrWhiteSpace(anahtarKelime))
                return false;

            return Baslik.Contains(anahtarKelime, StringComparison.OrdinalIgnoreCase) ||
                   Aciklama.Contains(anahtarKelime, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            string durum = TamamlandiMi ? "[X]" : "[ ]";
            return $"{durum} #{Id} | {Baslik} (Öncelik: {Oncelik}) - {Aciklama}";
        }
    }
}