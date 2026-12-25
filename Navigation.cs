using System;
using System.Collections.Generic;
using System.Text;

namespace pr24
{
    internal class Navigation
    {
        public static int GetX()
        {
            return 1200;
        }
        public static int GetY()
        {
            return -800;
        }
        public static double DistanceToBase(int baseX, int BaseY)
        {
            int dx = GetX() - baseX;
            int dy = GetY() - BaseY;
            return Math.Sqrt(dx * dx + dy * dy);
        }
        public static void PrintInfo()
        {
            Console.WriteLine("Навигация:");
            Console.WriteLine("Координаты: (" + GetX + ";" + GetY() + ")");
            Console.WriteLine("Расстояние до базы: " + DistanceToBase(0,0).ToString("F1"));
        }
    }
}
