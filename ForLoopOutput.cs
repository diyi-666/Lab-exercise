using System;

namespace CSharpLabExercises
{
    class ForLoopOutput
    {
        static void Main(string[] args)
        {
            // 使用for循环从0遍历到10
            for (int i = 0; i <= 10; i++)
            {
                // 输出当前数字，若不是最后一个数字则添加逗号分隔
                if (i < 10)
                    Console.Write($"{i},");
                else
                    Console.Write(i);
            }
            // 换行，提升控制台输出可读性
            Console.WriteLine();
        }
    }
}