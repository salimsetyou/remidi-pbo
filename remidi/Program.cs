using System;
using System.Collections.Generic;
abstract class TiketBioskop
{
    private string namaPenonton;
    private string idBooking;
    private string judulFilm;
    public string NamaPenonton
    {
        get { return namaPenonton; }
        set { namaPenonton = value; }
    }
    public string IdBooking
    {
        get { return idBooking; }
        set { idBooking = value; }
    }
    public string JudulFilm
    {
        get { return judulFilm; }
        set { judulFilm = value; }
    }
    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {NamaPenonton} | ID: {IdBooking} | Film: {JudulFilm}");
    }
    public abstract int HitungTotalHarga(int jumlahTiket);
}
class TiketReguler : TiketBioskop
{
    public int HargaTiket { get; set; }
    public override int HitungTotalHarga(int jumlahTiket)
    {
        return jumlahTiket * HargaTiket;
    }
}
class TiketPremiere : TiketBioskop
{
    public int HargaTiket { get; set; }
    public int BiayaLounge { get; set; }
    public override int HitungTotalHarga(int jumlahTiket)
    {
        return (jumlahTiket * HargaTiket) + BiayaLounge;
    }
}
class RiwayatNonton
{
    public string JenisStudio { get; set; }
    public int JumlahTiket { get; set; }
    public string TanggalNonton { get; set; }
    private List<RiwayatNonton> riwayat = new List<RiwayatNonton>();
    public void TambahRiwayat(string jenisStudio, int jumlahTiket, string tanggal)
    {
        riwayat.Add(new RiwayatNonton
        {
            JenisStudio = jenisStudio,
            JumlahTiket = jumlahTiket,
            TanggalNonton = tanggal
        });
    }
    public void CetakRiwayat()
    {
        foreach (var r in riwayat)
        {
            Console.WriteLine($"{r.JenisStudio} | {r.JumlahTiket} tiket | {r.TanggalNonton}");
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        TiketPremiere tiket = new TiketPremiere
        {
            NamaPenonton = "Andi",
            IdBooking = "BKS02",
            JudulFilm = "Spider-Man",
            HargaTiket = 80000,
            BiayaLounge = 10000
        };
        tiket.TampilInfo();
        int total = tiket.HitungTotalHarga(3);
        Console.WriteLine($"Total: Rp {total}");

        RiwayatNonton riwayat = new RiwayatNonton();
        riwayat.TambahRiwayat("Premiere", 3, "12-10-2025");
        riwayat.CetakRiwayat();
    }
}
