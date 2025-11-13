using System;

namespace LoopTasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int N = int.Parse(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine("Sum: " + sum);

            int num = 1;
            while (num <= 20)
            {
                if (num % 4 == 0)
                {
                    num++;
                    continue;
                }
                if (num == 15)
                    break;

                Console.WriteLine(num);
                num++;
            }

            int[] numbers = { 2, 4, 6, 8, 10 };
            int total = 0;

            foreach (int n in numbers)
            {
                total += n;
            }

            Console.WriteLine("Sum of array elements: " + total);
        }
    }
}
