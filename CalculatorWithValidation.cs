using System;
using System.Linq;

namespace CSharpLabExercises
{
    class CalculatorWithValidation
    {
        static void Main(string[] args)
        {
            Console.WriteLine("简易计算器（支持+、-、*、/）");
            Console.WriteLine("输入'exit'可退出程序\n");

            while (true)
            {
                double operandA = 0;
                double operandB = 0;
                char operation = '\0';

                try
                {
                    // 1. 输入第一个操作数（带if/else预防验证）
                    Console.Write("请输入第一个数字：");
                    string inputA = Console.ReadLine();
                    // 退出条件判断
                    if (inputA.Equals("exit", StringComparison.OrdinalIgnoreCase))
                        break;

                    // 预防验证：使用TryParse判断是否为有效数字
                    if (!double.TryParse(inputA, out operandA))
                    {
                        Console.WriteLine("错误：请输入有效的数字！\n");
                        continue;
                    }

                    // 2. 输入运算符（带if/else预防验证）
                    Console.Write("请输入运算符（+、-、*、/）：");
                    string inputOp = Console.ReadLine();
                    if (inputOp.Equals("exit", StringComparison.OrdinalIgnoreCase))
                        break;

                    // 预防验证：判断是否为有效运算符
                    if (!char.TryParse(inputOp, out operation) || !"+-*/".Contains(operation))
                    {
                        Console.WriteLine("错误：请输入正确的运算符（+、-、*、/）！\n");
                        continue;
                    }

                    // 3. 输入第二个操作数（带if/else预防验证）
                    Console.Write("请输入第二个数字：");
                    string inputB = Console.ReadLine();
                    if (inputB.Equals("exit", StringComparison.OrdinalIgnoreCase))
                        break;

                    if (!double.TryParse(inputB, out operandB))
                    {
                        Console.WriteLine("错误：请输入有效的数字！\n");
                        continue;
                    }

                    // 4. 执行计算（可能抛出异常，如除法除以0）
                    double result = 0;
                    switch (operation)
                    {
                        case '+':
                            result = operandA + operandB;
                            break;
                        case '-':
                            result = operandA - operandB;
                            break;
                        case '*':
                            result = operandA * operandB;
                            break;
                        case '/':
                            // 除法特殊处理：预防除以0（也可通过异常捕获处理）
                            if (operandB == 0)
                                throw new DivideByZeroException("除数不能为0！");
                            result = operandA / operandB;
                            break;
                    }

                    // 输出计算结果
                    Console.WriteLine($"计算结果：{operandA} {operation} {operandB} = {result:F2}\n");
                }
                // 捕获多种异常类型
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"除法错误：{ex.Message}\n");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"格式错误：{ex.Message}\n");
                }
                catch (Exception ex)
                {
                    // 捕获所有其他未预料到的异常
                    Console.WriteLine($"未知错误：{ex.Message}\n");
                }
                finally
                {
                    // 无论是否发生异常，都会执行（此处用于提示继续操作）
                    Console.WriteLine("请继续输入（或输入'exit'退出）：");
                }
            }

            Console.WriteLine("程序已退出！");
        }
    }
}