using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            try
            {
                Console.WriteLine("Массив содержит 5 элементов (индексы 0-4).");
                Console.WriteLine("Введите индекс элемента массива");
                int index = int.Parse(Console.ReadLine());
                Console.WriteLine($"Элемент с индексом {index}: {numbers[index]}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: указан неверный индекс");
                Console.WriteLine("Индекс должен быть в пределе от 0 до 4");
            }
            catch (FormatException) 
            {
                Console.WriteLine("Ошибка: неверный ввод, вводить нужно только числа");
            }
            Console.WriteLine("Выводим массив:");
            for (int i = 0; i < numbers.Length; i++) 
            {
                Console.WriteLine($"numbers[{i}] = {numbers[i]}");
            }
        }
    }
}
