using System;

namespace UcakBiletiRezervasyon.Models
{
    public class Fiyatlandirma
    {
        // Temel bilet fiyatı
        public double TemelFiyat { get; set; }

        // Uçuşa kalan gün sayısı
        public int KalanGun { get; set; }

        // Uçuşun doluluk oranı (0.0 - 1.0 arası)
        public double DolulukOrani { get; set; }

        // Koltuk sınıfı (Ekonomi veya Business)
        public string KoltukSinifi { get; set; }

        // Sezon bilgisi (Yaz, Kis, Bahar, Sonbahar)
        public string Sezon { get; set; }

        // Uygulanan indirim oranı (örneğin %10 için 0.10)
        public double IndirimOrani { get; set; }

        // Hesaplanan nihai fiyat
        public double Hesapla()
        {
            double fiyat = TemelFiyat;

            // Uçuşa kalan gün sayısı (yaklaştıkça fiyat artar)
            if (KalanGun <= 7)
                fiyat *= 1.2; // son hafta
            else if (KalanGun <= 30)
                fiyat *= 1.1; // son ay

            // Doluluk oranı (doluluk arttıkça fiyat yükselir)
            if (DolulukOrani >= 0.8)
                fiyat *= 1.25;
            else if (DolulukOrani >= 0.5)
                fiyat *= 1.10;

            // Koltuk sınıfı farkı
            if (KoltukSinifi != null && KoltukSinifi.ToLower() == "business")
                fiyat *= 1.5;

            // Sezon farkı
            if (Sezon != null && Sezon.ToLower() == "yaz")
                fiyat *= 1.2;
            else if (Sezon != null && Sezon.ToLower() == "kis")
                fiyat *= 0.9;

            // İndirim uygulanır
            if (IndirimOrani > 0 && IndirimOrani <= 1)
                fiyat -= fiyat * IndirimOrani;

            return Math.Round(fiyat, 2);
        }

    }
}
