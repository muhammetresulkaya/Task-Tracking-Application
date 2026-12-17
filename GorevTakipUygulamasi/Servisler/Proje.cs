using System;
using System.Collections.Generic;
using System.Linq;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;

namespace GorevTakipUygulamasi.Servisler
{
    public class Proje
    {
        private string _ad = string.Empty;
        private readonly List<Calisan> _calisanlar = new List<Calisan>();
        private readonly List<IsKalemi> _isKalemleri = new List<IsKalemi>();

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new GecersizIslemException("Proje adı boş olamaz.");
                _ad = value.Trim();
            }
        }

        public IReadOnlyList<Calisan> Calisanlar => _calisanlar.AsReadOnly();
        public IReadOnlyList<IsKalemi> IsKalemleri => _isKalemleri.AsReadOnly();

        public Proje(string ad)
        {
            Ad = ad;
        }

        public Calisan CalisanEkle(string adSoyad, string unvan)
        {
            var calisan = new Calisan(adSoyad, unvan);
            _calisanlar.Add(calisan);
            return calisan;
        }

        public IsKalemi IsKalemiEkle(IsKalemi isKalemi)
        {
            if (isKalemi == null)
                throw new GecersizIslemException("Eklenecek iş kalemi boş olamaz.");

            _isKalemleri.Add(isKalemi);
            return isKalemi;
        }

        public List<object> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new GecersizIslemException("Arama metni boş olamaz.");

            var sonuclar = new List<object>();

            foreach (var calisan in _calisanlar.Where(c => c.Eslesir(metin)))
            {
                sonuclar.Add(calisan);
            }

            foreach (var isKalemi in _isKalemleri.Where(i => i.Eslesir(metin)))
            {
                sonuclar.Add(isKalemi);
            }

            return sonuclar;
        }

        public void Ata(int isId, int calisanId)
        {
            var isKalemi = _isKalemleri.FirstOrDefault(i => i.Id == isId);
            if (isKalemi == null)
                throw new GecersizIslemException($"#{isId} ID'li iş kalemi bulunamadı.");

            var calisan = _calisanlar.FirstOrDefault(c => c.Id == calisanId);
            if (calisan == null)
                throw new GecersizIslemException($"#{calisanId} ID'li çalışan bulunamadı.");

            if (isKalemi.Durum == IsDurumu.Tamamlandi)
                throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");

            bool zatenBuCalisanaAtanmis = isKalemi.AtananCalisan?.Id == calisan.Id;
            if (!zatenBuCalisanaAtanmis && calisan.TamamlanmamisIsSayisi >= 5)
                throw new GecersizIslemException("Bir çalışanın aynı anda en fazla 5 tamamlanmamış işi olabilir.");

            isKalemi.CalisanaAta(calisan);
            calisan.IsEkle(isKalemi);
        }

        public void Tamamla(int isId)
        {
            var isKalemi = _isKalemleri.FirstOrDefault(i => i.Id == isId);
            if (isKalemi == null)
                throw new GecersizIslemException($"#{isId} ID'li iş kalemi bulunamadı.");

            isKalemi.Tamamla();
        }

        public List<IsKalemi> GecikenleriGetir()
        {
            return _isKalemleri
                .Where(i => i.GeciktiMi())
                .OrderBy(i => i.SonTarih)
                .ToList();
        }
    }
}