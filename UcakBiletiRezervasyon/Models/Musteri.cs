using System;
using System.Collections.Generic;

namespace UcakBiletiRezervasyon.Models
{
    public class Musteri : Kullanici
    {
        // Admin tarafından oluşturulan uçuş listesi
        private List<Ucus> UcusListesi;

        // Müşterinin kendi rezervasyon kayıtları
        private List<Rezervasyon> Rezervasyonlar = new List<Rezervasyon>();

        public Musteri(List<Ucus> ucusListesi)
        {
            UcusListesi = ucusListesi;
        }

        // --- 1) Uçuş arama ---
        public override void UcusAra()
        {
            Console.Clear();
            Console.WriteLine("=== Uçuş Arama ===");

            Console.Write("Kalkış yeri: ");
            string kalkis = Console.ReadLine();

            Console.Write("Varış yeri: ");
            string varis = Console.ReadLine();

            Console.Write("Kalkış tarihi (yyyy-aa-gg): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime tarih))
            {
                Console.WriteLine("Geçersiz tarih formatı.");
                return;
            }

            var bulunanlar = UcusListesi.FindAll(u =>
                u.KalkisYeri.Equals(kalkis, StringComparison.OrdinalIgnoreCase) &&
                u.VarisYeri.Equals(varis, StringComparison.OrdinalIgnoreCase) &&
                u.KalkisTarihi.Date == tarih.Date
            );

            if (bulunanlar.Count == 0)
            {
                Console.WriteLine("\nUygun uçuş bulunamadı.");
                return;
            }

            Console.WriteLine("\nBulunan uçuşlar:");
            foreach (var ucus in bulunanlar)
            {
                Console.WriteLine($"[{ucus.UcusNo}] {ucus.KalkisYeri} -> {ucus.VarisYeri} | {ucus.KalkisTarihi.ToShortDateString()} | {ucus.Fiyat} TL");
            }
        }

        // --- 2) Rezervasyon oluşturma ---
        public override void RezervasyonOlustur()
        {
            Console.Clear();
            Console.WriteLine("=== Rezervasyon Oluştur ===");

            Console.Write("Uçuş numarasını girin: ");
            string ucusNo = Console.ReadLine();

            var secilenUcus = UcusListesi.Find(u => u.UcusNo == ucusNo);
            if (secilenUcus == null)
            {
                Console.WriteLine("Uçuş bulunamadı.");
                return;
            }

            Console.Write("Koltuk sınıfı (Ekonomi/Business): ");
            string sinif = Console.ReadLine();

            // Fiyat hesaplama
            Fiyatlandirma fiyat = new Fiyatlandirma
            {
                TemelFiyat = secilenUcus.Fiyat,
                KalanGun = (secilenUcus.KalkisTarihi - DateTime.Now).Days,
                DolulukOrani = 0.5,
                KoltukSinifi = sinif,
                Sezon = "Yaz",
                IndirimOrani = 0
            };

            double sonFiyat = fiyat.Hesapla();

            Console.WriteLine($"Toplam fiyat: {sonFiyat} TL");
            Console.Write("Rezervasyonu onaylıyor musunuz? (E/H): ");
            string onay = Console.ReadLine();

            if (onay.ToUpper() == "E")
            {
                Rezervasyon rezervasyon = new Rezervasyon
                {
                    MusteriAdi = Ad,
                    UcusNo = ucusNo,
                    KoltukSinifi = sinif,
                    Fiyat = sonFiyat,
                    Tarih = DateTime.Now
                };

                Rezervasyonlar.Add(rezervasyon);
                Console.WriteLine("\nRezervasyon başarıyla oluşturuldu.");
            }
            else
            {
                Console.WriteLine("\nRezervasyon iptal edildi.");
            }
        }

        // --- 3) Rezervasyon listeleme ---
        public override void RezervasyonListele()
        {
            Console.Clear();
            Console.WriteLine("=== Rezervasyonlarım ===");

            if (Rezervasyonlar.Count == 0)
            {
                Console.WriteLine("Henüz rezervasyonunuz yok.");
                return;
            }

            foreach (var r in Rezervasyonlar)
            {
                r.BilgileriGoster();
            }
        }

        // --- 4) Rezervasyon iptal etme ---
        public override void RezervasyonIptalEt()
        {
            Console.Clear();
            Console.WriteLine("=== Rezervasyon İptali ===");

            Console.Write("İptal etmek istediğiniz uçuş numarasını girin: ");
            string ucusNo = Console.ReadLine();

            var rezervasyon = Rezervasyonlar.Find(r => r.UcusNo == ucusNo);
            if (rezervasyon != null)
            {
                rezervasyon.Durum = "İptal Edildi";
                Console.WriteLine("Rezervasyon başarıyla iptal edildi.");
            }
            else
            {
                Console.WriteLine("Rezervasyon bulunamadı.");
            }
        }
    }
}

