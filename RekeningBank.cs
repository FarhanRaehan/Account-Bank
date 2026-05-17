using System; // buat import library System buat gunain Console

// Kelas RekeningBank
class RekeningBank
{
    private int _saldo; // Variabel private untuk menyimpan saldo (tidak bisa diakses langsung dari luar)

    // Property buat baca saldo (read-only)
    public int Saldo
    {
        get { return _saldo; } // balikin nilai saldo
    }

    // Constructor (dijalankan saat objek dibuat)
    public RekeningBank(int saldoAwal)
    {
        // Jika saldo awal >= 0, pakai nilainya
        // Jika tidak, set saldo menjadi 0
        _saldo = saldoAwal >= 0 ? saldoAwal : 0;
    }

    // Method untuk setor uang
    public void Setor(int jumlah)
    {
        // Validasi: tidak boleh setor uang 0 atau negatif
        if (jumlah <= 0)
        {
            Console.WriteLine("! Transaksi tidak sesuai! (setor angka negatif)");
            Console.WriteLine("! Kebal dari serangan !");
        }
        else
        {
            _saldo += jumlah; // Menambahkan jumlah ke saldo yang sudah ada
            Console.WriteLine("Transaksi berhasil (setor). Saldo sekarang: " + _saldo);
        }
    }

    // Method untuk tarik tunai
    public void TarikTunai(int jumlah)
    {
        // Validasi: tidak boleh tarik uang 0 atau negatif
        if (jumlah <= 0)
        {
            Console.WriteLine("! Transaksi tidak sesuai! (tarik tunai angka negatif)");
            Console.WriteLine("! Kebal dari serangan !");
        }
        // Validasi: tidak boleh tarik lebih dari saldo yang ada di akun bank
        else if (jumlah > _saldo)
        {
            Console.WriteLine("! Transaksi ditolak! (tarik tunai lebih dari saldo)");
            Console.WriteLine("! Kebal dari serangan !");
        }
        else
        {
            _saldo -= jumlah; // Ngurangin saldo dengan jumlah yang tadi ditarik
            Console.WriteLine("Transaksi berhasil (tarik). Saldo sekarang: " + _saldo);
        }
    }
}