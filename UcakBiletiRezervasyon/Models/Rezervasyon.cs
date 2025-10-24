using System;

namespace UcakBiletiRezervasyon.Models
{
    public class Rezervasyon
    {
        // Rezervasyonu yapan müşteri adı
        public string MusteriAdi { get; set; }

        // Rezervasyona ait uçuş numarası
        public string UcusNo { get; set; }

        // Seçilen koltuk sınıfı (Ekonomi / Business)
        public string KoltukSinifi { get; set; }

        // Toplam fiyat
        public double Fiyat { get; set; }

        // Rezervasyonun oluşturulma tarihi
        public DateTime Tarih { get; set; }

        // Rezervasyon durumu (aktif, iptal edilmiş vb.)
        public string Durum { get; set; } = "Aktif";

        // Rezervasyon bilgilerini ekrana yazdıran yardımcı metot
        public void BilgileriGoster()
        {
            Console.WriteLine($"Müşteri: {MusteriAdi} | Uçuş: {UcusNo} | Sınıf: {KoltukSinifi} | " +
                              $"Fiyat: {Fiyat} TL | Tarih: {Tarih.ToShortDateString()} | Durum: {Durum}");
        }
    }
}
