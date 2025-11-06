using System;

namespace CSharpLabExercises
{
    class DivisibleBy3And4
    {
        static void Main(string[] args)
        {
            Console.WriteLine("0-100中能同时被3和4整除的整数：");
            // 遍历0到100的所有整数
            for (int num = 0; num <= 100; num++)
            {
                // 同时被3和4整除等价于被12整除（3和4的最小公倍数）
                if (num % 12 == 0)
                {
                    Console.Write($"{num} ");
                }
            }
            Console.WriteLine();
        }
    }
}