namespace MathLibraryProject
{

    /// <summary>
    /// Класс, предоставляющий основные математические операции
    /// </summary>
    public class MathOperations
    {
        /// <summary>
        /// Возводит число в указанную степень
        /// </summary>
        /// <param name="baseNumber">Основание степени</param>
        /// <param name="exponent">Показатель степени</param>
        /// <returns>Результат возведения в степень</returns>
        public static double Power(double baseNumber, double exponent)
        {
            ValidateNumber(baseNumber, nameof(baseNumber));
            ValidateNumber(exponent, nameof(exponent));

            return Math.Pow(baseNumber, exponent);
        }

        /// <summary>
        /// Вычисляет факториал целого неотрицательного числа
        /// </summary>
        /// <param name="n">Число для вычисления факториала</param>
        /// <returns>Факториал числа</returns>
        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал отрицательного числа не определен", nameof(n));

            if (n > 20)
                throw new ArgumentException("Слишком большое число для факториала (макс. 20)", nameof(n));

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        /// <summary>
        /// Решает квадратное уравнение ax² + bx + c = 0
        /// </summary>
        /// <param name="a">Коэффициент при x²</param>
        /// <param name="b">Коэффициент при x</param>
        /// <param name="c">Свободный член</param>
        /// <returns>Массив действительных корней уравнения</returns>
        public static double[] SolveQuadratic(double a, double b, double c)
        {
            if (Math.Abs(a) < double.Epsilon)
                throw new ArgumentException("Коэффициент 'a' не может быть равен 0", nameof(a));

            double discriminant = CalculateDiscriminant(a, b, c);

            if (discriminant < -double.Epsilon)
            {
                return Array.Empty<double>(); // Нет действительных корней
            }
            else if (Math.Abs(discriminant) < double.Epsilon)
            {
                return new double[] { -b / (2 * a) }; // Один корень
            }
            else
            {
                return CalculateTwoRoots(a, b, discriminant); // Два корня
            }
        }

        private static double CalculateDiscriminant(double a, double b, double c)
        {
            return b * b - 4 * a * c;
        }

        private static double[] CalculateTwoRoots(double a, double b, double discriminant)
        {
            double sqrtDiscriminant = Math.Sqrt(discriminant);
            return new double[]
            {
                (-b + sqrtDiscriminant) / (2 * a),
                (-b - sqrtDiscriminant) / (2 * a)
            };
        }

        public static double CalculateCircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным", nameof(radius));

            return Math.PI * radius * radius;
        }

        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        public static double CalculateHypotenuse(double sideA, double sideB)
        {
            if (sideA <= 0 || sideB <= 0)
                throw new ArgumentException("Стороны треугольника должны быть положительными");

            return Math.Sqrt(sideA * sideA + sideB * sideB);
        }

        private static void ValidateNumber(double value, string paramName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentException($"Число не может быть NaN или бесконечностью", paramName);
        }
    }
}
