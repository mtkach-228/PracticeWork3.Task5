using System;

namespace PracticeWork3.Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ThreeD a = new ThreeD(2, 3, 4);
            ThreeD b = new ThreeD(1, 2, 3);

            ThreeD c = a * b; // Бінарний оператор *
            Console.WriteLine($"Множення: {c}");

            ThreeD d = +a; // Унарний оператор +
            Console.WriteLine($"Унарний +: {d}");

            Console.ReadLine(); // Затримка консолі
        }
    }
}