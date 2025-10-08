using System;

namespace PracticeWork3.Task5
{
    public class ThreeD
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public ThreeD(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        // Бінарний оператор * (множення координат)
        public static ThreeD operator *(ThreeD a, ThreeD b)
        {
            return new ThreeD(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        }

        // Унарний оператор + (збільшення координат на 1)
        public static ThreeD operator +(ThreeD a)
        {
            return new ThreeD(a.X + 1, a.Y + 1, a.Z + 1);
        }

        // Перевизначення ToString для виведення
        public override string ToString() => $"({X}, {Y}, {Z})";
    }
}