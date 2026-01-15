using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите длину массива: ");
                int a = int.Parse(Console.ReadLine());
                int[] massiv1 = new int[a];
                int[] massiv2 = new int[a];
                double[] massiv3 = new double[a];
                for (int i = 0; i < massiv1.Length; i++)
                {
                    Console.WriteLine("Введите элемент 1-го массива ");
                    massiv1[i] = int.Parse(Console.ReadLine());
                }
                for (int i = 0; i < massiv2.Length; i++)
                {
                    Console.WriteLine("Введите элемент 2-го массива");
                    massiv2[i] = int.Parse(Console.ReadLine());
                }
                for (int i = 0; i < massiv3.Length; i++)
                {
                    try
                    {
                        massiv3[i] = Convert.ToDouble(massiv1[i] / massiv2[i]);
                        Console.WriteLine($"massiv1[{i}] / massiv2[{i}] = {massiv3[i]:F2}");
                    }
                    catch (DivideByZeroException)
                    {
                        Console.WriteLine("Ошибка: деление на ноль невозможно");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Произошла неизвестная ошибка: {ex.Message}");
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: вводить можно только числа!");
            }
            catch (IndexOutOfRangeException) 
            {
                Console.WriteLine("Ошибка: значение выходят за границы массива");
            }
        }
    }
}
