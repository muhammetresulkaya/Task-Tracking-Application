using System;

namespace GorevTakipUygulamasi.Modeller
{
    public class HataKaydi : IsKalemi
    {
        public bool KritikMi { get; }

        public HataKaydi(string baslik, string aciklama, bool kritikMi, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            KritikMi = kritikMi;
        }

        public override int TeslimSuresiGun()
        {
            return KritikMi ? 1 : 3;
        }

        public override bool Eslesir(string metin)
        {
            if (base.Eslesir(metin))
                return true;

            if (string.IsNullOrWhiteSpace(metin))
                return false;

            string kritikEtiketi = KritikMi ? "kritik" : "normal";
            return kritikEtiketi.Contains(metin, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            string kritikDurum = KritikMi ? "Kritik (Evet)" : "Kritik (Hayır)";
            return $"{base.ToString()} | {kritikDurum} | Süre: {TeslimSuresiGun()} gün";
        }
    }
}