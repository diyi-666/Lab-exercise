using System;

namespace CSharpLabExercises
{
    class WhileLoopOutput
    {
        static void Main(string[] args)
        {
            // 初始化循环变量
            int i = 0;
            // 使用while循环，当i小于等于10时继续执行
            while (i <= 10)
            {
                // 输出当前数字，添加逗号分隔（最后一个数字除外）
                if (i < 10)
                    Console.Write($"{i},");
                else
                    Console.Write(i);
                // 循环变量自增，避免无限循环
                i++;
            }
            Console.WriteLine();
        }
    }
}