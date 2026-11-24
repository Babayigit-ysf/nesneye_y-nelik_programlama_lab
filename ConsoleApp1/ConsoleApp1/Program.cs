/*
Console.WriteLine("Adıızı girin");
string ad =Console.ReadLine(); 
Console.WriteLine("Soyadınızı girin");
string soyad = Console.ReadLine();
Console.WriteLine("Yaşınızı girin");
int yas = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Adınız: " + ad +  " Soyadınız: " + soyad + " Yaşınız: " + yas);
*/
/*
Console.WriteLine("------------------------------------");
int x = 10;
int y = x;
x = 45;
Console.WriteLine("x=" + x);
Console.WriteLine("y=" + y);
x = 45;
Console.WriteLine("x=" + x);
Console.WriteLine("y=" + y);
*/
/*
int[] dizi1 = { 1, 2, 3 };
int [] dizi2 = dizi1;
dizi2[0] = 99;
Console.WriteLine("dizi1 = " + dizi1[0]);
Console.WriteLine("dizi2 = " + dizi2[0]);*/
/*
int gun_no = 4;
string gun_adı=gun_no switch
{
   1 => "Pazartesi",
   2 => "Salı",
   3 => "Çarşamba",
   4 => "Perşembe",
   5 => "Cuma",
   6 => "Cumartesi",
   7 => "Pazar",
   _ => "Geçersiz gün numarası"
};
Console.WriteLine("Gün adı: " + gun_adı);*/
/*
for (int i = 1; i <= 10; i++) {

   if (i == 5) {
       break; // Skip the rest of the loop when i is 5
   }
   Console.Write(i+ ",");
}
Console.WriteLine();
string[] citys= {"Ankara", "İstanbul", "İzmir", "Bursa", "Adana"};
foreach (string city in citys)
{
   Console.Write("city="+ city +"/");
}*/
/*
List<string> studentlsit = new List<string>();
studentlsit.Add("Ali");
Console.WriteLine("öğrenci sayısı:" + studentlsit.Count);
studentlsit.Add("Veli");
Console.WriteLine("öğrenci sayısı:" + studentlsit.Count);
studentlsit.AddRange(["ayşe","fatma"]);
Console.WriteLine("öğrenci sayısı:" + studentlsit.Count);
studentlsit.Remove("Veli");
Console.WriteLine("öğrenci sayısı:" + studentlsit.Count);
*/
/*Dictionary<string, int> stoks = new Dictionary<string, int>
{
    ["klavye"] = 32,
    ["mause"]=74,
        ["ekran"]= 12,
};
if (stoks.TryGetValue("klavyei",out int adet))
{
    Console.WriteLine("klavye stokta var adedi:" + adet);
}
else
{
    Console.WriteLine("klavye stokta yok");
}*/
/* Book book1 = new Book();
book1.page = 85;
book1.name = "C# Programlama";
book1.description = "C# Programlama dili ile ilgili temel bilgiler";
book1.yazdır();
class Book
{
    public string name = "";
    public int page;
    public string description = "";
    public void yazdır()
    {
        Console.WriteLine("Kitap Adı: " + name);
        Console.WriteLine("Sayfa Sayısı: " + page);
        Console.WriteLine("Açıklama: " + description);
    }     
};*/
/*
Personal person1 = new Personal();
person1.name = "Ali";
person1.maas = 5000m;
Console.WriteLine("Adı: " + person1.name);
Console.WriteLine("Maaşı: " + person1.maas);


class Personal {
    public string name { get; set; }
    private decimal _maas;
    public decimal maas {
        get {
            return _maas;
        }
         set {
            if( value <= 0) {
                throw new ArgumentException("Maaş negatif olamaz");
            }     
        _maas = value;

        }
    
    }
};*/
/*
using System.Collections.Specialized;

Student student1 = new Student("Ali", 20, "engin");
Student student2 = new Student("Veli", 22);
Student student3 = new Student();
student1.yazdır();
student2.yazdır(); 
student3.yazdır();
class Student {
    public int Age;
    public string Name;
    public string Bolum;
    public Student(string name,int age,string bolum)
    {
        Name = name;
        Age = age;
        Bolum = bolum;
    }
    public Student() { }
    public Student(String name, int age) :this(name, age,"pc enginnering")
    {  
    }
    public void yazdır()
    {
        Console.WriteLine("Adı: " + Name);
        Console.WriteLine("Yaşı: " + Age);
        Console.WriteLine("Bölümü: " + Bolum);
    }   
};*/
/*
List<Ogrenci> ogrenciListesi = [
new Ogrenci("Ali", "Yılmaz", 123),
new Ogrenci("Ayşe", "Demir", 456),
new Ogrenci("Mehmet", "Kaya", 789)
];

foreach (var ogrenci in ogrenciListesi)
{
ogrenci.yazdır();
Console.WriteLine("--------------------");
}

class Ogrenci
{
public string ad { get; set; }
public string soyad { get; set; }
private int _no;
public int No { 
    get=> _no;
    set {
        if (value <= 0)
        {
            throw new ArgumentException("Öğrenci numarası negatif olamaz");
        }
        _no = value;
    }
}
public Ogrenci(string ad, string soyad, int no)
{
    this.ad = ad;
    this.soyad = soyad;
    this.No = no;
}
public void yazdır()
{
    Console.WriteLine("Adı: " + ad);
    Console.WriteLine("Soyadı: " + soyad);
    Console.WriteLine("Nosu: " + _no);
}
};*/
/*
var d = new dikdörtgen(5, 3);
Console.WriteLine(d.alanHesapla());   // 15
Console.WriteLine(d.cevreHesapla());  // 16
d.genişlik = -2;                      // hata fırlatmalı
Console.WriteLine(d.alanHesapla());   // 15
Console.WriteLine(d.cevreHesapla());
class dikdörtgen
{
    private int _uzunluk;
    public int uzunluk
    {
        get => _uzunluk;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Uzunluk negatif olamaz");
            }
            _uzunluk = value;
        }
    }
    private int _genişlik;
    public int genişlik
    {
        get => _genişlik;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Genişlik negatif olamaz");
            }
            _genişlik = value;
        }
    }
    public dikdörtgen(int uzunluk, int genişlik)
    {
        this.uzunluk = uzunluk;
        this.genişlik = genişlik;
    }
    public int alanHesapla()
    {
        return uzunluk * genişlik;
    }
    public int cevreHesapla()
    {
        return 2 * (uzunluk + genişlik);
    }
};*/
/*
var car1 = new Car("Toyota", 12345);
var car2 = new Car("Honda", 67890);
car1.Satıs();
car2.Satıs  ();
Console.WriteLine("Marka: " + car1.Marka + " Seri No: " + car1.seri_no);
Console.WriteLine("Marka: " + car2.Marka + " Seri No: " + car2.seri_no);
Console.WriteLine("Toplam Satış: " + Car.ToplamSatış);

class Car { 
    public string Marka { get; set; }
    public int seri_no { get; set; }
    public Car(string marka, int seri_no) {
        this.Marka = marka;
        this.seri_no = seri_no;
    }
    public static int ToplamSatış { get; private set; }
    public void Satıs()
    {
        ToplamSatış++;
    }

};
*/
/*
var a = new Car("Toyota");

a.sürüs(50);                      // 1. metot
a.sürüs(90, 2.5);                 // 2. metot
a.sürüs("Istanbul", "Bursa");     // 3. metot
class Car { 
public string Marka { get; private set;}
    public  int Km { get; private set;}
    public Car(string marka) {
        Marka = marka;
        Km = 0;
    }
    public void sürüs(int km) {
        Km += km;
        Console.WriteLine($"{Marka}: {km} km gidildi.Toplam: {Km} km"); }
     public void sürüs(int hız,double saat) {
        int km = (int)(hız * saat);
            Km += km;
        Console.WriteLine($"{Marka}: {hız} km/s hızla {saat} saat gidildi.Toplam: {Km} km");
            }
    public void sürüs(string start,string finish){
        int km = 100;
        Km += km;
        Console.WriteLine($"{Marka}: {start} -> {finish} gidildi ({km} km). Toplam: {Km} km");


    }
}*/
/*var d = new Daire(3);
Console.WriteLine(d.Alan);    // 28,2743338823081
Console.WriteLine(d.Cevre);   // 18,84955592153876

d.Yaricap = 5;
Console.WriteLine(d.Alan);    // 78,53981633974483
Console.WriteLine(d.Cevre);   // 31,41592653589793

class Daire
{
    private double _yaricap;
    public double Yaricap
    {
        get => _yaricap;
        set
        {
            if (value <= 0)
                throw new ArgumentException("yarıçap + olmalı");
            _yaricap = value;
        }
    }

    public Daire(double yaricap)
    {
        Yaricap = yaricap;
    }
    public double Alan => Math.PI * Yaricap * Yaricap;
    public double Cevre => 2 * Math.PI * Yaricap;


}*/
/*using System;
class Program
{
    static void Main(string[] args)
    {
        var cuzdan = new Cuzdan("TR-99", 1000m);

        if (cuzdan.ParaCek("200", out decimal cekilen, out string mesaj))
        {
            Console.WriteLine("Cüzdandan çekilen miktar: " + cekilen);
        }
        else
        {
            Console.WriteLine("Hata: " + mesaj);
        }

        if (!cuzdan.ParaCek("iki yüz", out _, out string hataMesaji))
        {
            Console.WriteLine("Hata: " + hataMesaji);
        }
    }
}

public class Cuzdan
{
    public string CuzdanNo { get; set; }
    public decimal Bakiye { get; private set; }

    public Cuzdan(string cuzdanNo, decimal firstBakiye)
    {
        CuzdanNo = cuzdanNo;
        Bakiye = firstBakiye;
    }

    public bool ParaCek(string girilenTutar, out decimal cekilen, out string bilgiMesaji)
    {
        if (!decimal.TryParse(girilenTutar, out cekilen) || cekilen <= 0)
        {
            bilgiMesaji = "geçerli sayı gir";
            return false;
        }

        if (cekilen > Bakiye)
        {
            bilgiMesaji = "bakiye yetersiz";
            return false;
        }

        Bakiye -= cekilen;
        bilgiMesaji = "işlem ok";
        return true;
    }
}*/
/*using System;
using System.Collections.Generic;

public abstract class LibraryMaterial
{
    public int ID { get; }
    public string Title { get; }

    protected LibraryMaterial(int id, string title)
    {
        if (id <= 0)
        {
            throw new ArgumentException("materyel no 0da buyul olmalı");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("materyele başlık koy amk"); // ; eklendi
        }

        ID = id;
        Title = title;
    }

    public abstract string GetMaterialType();

    public void DisplayInfo()
    {
        Console.WriteLine($"Numara: {ID}");
        Console.WriteLine($"Başlık: {Title}");
        Console.WriteLine($"Tür :{GetMaterialType()}"); // ; eklendi
    }
}

public interface IBorrowable
{
    bool IsBorrowed { get; }
    int LoanPeriodDays { get; }
    DateTime? DueDate { get; }
    void Borrow(DateTime borrowDate);
    void Return(); // Büyük R yapıldı
}

public class Book : LibraryMaterial, IBorrowable
{
    public string Author { get; } // Büyük A yapıldı
    public bool IsBorrowed { get; private set; } // IsBorrwed düzeltildi
    public int LoanPeriodDays => 14;
    public DateTime? DueDate { get; private set; }

    public Book(int id, string title, string author) : base(id, title)
    {
        Author = author;
    }

    public override string GetMaterialType()
    {
        return "Kitap";
    }

    public void Borrow(DateTime borrowDate)
    {
        if (IsBorrowed)
        {
            throw new InvalidOperationException($"{Title} zaten ödünç alınmış.");
        }

        IsBorrowed = true;
        DueDate = borrowDate.AddDays(LoanPeriodDays);
    }

    public void Return()
    {
        if (!IsBorrowed)
        {
            throw new InvalidOperationException($"{Title} zaten kütüphanede.");
        }

        IsBorrowed = false;
        DueDate = null;
    }
} // Fazla süslü parantez temizlendi

public class Dvd : LibraryMaterial, IBorrowable
{
    public int DurationMinutes { get; }
    public bool IsBorrowed { get; private set; }
    public int LoanPeriodDays => 7; // LoanPeriods0 düzeltildi
    public DateTime? DueDate { get; private set; }

    public Dvd(int id, string title, int durationMinutes) : base(id, title)
    {
        DurationMinutes = durationMinutes;
    }

    public override string GetMaterialType()
    {
        return "DVD";
    }

    public void Borrow(DateTime borrowDate)
    {
        if (IsBorrowed)
        {
            throw new InvalidOperationException($"{Title} zaten ödünç alınmış.");
        }

        IsBorrowed = true;
        DueDate = borrowDate.AddDays(LoanPeriodDays);
    }

    public void Return()
    {
        if (!IsBorrowed)
        {
            throw new InvalidOperationException($"{Title} zaten kütüphanede.");
        }

        IsBorrowed = false;
        DueDate = null;
    }
}

public class ReferenceBook : LibraryMaterial
{
    public string ShelfNumber { get; }

    public ReferenceBook(int id, string title, string shelfNumber) : base(id, title) // 'ublic' düzeltildi, mükerrer constructor silindi
    {
        ShelfNumber = shelfNumber;
    }

    public override string GetMaterialType()
    {
        return "Referans Kitabı";
    }
}

public static class Program
{
    public static void Main()
    {
        List<LibraryMaterial> materials = new()
        {
            new Book(1, "NYP", "ozgur can turan"),
            new Dvd(2, "c#", 120), // "barış hoca" string yerine int dk yazıldı
            new ReferenceBook(3, "dildo", "R-102")
        };

        DateTime borrowDate = DateTime.Today;

        foreach (LibraryMaterial material in materials)
        {
            Console.WriteLine("----------------");
            material.DisplayInfo();

            if (material is IBorrowable borrowable)
            {
                try
                {
                    borrowable.Borrow(borrowDate);
                    Console.WriteLine("Ödünç alma başarılı.");
                    Console.WriteLine($"Ödünç süresi: {borrowable.LoanPeriodDays} gün");
                    Console.WriteLine($"Son iade tarihi: {borrowable.DueDate:dd.MM.yyyy}");
                }
                catch (InvalidOperationException exception)
                {
                    Console.WriteLine($"İşlem başarısız: {exception.Message}");
                }
            }
            else
            {
                Console.WriteLine("Bu materyal yalnızca kütüphane içinde kullanılabilir.");
            }
        }
    }
}*/
using System;
using System.Collections.Generic;
public interface IBildirim {
    void Gonder(string alici, string mesaj);
}
public class EPostaBildirimi : IBildirim {
    public void Gonder(string alici, string mesaj) {
        Console.WriteLine($"E POSTA : {alici}:{mesaj}");
    }
}
public class SmsBildirimi : IBildirim
{
    public void Gonder(string alici, string mesaj)
    {
        Console.WriteLine($"Sms : {alici}:{mesaj}");
    }
}
public abstract class BildirimServisi
{

   protected abstract IBildirim BildirimOlustur();
    public void DuyuruYap (string alici,
        string mesaj)
    { IBildirim bildirim = BildirimOlustur ();
    bildirim.Gonder(alici, mesaj.Trim());}
}
public class EpostaServisi : BildirimServisi {
    protected override IBildirim BildirimOlustur() => new EPostaBildirimi();
}
public class SmsServisi : BildirimServisi
{
    protected override IBildirim BildirimOlustur() => new SmsBildirimi();
}
class Program
{
    static void Main(string[] args)
    {
        // 1. E-posta servisini devreye alıyoruz
        BildirimServisi epostaServis = new EpostaServisi();
        epostaServis.DuyuruYap("yusuf@iuc.edu.tr", "  Yarınki Nesne Sınavı saat 14:00'te.  ");

        // 2. SMS servisini devreye alıyoruz
        BildirimServisi smsServis = new SmsServisi();
        smsServis.DuyuruYap("05551234567", "  Sınavda 2 adet basılı kaynak serbesttir.  ");
    }
}