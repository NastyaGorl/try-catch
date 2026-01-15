using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] massiv = new int[5];
            int i = 0;
            Console.WriteLine("Заполните массив пятью разными целыми числами: ");
            while (i < massiv.Length)
            {
                try
                {
                    Console.WriteLine("Введите число:");
                    massiv[i] = int.Parse(Console.ReadLine());
                    i++;
                }

                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: нужно вводить только числа");
                }
                catch (IndexOutOfRangeException) 
                {
                    Console.WriteLine("Ошибка: выход за границы массива");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Ошибка: слишком большое число");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Произошла неизвестная ошибка");
                }
            }
            Console.WriteLine("Вввод завершен, Заполненый массив:");
            for (int j = 0; j < massiv.Length; j++) 
            {
                Console.WriteLine($"massiv[{j}] = {massiv[j]}");
            } 
        }
    }
}
