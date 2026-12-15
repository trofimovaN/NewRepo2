using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_задание
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] array = { -5.5, 3.2, -7.8, 4.1, -2.6, 8.3 };

            Console.WriteLine("Исходный массив:");
            PrintArray(array);

            ChangeArray(array);

            Console.WriteLine("\nИзмененный массив:");
            PrintArray(array);
        }

        static void ChangeArray(double[] array)
        {
            for (int i = 0; i < array.Length; i += 2)
            {
                array[i] = Math.Abs(array[i]);
            }
        }

        static void PrintArray(double[] array)
        {
            foreach (double element in array)
            {
                Console.Write(element + " ");
            }
        }
    }
    }

