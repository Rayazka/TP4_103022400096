using System;
class KodePos
{
    private Dictionary<string, string> tabelKodePos = new Dictionary<string, string>
        {
            { "Batununggal", "40266" },
            { "Kujangsari", "40287" },
            { "Mengger", "40267" },
            { "Wates", "40256" },
            { "Cijaura", "40287" },
            { "Jatisari", "40286" },
            { "Margasari", "40286" },
            { "Sekejati", "40286" },
            { "Kebonwaru", "40272" },
            { "Maleer", "40274" }
        };

    public string getKodePos(string kelurahan)
    {
        if (tabelKodePos.ContainsKey(kelurahan))
        {
            return tabelKodePos[kelurahan];
        }
        return "Kode pos tidak ditemukan";
    }
}

class DoorMachine
{
    // Mendefinisikan State yang ada
    public enum State { Terkunci, Terbuka }

    // Mendefinisikan Trigger/Aksi yang bisa dilakukan
    public enum Trigger { KunciPintu, BukaPintu }

    // Variabel untuk menyimpan state saat ini
    private State currentState;

    public DoorMachine()
    {
        // Asumsi state awal adalah terkunci (sesuai soal no 2)
        currentState = State.Terkunci;
        Console.WriteLine("Pintu terkunci");
    }

    // Method untuk memproses perubahan state
    public void ProsesPerubahan(Trigger trigger)
    {
        // Logic perpindahan state berdasarkan diagram
        switch (currentState)
        {
            case State.Terkunci:
                if (trigger == Trigger.BukaPintu)
                {
                    currentState = State.Terbuka;
                    Console.WriteLine("Pintu tidak terkunci");
                }
                else if (trigger == Trigger.KunciPintu)
                {
                    Console.WriteLine("Pintu terkunci"); 
                }
                break;

            case State.Terbuka:
                if (trigger == Trigger.KunciPintu)
                {
                    currentState = State.Terkunci;
                    Console.WriteLine("Pintu terkunci");
                }
                else if (trigger == Trigger.BukaPintu)
                {
                    Console.WriteLine("Pintu tidak terkunci");
                }
                break;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== PENGUJIAN KODE POS (TABLE DRIVEN) ===");
        KodePos kodePos = new KodePos();

        // Memanggil method getKodePos
        string kelurahan1 = "Batununggal";
        string kelurahan2 = "Margasari";

        Console.WriteLine($"Kode pos {kelurahan1} : {kodePos.getKodePos(kelurahan1)}");
        Console.WriteLine($"Kode pos {kelurahan2}   : {kodePos.getKodePos(kelurahan2)}");
        Console.WriteLine($"Kode pos Antapani     : {kodePos.getKodePos("Antapani")}");

        Console.WriteLine("\n=== PENGUJIAN DOOR MACHINE (STATE BASED) ===");
        DoorMachine pintu = new DoorMachine();

        // Mensimulasikan
        Console.WriteLine("\n[Simulasi] Aksi: BukaPintu");
        pintu.ProsesPerubahan(DoorMachine.Trigger.BukaPintu);

        Console.WriteLine("\n[Simulasi] Aksi: BukaPintu lagi");
        pintu.ProsesPerubahan(DoorMachine.Trigger.BukaPintu);

        Console.WriteLine("\n[Simulasi] Aksi: KunciPintu");
        pintu.ProsesPerubahan(DoorMachine.Trigger.KunciPintu);
    }
}


