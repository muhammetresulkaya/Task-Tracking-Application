using System;
using System.Collections.Generic;
using System.Linq;
using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller
{
    public class Calisan : IAranabilir
    {
        private static int _sayac = 0;

        private string _adSoyad = string.Empty;
        private string _unvan = string.Empty;
        private readonly List<IsKalemi> _atananIsler = new List<IsKalemi>();

        public int Id { get; }

        public string AdSoyad
        {
            get => _adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Çalışan adı soyadı boş olamaz.");
                _adSoyad = value.Trim();
            }
        }

        public string Unvan
        {
            get => _unvan;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Çalışan unvanı boş olamaz.");
                _unvan = value.Trim();
            }
        }

        public IReadOnlyList<IsKalemi> AtananIsler => _atananIsler.AsReadOnly();

        public int TamamlanmamisIsSayisi => _atananIsler.Count(i => i.Durum != IsDurumu.Tamamlandi);

        public Calisan(string adSoyad, string unvan)
        {
            Id = ++_sayac;
            AdSoyad = adSoyad;
            Unvan = unvan;
        }

        internal void IsEkle(IsKalemi isKalemi)
        {
            if (isKalemi == null)
                throw new GecersizIslemException("İş kalemi boş olamaz.");

            if (!_atananIsler.Contains(isKalemi))
                _atananIsler.Add(isKalemi);
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return false;

            return AdSoyad.Contains(metin, StringComparison.OrdinalIgnoreCase) ||
                   Unvan.Contains(metin, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"#{Id} | {AdSoyad} ({Unvan}) - Aktif İş: {TamamlanmamisIsSayisi}";
        }
    }
}