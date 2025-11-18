using System;
namespace Uppgift3_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur gammal är du");
            int ålder = int.Parse(Console.ReadLine());
            if (ålder >= 50)
            {
                Console.WriteLine("Du kan delta i seniormästerskapen");
            }
            if (ålder < 50)
            {
                Console.WriteLine("Du kan inte delta i seniormästerskapen");
            }
        }
    }
}
