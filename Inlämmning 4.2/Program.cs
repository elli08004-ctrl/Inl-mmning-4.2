using System;

namespace uppgift4._2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in ett heltal, avsluta med 0.");
            int tal = int.Parse(Console.ReadLine());
            while (tal != 0)
            {
                Console.WriteLine("Skriv in ett till heltal, avsluta med 0.");
                tal = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Hejdå");
        }
    }
}