using System;
using System.Collections.Generic;
using System.Text;

namespace Sprint03
{
    internal class Class1
    {
        public static void PrintMassage()
        {
            Console.WriteLine("Welcome Friends!");
            Console.WriteLine("Have a nice day!");
        }

        public static void HelloMassage(string Name)
        {
            Console.WriteLine($"Welcome friend {Name}");
            Console.WriteLine("Have a nice day!");
        }

        public static int Add(int A, int B)
        {
            return A + B;
        }
        
        public static int CountSpaces(string str)
        {
            int count = 0;
            foreach (char c in str)
            {
                if (c == ' ') count++;
            }
            return count;
        }

        public static int SumArray(int[] arr)
        {
            int sum = 0;
            foreach (int num in arr)
            {
                sum += num;
            }
            return sum;
        }
        public static void SwapNumbers(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }
        public static int CalculatePower(int baseNum, int exp)
        {
            int result = 1;
            for (int i = 0; i < exp; i++)
            {
                result *= baseNum;
            }
            return result;
        }
        public static void PrintFibonacci(int n)
        {
            int a = 0, b = 1;
            Console.Write(a + " ");
            for (int i = 1; i < n; i++)
            {
                Console.Write(b + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
            Console.WriteLine();
        }
        public static bool IsPrime(int num)
        {
            if (num <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0) return false;
            }
            return true;
        }
        public static int SumDigits(int num)
        {
            int sum = 0;
            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            return sum;
        }
    }
}
