using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] array = { 1, 2, 3, 4 };

            Console.Write("Введите целое число k: ");
            int k = int.Parse(Console.ReadLine());

            double[] result = CalculateSin(array, k);

            Console.WriteLine("Значения функции sin(kx):");

            foreach (double element in result)
            {
                Console.Write(element.ToString("F3") + " ");
            }
        }

        static double[] CalculateSin(double[] array, int k)
        {
            double[] result = new double[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                result[i] = Math.Sin(k * array[i]);
            }

            return result;
        }
    }
    }

