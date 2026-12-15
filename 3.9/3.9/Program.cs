using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3._9
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double[] array = { 2, 3, 4, 5 };

            double result = CalculateRoot(array);

            Console.WriteLine("Массив:");

            foreach (double element in array)
            {
                Console.Write(element + " ");
            }

            Console.WriteLine("\nРезультат: " + result);
        }

        static double CalculateRoot(double[] array)
        {
            double sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i] * array[i];
            }

            return Math.Sqrt(sum);
        }
    }
    }

