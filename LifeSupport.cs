using System;
using System.Collections.Generic;
using System.Text;

namespace pr24
{
    internal class LifeSupport
    {
        public static int GetOxygenLevel()
        {
            return 21;
        }
        public static double GetTemperature()
        {
            return 22.5;
        }
        public static bool IsNormal()
        {
            int oxygen = GetOxygenLevel();
            double temp = GetTemperature();
            return oxygen >= 19 && oxygen <= 23 && temp >= 18 && temp <= 26;
        }
        public static void PrintInfo()
        {
            Console.WriteLine("Жизнеобеспечение:");
            Console.WriteLine("Кислород: " + GetOxygenLevel() + "%");
            Console.WriteLine("Температура: " + GetTemperature() + "C");
            Console.WriteLine("Состояние: " + (IsNormal() ? "норма" : "внимание"));
        }
    }
}
