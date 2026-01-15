using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace try_catch_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите размер массива");
                int s = int.Parse(Console.ReadLine());
                int[] massive = new int[s];
                for (int i = 0; i < massive.Length; i++)
                {
                    Console.WriteLine("Введите элемент массива [{i}]");
                    int v = int.Parse(Console.ReadLine());
                    massive[i] = v;
                }
                for (int i = 0; i < massive.Length; i++)
                {
                    Console.WriteLine(massive[i] + " ");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: возможен ввод только чисел");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: выход за границы массива");
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Неизвестная ошибка: {ex.Message}");
            }
        }
    }
}
