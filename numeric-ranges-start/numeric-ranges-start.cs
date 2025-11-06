using System;

namespace numeric_ranges_start
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Range of numeric types in C#");
            Console.WriteLine("------------------------------------------------------------------------");
            Console.WriteLine("{0,-10} {1,30} {2,30}", "Typ", "Min Value", "Max Value");
            Console.WriteLine("------------------------------------------------------------------------");

            // Ganze Zahlen
            Console.WriteLine("{0,-10} {1,30} {2,30}", "byte", byte.MinValue, byte.MaxValue);
            Console.WriteLine("{0,-10} {1,30} {2,30}", "sbyte", sbyte.MinValue, sbyte.MaxValue);
            Console.WriteLine("{0,-10} {1,30} {2,30}", "short", short.MinValue, short.MaxValue);
            Console.WriteLine("{0,-10} {1,30} {2,30}", "ushort", ushort.MinValue, ushort.MaxValue);
            Console.WriteLine("{0,-10} {1,30} {2,30}", "int", int.MinValue, int.MaxValue);
            Console.WriteLine("{0,-10} {1,30} {2,30}", "uint", uint.MinValue, uint.MaxValue);
            Console.WriteLine("{0,-10} {1,30} {2,30}", "long", long.MinValue, long.MaxValue);
            Console.WriteLine("{0,-10} {1,30} {2,30}", "ulong", ulong.MinValue, ulong.MaxValue);

            Console.WriteLine();

            // Kommazahlen
            Console.WriteLine("{0,-10} {1,30:E5} {2,30:E5}", "float", float.MinValue, float.MaxValue);
            Console.WriteLine("{0,-10} {1,30:E5} {2,30:E5}", "double", double.MinValue, double.MaxValue);

            Console.WriteLine();

            // Epsilon-Werte
            Console.WriteLine("{0,-20} {1,30:E5}", "float.Epsilon", float.Epsilon);
            Console.WriteLine("{0,-20} {1,30:E5}", "double.Epsilon", double.Epsilon);

            Console.WriteLine("------------------------------------------------------------------------");
            Console.WriteLine("End of numeric ranges output");
        }
    }
}
