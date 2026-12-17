using System;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller
{
    public class Arastirma : IsKalemi
    {
        private string _konu = string.Empty;

        public string Konu
        {
            get => _konu;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Araştırma konusu boş olamaz.");
                _konu = value.Trim();
            }
        }

        public Arastirma(string baslik, string aciklama, string konu, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            Konu = konu;
        }

        public override int TeslimSuresiGun()
        {
            return 14;
        }

        public override bool Eslesir(string metin)
        {
            if (base.Eslesir(metin))
                return true;

            if (string.IsNullOrWhiteSpace(metin))
                return false;

            return Konu.Contains(metin, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Konu: {Konu} | Süre: {TeslimSuresiGun()} gün";
        }
    }
}