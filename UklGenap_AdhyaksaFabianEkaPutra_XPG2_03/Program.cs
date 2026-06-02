List<Stand> datastand = new List<Stand>()
{
    new StandOutdoor("Outdoor - 1", 400000),
    new StandOutdoor("Outdoor - 2", 500000),
    new StandIndoor ("Indoor - 1", 700000),
    new StandIndoor ("Indoor - 2", 800000),
    new StandPremium("Premium - 1", 1800000),
    new StandPremium("Premium - 2", 2000000)
};

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Moklet Expo Management Center ===");
    Console.WriteLine("\nDaftar Stand Tersedia");

    foreach (var stand in datastand)
    {
        stand.DisplayInfo();
    }

    Console.WriteLine("\nPilih Menu");
    Console.WriteLine("1. Sewa Stand \n2. Akhiri Sewa Stand \n3. Keluar");
    Console.Write("Pilihan: ");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Masukan nama stand: ");
        string stand_sewa = Console.ReadLine();

        var cari_stand = datastand.FirstOrDefault(ck => string.Equals(stand_sewa, ck.NamaStand, StringComparison.OrdinalIgnoreCase));

        if (cari_stand == null)
        {
            Console.WriteLine($"Stand dengan nama {stand_sewa} tidak ditemukan ");
        }
        else if (cari_stand.isAvailable)
        {
            Console.Write("\nMasukan Jumlah Hari: ");
            int hari = int.Parse(Console.ReadLine());

            double total_sewa = cari_stand.HitungTotal(hari);
            Console.WriteLine($"Total Biaya: Rp {total_sewa}");
            Console.WriteLine($"\n{stand_sewa} berhasil disewakan selama {hari}");

            cari_stand.UbahStatus();
        }
        else
        {
            Console.WriteLine($"\nStand {stand_sewa} sedang tidak tersedia");
        }
    }
    else if (pilihan == "2")
    {
        Console.WriteLine("\nDaftar stand yang Sedang Disewakan:");
        foreach (var i in datastand)
        {
            if (!i.isAvailable)
            {
                i.DisplayInfo();
            }
        }

        Console.Write("\nMasukan nama stand yang ingin dikembalikan: ");
        string stand_sewa = Console.ReadLine();

        var cari_stand = datastand.FirstOrDefault(ck => string.Equals(stand_sewa, ck.NamaStand, StringComparison.OrdinalIgnoreCase));

        if (cari_stand == null)
        {
            Console.WriteLine($"\nStand dengan nama {stand_sewa} tidak ditemukan");
        }
        else if (!cari_stand.isAvailable)
        {
            cari_stand.UbahStatus();
            Console.WriteLine($"\nSewa stand {cari_stand.NamaStand} berhasil diakhiri");
        }
        else
        {
            Console.WriteLine($"\nStand {stand_sewa} belum disewa");
        }
    }
    else if (pilihan == "3")
    {
        Console.WriteLine("\nTerimakasih....");
        Console.WriteLine("\nTekan ENTER.....");
        Console.ReadLine();
        break;
    }

    else
    {
        Console.WriteLine("\nPilihan Invalid");
    }

    Console.WriteLine("\nTekan ENTER untuk mengulang");
    Console.ReadLine();
}

class Stand
{
    protected string _namaStand;
    protected double _hargaSewaPerHari;
    protected bool _isAvailable;

    public Stand(string nama_Stand, double hargaSewaPerHari)
    {
        _namaStand = nama_Stand;
        _hargaSewaPerHari = hargaSewaPerHari;
        _isAvailable = true;
    }

    public string NamaStand
    {
        get { return _namaStand; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Nama stand tidak boleh kosong");
            }
            else
            {
                _namaStand = value;
            }
        }

    }

    public double HargaSewaPerHari
    {
        get { return _hargaSewaPerHari; }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Harga sewa tidak bisa negetif");
            }
            else
            {
                _hargaSewaPerHari = value;
            }
        }
    }

    public bool isAvailable
    {
        get { return _isAvailable; }
    }

    public void DisplayInfo()
    {
        string status = _isAvailable ? "Tersedia" : "Tidak Tersedia";
        Console.WriteLine($"{_namaStand}\t| Rp {_hargaSewaPerHari} / hari\t| {status}");
    }

    public void UbahStatus()
    {
        _isAvailable = !isAvailable;
    }

    public virtual double HitungTotal(int jumlahHari)
    {
        return _hargaSewaPerHari * jumlahHari;
    }
}

class StandOutdoor : Stand
{
    protected double _biayaTenda;

    public StandOutdoor(string nama_Stand, double hargaSewaPerHari) : base(nama_Stand, hargaSewaPerHari)
    {
        _biayaTenda = 75000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + (_biayaTenda * jumlahHari);
    }
}

class StandIndoor : Stand
{
    protected double _biayaListrik;

    public StandIndoor(string nama_Stand, double hargaSewaPerHari) : base(nama_Stand, hargaSewaPerHari)
    {
        _biayaListrik = 100000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + (_biayaListrik * jumlahHari);
    }
}

class StandPremium : Stand
{

    protected double _biayaKeamanan;

    public StandPremium(string nama_Stand, double hargaSewaPerHari) : base(nama_Stand, hargaSewaPerHari)
    {
        _biayaKeamanan = 300000;
    }

    public override double HitungTotal(int jumlahHari)
    {
        return base.HitungTotal(jumlahHari) + _biayaKeamanan;
    }
}