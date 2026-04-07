using System;
using System.Globalization;
using System.Linq;

namespace Services
{
    public static class UtilityService
    {
        public static void InvertString()
        {
            Console.Write("Inserisci stringa: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) || input.Length < 2)
            {
                Console.WriteLine("Minimo 2 caratteri!");
            }
            else
            {
                string inv = new string(input.Reverse().ToArray());
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Risultato: {inv}");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        public static void VerifyDate()
        {
            Console.Write("Inserisci data: ");
            string input = Console.ReadLine();

            if (DateTime.TryParse(input, new CultureInfo("it-IT"), DateTimeStyles.None, out DateTime dt))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Data valida: {dt}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Data non valida!");
            }

            Console.ReadKey();
        }
    }
}