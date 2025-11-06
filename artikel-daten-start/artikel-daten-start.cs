using System;

namespace ArtikelDaten
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Deklaration der Variablen für die Artikeldaten
            int artikelNummer;
            string artikelName;
            string warengruppe;
            double einzelpreis;
            int mengeVerfuegbar;
            int mengeBestellt;
            double laenge;
            double breite;
            double hoehe;
            double masse;

            // eigene Variablen
            string farbe;
            string hersteller;

            // Dateneingabe durch den Benutzer
            Console.Write("Artikelnummer: ");
            artikelNummer = Convert.ToInt32(Console.ReadLine());

            Console.Write("Artikelname: ");
            artikelName = Console.ReadLine();

            Console.Write("Warengruppe: ");
            warengruppe = Console.ReadLine();

            Console.Write("Einzelpreis (€): ");
            einzelpreis = Convert.ToDouble(Console.ReadLine());

            Console.Write("Verfügbare Menge: ");
            mengeVerfuegbar = Convert.ToInt32(Console.ReadLine());

            Console.Write("Bestellte Menge: ");
            mengeBestellt = Convert.ToInt32(Console.ReadLine());

            Console.Write("Länge (cm): ");
            laenge = Convert.ToDouble(Console.ReadLine());

            Console.Write("Breite (cm): ");
            breite = Convert.ToDouble(Console.ReadLine());

            Console.Write("Höhe (cm): ");
            hoehe = Convert.ToDouble(Console.ReadLine());

            Console.Write("Masse (kg): ");
            masse = Convert.ToDouble(Console.ReadLine());

            Console.Write("Farbe: ");
            farbe = Console.ReadLine();

            Console.Write("Hersteller: ");
            hersteller = Console.ReadLine();

            // Formatierte Ausgabe der Artikeldaten
            Console.WriteLine("\n================ ARTIKELDATEN ================");
            Console.WriteLine($"Artikelnummer:       {artikelNummer}");
            Console.WriteLine($"Artikelname:         {artikelName}");
            Console.WriteLine($"Warengruppe:         {warengruppe}");
            Console.WriteLine($"Einzelpreis:         {einzelpreis:F2} €");
            Console.WriteLine($"Menge verfügbar:     {mengeVerfuegbar}");
            Console.WriteLine($"Menge bestellt:      {mengeBestellt}");
            Console.WriteLine($"Maße (LxBxH):        {laenge} x {breite} x {hoehe} cm");
            Console.WriteLine($"Masse:               {masse} kg");
            Console.WriteLine($"Farbe:               {farbe}");
            Console.WriteLine($"Hersteller:          {hersteller}");
            Console.WriteLine("==============================================");
        }
    }
}
