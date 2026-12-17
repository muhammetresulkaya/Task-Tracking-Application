using System;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller
{
    public enum OncelikSeviyesi
    {
        Dusuk = 1,
        Orta = 2,
        Yuksek = 3
    }

    public class Gorev : IsKalemi
    {
        public OncelikSeviyesi Oncelik { get; }

        public Gorev(string baslik, string aciklama, OncelikSeviyesi oncelik, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            if (!Enum.IsDefined(typeof(OncelikSeviyesi), oncelik))
                throw new GecersizIslemException("Geçersiz öncelik seviyesi.");

            Oncelik = oncelik;
        }

        public override int TeslimSuresiGun()
        {
            return Oncelik switch
            {
                OncelikSeviyesi.Yuksek => 3,
                OncelikSeviyesi.Orta => 7,
                OncelikSeviyesi.Dusuk => 14,
                _ => 14
            };
        }

        public override bool Eslesir(string metin)
        {
            if (base.Eslesir(metin))
                return true;

            if (string.IsNullOrWhiteSpace(metin))
                return false;

            return Oncelik.ToString().Contains(metin, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Öncelik: {Oncelik} | Süre: {TeslimSuresiGun()} gün";
        }
    }
}