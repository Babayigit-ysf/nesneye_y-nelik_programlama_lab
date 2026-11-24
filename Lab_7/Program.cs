using System;

class Motor
{
    public string MotorTipi { get; set; }
    public int GucHP { get; set; }

    public Motor(string motorTipi, int gucHP)
    {
        this.MotorTipi = motorTipi;
        this.GucHP = gucHP;
    }

    public void Atesle()
    {
        Console.WriteLine(">> {0} motoru devreye girdi | Guc: {1} HP", MotorTipi, GucHP);
    }
}

class Araba
{
    public string Marka { get; set; }

    // Composition iliskisi: Araba sinifi kendi icinde bir Motor nesnesi barindirir
    private readonly Motor _motor;

    public Araba(string marka, string motorTipi, int gucHP)
    {
        this.Marka = marka;
        _motor = new Motor(motorTipi, gucHP);
    }

    public void Calistir()
    {
        Console.WriteLine("[{0}] arac calistiriliyor...", Marka);
        _motor.Atesle();
    }

    public void BilgileriYazdir()
    {
        Console.WriteLine("--- Arac Bilgileri ---");
        Console.WriteLine("Marka       : " + Marka);
        Console.WriteLine("Motor Tipi  : " + _motor.MotorTipi);
        Console.WriteLine("Beygir Gucu : " + _motor.GucHP + " HP");
    }
}

class Program
{
    static void Main(string[] args)
    {
        var arac = new Araba("BMW", "N20", 245);

        arac.BilgileriYazdir();
        Console.WriteLine();
        arac.Calistir();
    }
}