using System;

class Program
{
    // Data akun (username & pin)
    static string usernameBenar = "farhan";
    static string pinBenar = "1234";

    static bool Login()
    {
        Console.WriteLine("=============================");
        Console.WriteLine("           BANK ABC          ");
        Console.WriteLine("=============================");

        int percobaan = 0;
        int maxPercobaan = 3;

        while (percobaan < maxPercobaan)
        {
            Console.Write("Username : ");
            string username = Console.ReadLine();

            Console.Write("pin : ");
            string pin = Console.ReadLine();

            if (username == usernameBenar && pin == pinBenar)
            {
                Console.WriteLine("\nLogin berhasil! Selamat datang, " + username + "!");
                return true;
            }
            else
            {
                percobaan++;
                int sisa = maxPercobaan - percobaan;
                if (sisa > 0)
                    Console.WriteLine("Username atau pin salah! Sisa percobaan: " + sisa);
            }
        }

        Console.WriteLine("Akun diblokir karena terlalu banyak percobaan gagal.");
        return false;
    }

    static void MenuUtama(RekeningBank rekening)
    {
        bool keluar = false;

        while (!keluar)
        {
            Console.WriteLine("\n=============================");
            Console.WriteLine("          MENU UTAMA         ");
            Console.WriteLine("=============================");
            Console.WriteLine("Saldo saat ini: " + rekening.Saldo);
            Console.WriteLine("-----------------------------");
            Console.WriteLine("1. Setor Tunai");
            Console.WriteLine("2. Tarik Tunai");
            Console.WriteLine("3. Keluar");
            Console.WriteLine("-----------------------------");
            Console.Write("Pilih menu (1-3): ");

            string pilihan = Console.ReadLine();

            switch (pilihan)
            {
                // ================= SETOR =================
                case "1":
                    Console.WriteLine("Pastikan Jumlah Setor bukan angka negatif!!");
                    // Meminta input jumlah setor
                    Console.Write("Masukkan jumlah setor: ");
                    int jumlahSetor = Convert.ToInt32(Console.ReadLine());
                    // Console.ReadLine() membaca input (string)
                    // Convert.ToInt32() mengubah string ke integer

                    // Menampilkan saldo setelah setor 
                    rekening.Setor(jumlahSetor);
                    break;
                // ================= TARIK =================
                case "2":
                    Console.WriteLine("Pastikan Jumlah Tarik tidak boleh melebihi saldo!!");
                    // Meminta input jumlah tarik
                    Console.Write("Masukkan jumlah tarik: ");
                    int jumlahTarik = Convert.ToInt32(Console.ReadLine());
                    // Console.ReadLine() membaca input (string)
                    // Convert.ToInt32() mengubah string ke integer

                    // Menampilkan saldo setelah tarik
                    rekening.TarikTunai(jumlahTarik);
                    break;

                case "3":
                    keluar = true;
                    // Pesan penutup
                    Console.WriteLine("\nTerima kasih telah menggunakan layanan kami!");
                    break;

                default:
                    Console.WriteLine("Pilihan tidak valid. Silakan pilih 1-3.");
                    break;
            }
        }
    }

    static void Main()
    {
        bool loginBerhasil = Login();

        if (loginBerhasil)
        {
            // Membuat objek RekeningBank dengan saldo awal 1000000 (bisa di ubah)
            RekeningBank rekening = new RekeningBank(1000000);
            MenuUtama(rekening);
        }
    }
}