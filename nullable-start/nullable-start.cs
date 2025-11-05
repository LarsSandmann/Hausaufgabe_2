using System;

namespace NullableApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Variablen deklarieren (jetzt nullable)
            string name;
            string alter_eingabe;
            int? alter = null;
            double? gehalt = null;

            // Programmstart ausgeben
            Console.WriteLine("Willkommen zur NullableApp");
            Console.WriteLine("--------------------------");

            // Daten erfassen
            Console.Write("Name: ");
            name = Console.ReadLine();

            Console.Write("Alter (optional): ");
            alter_eingabe = Console.ReadLine();

            Console.Write("Gehaltswunsch (optional): ");
            string gehaltEingabe = Console.ReadLine();

            // Konvertierung der Eingaben
            if (int.TryParse(alter_eingabe, out int alterWert))
            {
                alter = alterWert;
            }

            if (double.TryParse(gehaltEingabe, out double gehaltWert))
            {
                gehalt = gehaltWert;
            }

            // Formatierte Ausgabe
            Console.WriteLine("\n========= ERFASSTE DATEN =========");
            Console.WriteLine($"Name: {name}");

            if (alter.HasValue)
                Console.WriteLine($"Alter: {alter} Jahre");
            else
                Console.WriteLine("Alter: keine Eingabe");

            if (gehalt.HasValue)
                Console.WriteLine($"Gehaltswunsch: {gehalt:F2} €");
            else
                Console.WriteLine("Gehaltswunsch: keine Eingabe");

            Console.WriteLine("==================================");
        }
    }
}
