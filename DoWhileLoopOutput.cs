using System;

namespace CSharpLabExercises
{
    class DoWhileLoopOutput
    {
        static void Main(string[] args)
        {
            int i = 0;
            // Do-While循环：先执行一次循环体，再判断条件
            do
            {
                if (i < 10)
                    Console.Write($"{i},");
                else
                    Console.Write(i);
                i++;
            } while (i <= 10); // 条件满足时继续循环

            Console.WriteLine();
        }
    }
}