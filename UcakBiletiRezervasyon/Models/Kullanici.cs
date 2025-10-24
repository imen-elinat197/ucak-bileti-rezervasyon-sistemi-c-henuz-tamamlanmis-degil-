using System;

namespace UcakBiletiRezervasyon.Models
{
    public abstract class Kullanici
    {
        // Ortak özellikler
        public string Ad { get; set; }
        public string Eposta { get; set; }
        public string Sifre { get; set; }

        // Giriş işlemi
        public virtual bool GirisYap(string eposta, string sifre)
        {
            return (Eposta == eposta && Sifre == sifre);
        }

        // Çıkış işlemi
        public virtual void CikisYap()
        {
            Console.WriteLine("Sistemden çıkış yapıldı.");
        }

        // Soyut metotlar – alt sınıflarda doldurulacak
        public abstract void UcusAra();
        public abstract void RezervasyonOlustur();
        public abstract void RezervasyonIptalEt();
        public abstract void RezervasyonListele();
    }

}
