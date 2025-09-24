using System;
using System.Collections.Generic;

// 1. Class & Object
public class Cucian
{
    // 3. Encapsulation & Data Hiding
    private string jenis;
    private double berat;
    private double hargaPerKg;

    // 2. Constructor
    public Cucian(string jenis, double berat, double hargaPerKg)
    {
        this.jenis = jenis;
        this.berat = berat;
        this.hargaPerKg = hargaPerKg;
    }

    // Getter & Setter
    public string Jenis
    {
        get { return jenis; }
        set { jenis = value; }
    }

    public double Berat
    {
        get { return berat; }
        set { berat = value; }
    }

    public double HargaPerKg
    {
        get { return hargaPerKg; }
        set { hargaPerKg = value; }
    }

    // 5. Polymorphism (Overloading)
    public void CetakInfo()
    {
        Console.WriteLine($"{jenis} - {berat} kg x Rp{hargaPerKg}/kg");
    }

    public void CetakInfo(bool lengkap)
    {
        if (lengkap)
            Console.WriteLine($"Jenis Cucian: {jenis}, Berat: {berat} kg, Harga per Kg: Rp{hargaPerKg}, Total: Rp{berat * hargaPerKg}");
        else
            Console.WriteLine($"{jenis} - Rp{berat * hargaPerKg}");
    }
}

// 4. Inheritance
public class PegawaiLaundry : Cucian
{
    public string NamaPegawai { get; set; }

    public PegawaiLaundry(string jenis, double berat, double hargaPerKg, string namaPegawai)
        : base(jenis, berat, hargaPerKg)
    {
        NamaPegawai = namaPegawai;
    }

    // 5. Polymorphism (Overriding)
    public override string ToString()
    {
        return $"Pegawai {NamaPegawai} sedang mencatat cucian {Jenis} seberat {Berat} kg dengan biaya Rp{Berat * HargaPerKg}";
    }
}

// 6. Composition
public class Laundry
{
    public string NamaLaundry { get; set; }
    private List<Cucian> daftarCucian;
    private List<PegawaiLaundry> daftarPegawai;

    public Laundry(string namaLaundry)
    {
        NamaLaundry = namaLaundry;
        daftarCucian = new List<Cucian>();
        daftarPegawai = new List<PegawaiLaundry>();
    }

    public void TambahCucian(Cucian c)
    {
        daftarCucian.Add(c);
    }

    public void TambahPegawai(PegawaiLaundry p)
    {
        daftarPegawai.Add(p);
    }

    public void TampilkanSemua()
    {
        Console.WriteLine($"\n=== {NamaLaundry} ===");
        Console.WriteLine("Daftar Cucian:");
        foreach (var c in daftarCucian)
        {
            c.CetakInfo();
        }

        Console.WriteLine("\nDaftar Pegawai:");
        foreach (var pegawai in daftarPegawai)
        {
            Console.WriteLine(pegawai);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Membuat Laundry
        Laundry laundry = new Laundry("Fresh & Clean Laundry");

        // Membuat Cucian
        Cucian baju = new Cucian("Baju", 5, 8000);
        Cucian selimut = new Cucian("Selimut", 2, 15000);

        // Membuat Pegawai Laundry
        PegawaiLaundry pegawai1 = new PegawaiLaundry("Handuk", 3, 7000, "Andi");
        PegawaiLaundry pegawai2 = new PegawaiLaundry("Karpet", 1, 25000, "Rina");

        // Tambahkan ke Laundry
        laundry.TambahCucian(baju);
        laundry.TambahCucian(selimut);
        laundry.TambahPegawai(pegawai1);
        laundry.TambahPegawai(pegawai2);

        // Tampilkan Semua
        laundry.TampilkanSemua();

        // Contoh Overloading
        Console.WriteLine("\nContoh Overloading:");
        baju.CetakInfo(false);
        baju.CetakInfo(true);
    }
}
