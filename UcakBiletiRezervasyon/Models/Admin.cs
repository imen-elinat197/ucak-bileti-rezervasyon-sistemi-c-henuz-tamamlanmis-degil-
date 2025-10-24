using System;
using System.Collections.Generic;

namespace UcakBiletiRezervasyon.Models
{
    public class Admin
    {
        private string KullaniciAdi = "mino";
        private string Sifre = "1234";

        private List<Ucus> UcusListesi = new List<Ucus>();

        public bool GirisYap(string kullaniciAdi, string sifre)
        {
            return (kullaniciAdi == KullaniciAdi && sifre == Sifre);
        }

        public void Menu()
        {
            bool devam = true;

            while (devam)
            {
                Console.Clear();
                Console.WriteLine("=== Admin Paneli ===");
                Console.WriteLine("1 - Uçuş Ekle");
                Console.WriteLine("2 - Uçuş Listele");
                Console.WriteLine("3 - Uçuş Sil");
                Console.WriteLine("4 - Uçuş Güncelle");
                Console.WriteLine("5 - Çıkış");
                Console.Write("\nSeçiminiz: ");
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        UcusEkle();
                        break;
                    case "2":
                        UcusListele();
                        break;
                    case "3":
                        UcusSil();
                        break;
                    case "4":
                        UcusGuncelle();
                        break;
                    case "5":
                        devam = false;
                        Console.WriteLine("Sistemden çıkış yapılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim. Tekrar deneyin.");
                        break;
                }

                if (devam)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                    Console.ReadKey();
                }
            }
        }

        public void UcusEkle()
        {
            Console.Clear();
            Console.WriteLine("=== Yeni Uçuş Ekle ===");

            Ucus ucus = new Ucus();

            Console.Write("Uçuş Numarası: ");
            ucus.UcusNo = Console.ReadLine();

            Console.Write("Kalkış Noktası: ");
            ucus.KalkisYeri = Console.ReadLine();

            Console.Write("Varış Noktası: ");
            ucus.VarisYeri = Console.ReadLine();

            Console.Write("Kalkış Tarihi (yyyy-aa-gg): ");
            ucus.KalkisTarihi = DateTime.Parse(Console.ReadLine());

            Console.Write("Fiyat: ");
            ucus.Fiyat = double.Parse(Console.ReadLine());

            Console.Write("Kapasite: ");
            ucus.Kapasite = int.Parse(Console.ReadLine());

            UcusListesi.Add(ucus);

            Console.WriteLine("\nUçuş başarıyla eklendi.");
        }

        public void UcusListele()
        {
            Console.Clear();
            Console.WriteLine("=== Uçuş Listesi ===");

            if (UcusListesi.Count == 0)
            {
                Console.WriteLine("Henüz eklenmiş uçuş yok.");
                return;
            }

            foreach (var ucus in UcusListesi)
            {
                Console.WriteLine($"[{ucus.UcusNo}] {ucus.KalkisYeri} -> {ucus.VarisYeri} | {ucus.KalkisTarihi.ToShortDateString()} | {ucus.Fiyat} TL | Kapasite: {ucus.Kapasite}");
            }
        }

        public void UcusSil()
        {
            Console.Clear();
            Console.WriteLine("=== Uçuş Sil ===");

            Console.Write("Silmek istediğiniz uçuş numarasını girin: ");
            string silinecekNo = Console.ReadLine();

            Ucus ucus = UcusListesi.Find(u => u.UcusNo == silinecekNo);

            if (ucus != null)
            {
                UcusListesi.Remove(ucus);
                Console.WriteLine("\nUçuş başarıyla silindi.");
            }
            else
            {
                Console.WriteLine("\nUçuş bulunamadı.");
            }
        }

        public void UcusGuncelle()
        {
            Console.Clear();
            Console.WriteLine("=== Uçuş Güncelle ===");

            Console.Write("Güncellenecek uçuş numarasını girin: ");
            string guncellenecekNo = Console.ReadLine();

            Ucus ucus = UcusListesi.Find(u => u.UcusNo == guncellenecekNo);

            if (ucus == null)
            {
                Console.WriteLine("\nUçuş bulunamadı.");
                return;
            }

            Console.WriteLine("\nYeni bilgileri giriniz (boş bırakmak mevcut değeri korur):");

            Console.Write($"Kalkış Noktası ({ucus.KalkisYeri}): ");
            string kalkis = Console.ReadLine();
            if (!string.IsNullOrEmpty(kalkis)) ucus.KalkisYeri = kalkis;

            Console.Write($"Varış Noktası ({ucus.VarisYeri}): ");
            string varis = Console.ReadLine();
            if (!string.IsNullOrEmpty(varis)) ucus.VarisYeri = varis;

            Console.Write($"Tarih ({ucus.KalkisTarihi.ToShortDateString()}): ");
            string tarih = Console.ReadLine();
            if (!string.IsNullOrEmpty(tarih)) ucus.KalkisTarihi = DateTime.Parse(tarih);

            Console.Write($"Fiyat ({ucus.Fiyat}): ");
            string fiyat = Console.ReadLine();
            if (!string.IsNullOrEmpty(fiyat)) ucus.Fiyat = double.Parse(fiyat);

            Console.Write($"Kapasite ({ucus.Kapasite}): ");
            string kapasite = Console.ReadLine();
            if (!string.IsNullOrEmpty(kapasite)) ucus.Kapasite = int.Parse(kapasite);

            Console.WriteLine("\nUçuş başarıyla güncellendi.");
        }
    }

    public class Ucus
    {
        public string UcusNo { get; set; }
        public string KalkisYeri { get; set; }
        public string VarisYeri { get; set; }
        public DateTime KalkisTarihi { get; set; }
        public double Fiyat { get; set; }
        public int Kapasite { get; set; }
    }
}
