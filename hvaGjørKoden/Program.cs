using System.Numerics;

namespace hvaGjørKoden
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var range = 250;
            var counts = new decimal[range];
            string text = "something";
            decimal total = 0;
            while (!string.IsNullOrWhiteSpace(text))
            {
                text = Console.ReadLine();
                string results = text.ToUpper();
                foreach (var character in results ?? string.Empty)
                {
                    counts[(int)character]++;
                    total++;
                }
                for (var i = 0; i < range; i++)
                {
                    if (counts[i] > 0)
                    {
                        var character = (char)i;
                        Console.WriteLine($"{character}   -   {counts[i].ToString().PadLeft(3)}   -   {((Math.Round(counts[i]/total*100).ToString().PadLeft(3)))}%");
                    }
                }
            }
        }
    }
}
