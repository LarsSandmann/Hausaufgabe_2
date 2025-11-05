namespace overflow_start
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Explain the result of following calculation
            Console.Write("Positive number greater than 4: ");
            uint y = UInt32.Parse(Console.ReadLine());
            uint x = 4 - y;
            Console.WriteLine("uint x = 4 - y = " + x);

            // 2. Explain the result of following calculation
            uint m = UInt32.MaxValue;
            uint z = m + 1;
            Console.WriteLine(m + " + 1 = " + z);
        }
    }
}
