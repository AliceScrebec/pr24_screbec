using System;
using System.Collections.Generic;
using System.Text;

namespace pr24
{
    internal class Communications
    {
        public static class Communication
        {
            public static string FormatSignal(string message)
            {
                return "[AURORA]" + message;
            }
            public static bool IsStable()
            {
                return true;
            }
            public static void PrintInfo()
            {
                Console.WriteLine("Связь:");
                Console.WriteLine("Сигнал: " + FormatSignal("Связь утсановлена"));
                Console.WriteLine("Стабильность: " + (IsStable() ? "стабильна" : "нестабильна"));
            }
        }
    }
}
