using System;

namespace CSharpLabExercises
{
    class InfiniteLoopAnalysis
    {
        static void Main(string[] args)
        {
            // 1. 修正：初始化Result变量（避免编译错误）
            int Result = 0;
            // 2. 修正：修改循环条件，避免无限循环（例如循环10次后退出）
            do
            {
                Result += 1;
                Console.WriteLine($"当前Result值：{Result}");
            } while (Result < 10); // 条件改为“Result < 10”，循环10次后退出

            Console.WriteLine($"循环结束，最终Result值：{Result}");
        }
    }
}