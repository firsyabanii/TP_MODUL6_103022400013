using System;
using System.Diagnostics;

namespace TP_MODUL_103022400013
{
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            Debug.Assert(title != null, "Judul track tidak boleh null!");
            Debug.Assert(title.Length <= 100, "Judul track maksimal 100 karakter!");

            this.title = title;

            Random random = new Random();
            this.id = random.Next(10000, 99999);

            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 10000000, "Input penambahan play count maksimal 10.000.000!");

            try
            {
                checked
                {
                    this.playCount += count;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Play count melebihi batas maksimum integer (Overflow)!");
            }
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine($"ID Lagu: {id}");
            Console.WriteLine($"Judul  : {title}");
            Console.WriteLine($"Play Count: {playCount}");
            Console.WriteLine("----------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SayaMusicTrack lagu1 = new SayaMusicTrack("Hati-Hati di Jalan - Tulus");
            lagu1.IncreasePlayCount(1000000);
            lagu1.PrintTrackDetails();

           
            Console.WriteLine("--- Menguji Precondition (Input 11jt) ---");
            lagu1.IncreasePlayCount(11000000);

            Console.WriteLine("\n--- Menguji Overflow (Looping Penambahan) ---");
            for (int i = 0; i < 220; i++)
            {
                lagu1.IncreasePlayCount(10000000);
            }
            lagu1.PrintTrackDetails();

            Console.WriteLine("\nTekan tombol apa saja untuk keluar...");
            Console.ReadKey();
        }
    }
}