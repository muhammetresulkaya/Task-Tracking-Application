using System;
using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller
{
    public enum IsDurumu
    {
        Yapilacak,
        DevamEdiyor,
        Tamamlandi
    }

    public abstract class IsKalemi : IAranabilir
    {
        private static int _sayac = 0;

        private string _baslik = string.Empty;
        private string _aciklama = string.Empty;

        public int Id { get; }

        public string Baslik
        {
            get => _baslik;
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Başlık boş olamaz.");
                _baslik = value.Trim();
            }
        }

        public string Aciklama
        {
            get => _aciklama;
            protected set => _aciklama = value?.Trim() ?? string.Empty;
        }

        public DateTime OlusturmaTarihi { get; }
        public IsDurumu Durum { get; protected set; }
        public Calisan? AtananCalisan { get; protected set; }

        protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
        {
            Id = ++_sayac;
            Baslik = baslik;
            Aciklama = aciklama;
            OlusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
            Durum = IsDurumu.Yapilacak;
        }

        public abstract int TeslimSuresiGun();

        public DateTime SonTarih => OlusturmaTarihi.AddDays(TeslimSuresiGun());

        public bool GeciktiMi()
        {
            return Durum != IsDurumu.Tamamlandi && DateTime.Now > SonTarih;
        }

        public void CalisanaAta(Calisan calisan)
        {
            if (Durum == IsDurumu.Tamamlandi)
                throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");

            AtananCalisan = calisan;
            Durum = IsDurumu.DevamEdiyor;
        }

        public void Tamamla()
        {
            if (AtananCalisan == null)
                throw new GecersizIslemException("Atanmamış bir iş tamamlanamaz.");

            if (Durum == IsDurumu.Tamamlandi)
                throw new GecersizIslemException("Bu iş zaten tamamlanmış.");

            Durum = IsDurumu.Tamamlandi;
        }

        public virtual bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                return false;

            return Baslik.Contains(metin, StringComparison.OrdinalIgnoreCase) ||
                   Aciklama.Contains(metin, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            string calisanAd = AtananCalisan != null ? AtananCalisan.AdSoyad : "Atanmadı";
            return $"#{Id} | {GetType().Name} | {Baslik} | Durum: {Durum} | Çalışan: {calisanAd} | Son Tarih: {SonTarih:dd.MM.yyyy}";
        }
    }
}