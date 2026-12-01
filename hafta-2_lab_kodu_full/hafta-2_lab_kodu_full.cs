using System;
using System.Collections.Generic;

namespace EvCihazlariYonetimSistemi
{
    // 1. Arayüz (Interface) - Ayarlanabilir cihazlar için
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    // 2. Soyut Temel Sınıf (Abstract Base Class)
    public abstract class Cihaz
    {
        public string Ad { get; set; }
        public bool AcikMi { get; protected set; }

        protected Cihaz(string ad)
        {
            Ad = ad;
            AcikMi = false;
        }

        public virtual void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık.");
                return;
            }
            AcikMi = true;
            Console.WriteLine($"{Ad} açıldı.");
        }

        public virtual void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı.");
                return;
            }
            AcikMi = false;
            Console.WriteLine($"{Ad} kapatıldı.");
        }

        // Her alt sınıf kendi durumunu (parlaklık, sıcaklık vb.) gösterecek
        public abstract void DurumGoster();
    }

    // 3. Lamba Sınıfı (Kalıtım + Kapsülleme + IAyarlanabilir)
    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik;

        public int Parlaklik
        {
            get => _parlaklik;
            private set
            {
                if (value < 0)
                    _parlaklik = 0;
                else if (value > 100)
                    _parlaklik = 100;
                else
                    _parlaklik = value;
            }
        }

        public Lamba(string ad, int baslangicParlaklik = 50) : base(ad)
        {
            Parlaklik = baslangicParlaklik;
        }

        public void Ayarla(int deger)
        {
            if (deger < 0 || deger > 100)
            {
                Console.WriteLine("Uyarı: Parlaklık 0 ile 100 arasında olmalıdır. Değer sınıra çekildi.");
            }
            Parlaklik = deger;
            Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        public override void DurumGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[Lamba] {Ad} | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    // 4. Klima Sınıfı (Kalıtım + Kapsülleme + IAyarlanabilir)
    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _sicaklik;

        public int Sicaklik
        {
            get => _sicaklik;
            private set
            {
                if (value < 16)
                    _sicaklik = 16;
                else if (value > 30)
                    _sicaklik = 30;
                else
                    _sicaklik = value;
            }
        }

        public Klima(string ad, int baslangicSicaklik = 22) : base(ad)
        {
            Sicaklik = baslangicSicaklik;
        }

        public void Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
            {
                Console.WriteLine("Uyarı: Sıcaklık 16°C ile 30°C arasında olmalıdır. Değer sınıra çekildi.");
            }
            Sicaklik = deger;
            Console.WriteLine($"{Ad} sıcaklığı {Sicaklik}°C olarak ayarlandı.");
        }

        public override void DurumGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"[Klima] {Ad} | Durum: {durum} | Sıcaklık: {Sicaklik}°C");
        }
    }

    // 5. Güvenlik Sistemi Sınıfı (Sadece Cihaz'dan türer, IAyarlanabilir uygulamaz)
    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(string ad) : base(ad)
        {
        }

        public override void Ac()
        {
            base.Ac();
            if (AcikMi)
                Console.WriteLine($"-> {Ad} devreye alındı. Sensörler aktif.");
        }

        public override void Kapat()
        {
            base.Kapat();
            if (!AcikMi)
                Console.WriteLine($"-> {Ad} devre dışı bırakıldı.");
        }

        public override void DurumGoster()
        {
            string durum = AcikMi ? "Aktif (Kurulu)" : "Pasif (Devre Dışı)";
            Console.WriteLine($"[Güvenlik] {Ad} | Durum: {durum}");
        }
    }

    class Program
    {
        static List<Cihaz> cihazlar = new List<Cihaz>();

        static void Main(string[] args)
        {
            // Başlangıç için örnek cihazlar
            cihazlar.Add(new Lamba("Salon Lambası", 70));
            cihazlar.Add(new Klima("Yatak Odası Kliması", 24));
            cihazlar.Add(new GuvenlikSistemi("Ana Kapı Alarmı"));

            while (true)
            {
                Console.WriteLine("\n=== EV CİHAZLARI YÖNETİM SİSTEMİ ===");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla (Parlaklık / Sıcaklık)");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele();
                        break;
                    case "2":
                        YeniCihazEkle();
                        break;
                    case "3":
                        CihazDurumDegistir(ac: true);
                        break;
                    case "4":
                        CihazDurumDegistir(ac: false);
                        break;
                    case "5":
                        CihazAyarla();
                        break;
                    case "0":
                        Console.WriteLine("Sistemden çıkılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 0-5 arasında bir değer girin.");
                        break;
                }
            }
        }

        static void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz yok.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            for (int i = 0; i < cihazlar.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                cihazlar[i].DurumGoster(); // Polimorfizm: Her cihaz kendi detayını yazar
            }
        }

        static void YeniCihazEkle()
        {
            Console.WriteLine("Eklenecek cihaz türünü seçin:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - Güvenlik Sistemi");
            Console.Write("Tür: ");
            string tur = Console.ReadLine();

            Console.Write("Cihaz adı: ");
            string ad = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Cihaz adı boş olamaz.");
                return;
            }

            switch (tur)
            {
                case "1":
                    cihazlar.Add(new Lamba(ad));
                    Console.WriteLine($"{ad} (Lamba) eklendi.");
                    break;
                case "2":
                    cihazlar.Add(new Klima(ad));
                    Console.WriteLine($"{ad} (Klima) eklendi.");
                    break;
                case "3":
                    cihazlar.Add(new GuvenlikSistemi(ad));
                    Console.WriteLine($"{ad} (Güvenlik Sistemi) eklendi.");
                    break;
                default:
                    Console.WriteLine("Geçersiz cihaz türü.");
                    break;
            }
        }

        static Cihaz CihazSec()
        {
            CihazlariListele();
            if (cihazlar.Count == 0) return null;

            Console.Write("\nİşlem yapılacak cihaz numarası: ");
            if (int.TryParse(Console.ReadLine(), out int numara) && numara >= 1 && numara <= cihazlar.Count)
            {
                return cihazlar[numara - 1];
            }

            Console.WriteLine("Geçersiz cihaz numarası!");
            return null;
        }

        static void CihazDurumDegistir(bool ac)
        {
            Cihaz secilen = CihazSec();
            if (secilen == null) return;

            if (ac)
                secilen.Ac();
            else
                secilen.Kapat();
        }

        static void CihazAyarla()
        {
            Cihaz secilen = CihazSec();
            if (secilen == null) return;

            // Sadece IAyarlanabilir arayüzünü uygulayan cihazlar ayarlanabilir
            if (secilen is IAyarlanabilir ayarlanabilirCihaz)
            {
                if (!secilen.AcikMi)
                {
                    Console.WriteLine($"Uyarı: {secilen.Ad} şu an kapalı. Ayar yapmadan önce cihazı açın.");
                    return;
                }

                if (secilen is Lamba)
                    Console.Write("Yeni parlaklık değeri (0-100): ");
                else if (secilen is Klima)
                    Console.Write("Yeni sıcaklık değeri (16-30): ");
                else
                    Console.Write("Yeni değer: ");

                if (int.TryParse(Console.ReadLine(), out int yeniDeger))
                {
                    ayarlanabilirCihaz.Ayarla(yeniDeger);
                }
                else
                {
                    Console.WriteLine("Geçersiz sayısal değer girdiniz!");
                }
            }
            else
            {
                Console.WriteLine($"{secilen.Ad} ayarlanabilir bir cihaz değildir.");
            }
        }
    }
}