using System;
using MathLibraryProject;

namespace DemoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация MathLibrary ===\n");

            // Тест Power
            Console.WriteLine("1. Возведение в степень:");
            Console.WriteLine($"   2^3 = {MathOperations.Power(2, 3)}");
            Console.WriteLine($"   5^2 = {MathOperations.Power(5, 2)}");

            // Тест Factorial
            Console.WriteLine("\n2. Факториал:");
            Console.WriteLine($"   5! = {MathOperations.Factorial(5)}");
            Console.WriteLine($"   10! = {MathOperations.Factorial(10)}");

            // Тест SolveQuadratic
            Console.WriteLine("\n3. Квадратные уравнения:");

            var roots1 = MathOperations.SolveQuadratic(1, -3, 2);
            Console.WriteLine($"   x² - 3x + 2 = 0: корни: [{string.Join(", ", roots1)}]");

            var roots2 = MathOperations.SolveQuadratic(1, 2, 1);
            Console.WriteLine($"   x² + 2x + 1 = 0: корни: [{string.Join(", ", roots2)}]");

            var roots3 = MathOperations.SolveQuadratic(1, 0, 1);
            Console.WriteLine($"   x² + 1 = 0: корней: {roots3.Length}");
        }
    }
}
