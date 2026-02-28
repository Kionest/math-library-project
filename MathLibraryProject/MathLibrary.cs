namespace MathLibraryProject
{
    public class MathOperations
    {
        // Возведение в степень с проверкой
        public static double Power(double baseNumber, double exponent)
        {
            if (double.IsNaN(baseNumber) || double.IsNaN(exponent))
                throw new ArgumentException("Аргументы не могут быть NaN");

            return Math.Pow(baseNumber, exponent);
        }

        // Вычисление факториала с проверкой
        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал отрицательного числа не определен");

            if (n > 20)
                throw new ArgumentException("Слишком большое число для факториала (макс. 20)");

            long result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }

        // Решение квадратного уравнения с проверками
        public static double[] SolveQuadratic(double a, double b, double c)
        {
            if (Math.Abs(a) < double.Epsilon)
                throw new ArgumentException("Коэффициент 'a' не может быть равен 0");

            double discriminant = b * b - 4 * a * c;

            if (discriminant < -double.Epsilon) // Отрицательный дискриминант
                return new double[0]; // Нет действительных корней
            else if (Math.Abs(discriminant) < double.Epsilon) // Нулевой дискриминант
                return new double[] { -b / (2 * a) };
            else // Положительный дискриминант
            {
                double sqrtDiscriminant = Math.Sqrt(discriminant);
                return new double[]
                {
                    (-b + sqrtDiscriminant) / (2 * a),
                    (-b - sqrtDiscriminant) / (2 * a)
                };
            }
        }
    }
}
