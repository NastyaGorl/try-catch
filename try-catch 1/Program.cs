using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите целое число: ");
                int a = int.Parse(Console.ReadLine());
            }
            catch (FormatException) 
            {
                Console.WriteLine("Ошибка: нужно вводить только числа!");
            }

        }
    }
}
