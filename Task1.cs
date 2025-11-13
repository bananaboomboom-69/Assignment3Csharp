using System;

namespace SimpleOperators
{
    class Operators
    {
        public void Add(int a, int b)
        {
            Console.WriteLine(a + b);
        }

        public void Subtract(int a, int b)
        {
            Console.WriteLine(a - b);
        }

        public void Multiply(int a, int b)
        {
            Console.WriteLine(a * b);
        }

        public void Divide(int a, int b)
        {
            Console.WriteLine(a / b);
        }

        public void OddEvenFinder(int number)
        {
            string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
            Console.WriteLine(result);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Operators op = new Operators();

            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(7);
        }
    }
}
