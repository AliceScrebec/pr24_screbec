using System;
using System.Collections.Generic;
using System.Text;

namespace pr24
{
    internal class Cargo
    {
        public static int GetContainerCount()
        {
            return 15;
        }
        public static double GetTotalWeight()
        {
            return 2300.5;
        }
        public static void PrintInfo()
        {
            Console.WriteLine("Грузовой отсек:");
            Console.WriteLine("Контейнеров:" + GetContainerCount());
            Console.WriteLine("Общий вес: " + GetTotalWeight() + "кг");
        }
    }
}
