using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;

namespace GorevTakipUygulamasi.Servisler
{
    public class GorevServisi
    {
        private readonly List<Gorev> _gorevler;
        private readonly string _dosyaYolu;
        private int _sonId;

        public GorevServisi(string dosyaAdi = "gorevler.json")
        {
            _dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);
            _gorevler = DosyadanYukle();
            _sonId = _gorevler.Any() ? _gorevler.Max(g => g.Id) : 0;
        }

        public Gorev GorevEkle(string baslik, string aciklama, OncelikSeviyesi oncelik)
        {
            _sonId++;
            var yeniGorev = new Gorev(_sonId, baslik, aciklama, oncelik);
            _gorevler.Add(yeniGorev);
            DosyayaKaydet();
            return yeniGorev;
        }

        public List<Gorev> TumGorevleriGetir()
        {
            return _gorevler
                .OrderBy(g => g.TamamlandiMi)
                .ThenByDescending(g => g.Oncelik)
                .ToList();
        }

        public void GorevTamamla(int id)
        {
            var gorev = GorevBul(id);
            gorev.Tamamla();
            DosyayaKaydet();
        }

        public void GorevSil(int id)
        {
            var gorev = GorevBul(id);
            _gorevler.Remove(gorev);
            DosyayaKaydet();
        }

        public List<Gorev> GorevAra(string anahtarKelime)
        {
            if (string.IsNullOrWhiteSpace(anahtarKelime))
                throw new GecersizIslemException("Arama kelimesi boş olamaz.");

            return _gorevler
                .Where(g => g.EslesiyorMu(anahtarKelime))
                .ToList();
        }

        private Gorev GorevBul(int id)
        {
            var gorev = _gorevler.FirstOrDefault(g => g.Id == id);
            if (gorev == null)
                throw new GecersizIslemException($"#{id} numaralı görev bulunamadı.");

            return gorev;
        }

        private void DosyayaKaydet()
        {
            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_gorevler, secenekler);
            File.WriteAllText(_dosyaYolu, json);
        }

        private List<Gorev> DosyadanYukle()
        {
            if (!File.Exists(_dosyaYolu))
                return new List<Gorev>();

            string json = File.ReadAllText(_dosyaYolu);
            return JsonSerializer.Deserialize<List<Gorev>>(json) ?? new List<Gorev>();
        }
    }
}