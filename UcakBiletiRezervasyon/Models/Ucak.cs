using System;

namespace UcakBiletiRezervasyon.Models
{
    public class Ucak
    {
        // --- Özellikler (Attributes) ---
        public string UcakNo { get; set; }              // Benzersiz uçak numarası
        public string Marka { get; set; }               // Uçağın markası (örnek: Boeing)
        public string Model { get; set; }               // Model (örnek: 737 MAX)
        public int Kapasite { get; set; }               // Toplam koltuk sayısı
        public int BosKoltukSayisi { get; set; }        // Boş koltuk sayısı
        public string Durum { get; set; }               // "Aktif", "Bakımda", "Uçuşta"

        // --- Yapıcı (Constructor) ---
        public Ucak(string ucakNo, string marka, string model, int kapasite)
        {
            UcakNo = ucakNo;
            Marka = marka;
            Model = model;
            Kapasite = kapasite;
            BosKoltukSayisi = kapasite;
            Durum = "Aktif";
        }

        // --- Koltuk rezerve et ---
        public bool KoltukRezerveEt()
        {
            if (Durum != "Aktif")
            {
                Console.WriteLine("Uçak şu anda uygun değil.");
                return false;
            }

            if (BosKoltukSayisi > 0)
            {
                BosKoltukSayisi--;
                return true;
            }
            else
            {
                Console.WriteLine("Uçakta boş koltuk kalmadı!");
                return false;
            }
        }

        // --- Rezervasyon iptal et ---
        public void RezervasyonIptalEt()
        {
            if (BosKoltukSayisi < Kapasite)
                BosKoltukSayisi++;
        }

        // --- Doluluk oranını hesapla ---
        public double DolulukOraniHesapla()
        {
            if (Kapasite == 0) return 0;
            return Math.Round((double)(Kapasite - BosKoltukSayisi) / Kapasite, 2);
        }

        // --- Bilgileri göster ---
        public void UcakBilgisiGoster()
        {
            Console.WriteLine($"Uçak No: {UcakNo} | Marka: {Marka} | Model: {Model} | " +
                              $"Kapasite: {Kapasite} | Boş Koltuk: {BosKoltukSayisi} | Durum: {Durum}");
        }

        // --- Bakım durumu değiştir ---
        public void BakimaAl()
        {
            Durum = "Bakımda";
        }

        public void BakimdanCikar()
        {
            Durum = "Aktif";
        }
    }
}  
