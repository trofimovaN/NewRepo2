using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите n: ");
            int n = int.Parse(Console.ReadLine());

            double[] array = new double[n];
            Random random = new Random();

            for (int i = 0; i < n; i++)
            {
                array[i] = random.NextDouble() * 20 - 10;
            }

            PrintArray(array);
        }

        static void PrintArray(double[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i].ToString("F3") + " ");
            }
        }
    }
}
    

