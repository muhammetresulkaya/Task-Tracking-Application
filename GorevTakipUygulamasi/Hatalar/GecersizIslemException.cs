using System;

namespace GorevTakipUygulamasi.Hatalar
{
    public class GecersizIslemException : Exception
    {
        public GecersizIslemException(string mesaj) : base(mesaj)
        {
        }
    }
}