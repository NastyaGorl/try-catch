using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine($"Введите длину массива");
                int a = int.Parse(Console.ReadLine());
                int[] massiv = new int[a];
                for (int i = 0; i < massiv.Length; i++)
                {
                    Console.WriteLine("Введите элемент массива: [{i}]");
                    int b = int.Parse(Console.ReadLine());
                    massiv[i] = b;
                }
                for (int i = 0; i < massiv.Length; i++)
                {
                    Console.WriteLine(massiv[i] + " ");
                }
                int summa = 0;
                for (int i = 0; i < massiv.Length; i++)
                {
                    summa += massiv[i];
                }
                Console.WriteLine($"Сумма всех элементов массива: {summa}");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: выход за пределы массива");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: возможен воод только чисел");
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Произошла неизвестная ошибка: {ex.Message}");
            }
        }
    }
}
