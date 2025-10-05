using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaximumNumberFinder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите первое число");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите второе число");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Наибольшее число: {MaximumNumberFinder(num1, num2)}");
        }

        public static int MaximumNumberFinder(int n1, int n2)
        {
            if (n1 > n2)
            {
                return n1;
            }
            else
            {
                return n2;
            }
        }
    }
}
