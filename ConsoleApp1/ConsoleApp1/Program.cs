using System;

namespace ConsoleApp1
{
    public class Vector3
    {
        // Координаты вектора
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        // Конструктор, принимающий координаты вектора
        public Vector3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        // Копирующий конструктор
        public Vector3(Vector3 other)
        {
            X = other.X;
            Y = other.Y;
            Z = other.Z;
        }

        // Метод для вычисления длины вектора
        public double Length()
        {
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

        // Метод для вычисления угла между двумя векторами (в радианах)
        public static double Angle(Vector3 v1, Vector3 v2)
        {
            // Вычисление скалярного произведения
            double dotProduct = v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;

            // Вычисление длин векторов
            double lengthProduct = v1.Length() * v2.Length();

            // Проверка на нулевой вектор
            if (lengthProduct == 0)
                throw new InvalidOperationException("Один из векторов имеет нулевую длину, угол между ними не определен.");

            // Косинус угла
            double cosTheta = dotProduct / lengthProduct;

            // Ограничиваем значение косинуса от -1 до 1 для предотвращения погрешностей округления
            cosTheta = Math.Max(-1, Math.Min(1, cosTheta));

            return Math.Acos(cosTheta); // Возвращаем угол в радианах
        }

        // Операция сложения векторов
        public static Vector3 operator +(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
        }

        // Операция вычитания векторов
        public static Vector3 operator -(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
        }

        // Операция скалярного произведения
        public static double operator *(Vector3 v1, Vector3 v2)
        {
            return v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;
        }

        // Операция умножения вектора на целое число
        public static Vector3 operator *(Vector3 v, int scalar)
        {
            return new Vector3(v.X * scalar, v.Y * scalar, v.Z * scalar);
        }

        // Операция деления вектора на целое число
        public static Vector3 operator /(Vector3 v, int scalar)
        {
            if (scalar == 0)
                throw new DivideByZeroException("Невозможно разделить на ноль.");

            return new Vector3(v.X / scalar, v.Y / scalar, v.Z / scalar);
        }

        // Переопределение ToString для удобного вывода
        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                // Пример создания векторов
                Console.WriteLine($"Введите v1 a1:");
                double a1 = double.Parse(Console.ReadLine());
                Console.WriteLine($"Введите v1 b1:");
                double b1 = double.Parse(Console.ReadLine());
                Console.WriteLine($"Введите v1 c1:");
                double c1 = double.Parse(Console.ReadLine());
                Console.WriteLine($"Введите v1 a1:");
                double a2 = double.Parse(Console.ReadLine());
                Console.WriteLine($"Введите v1 b1:");
                double b2 = double.Parse(Console.ReadLine());
                Console.WriteLine($"Введите v1 c1:");
                double c2 = double.Parse(Console.ReadLine());
                Vector3 v1 = new Vector3(a1, b1, c1);  // Вектор v1
                Vector3 v2 = new Vector3(a2, b2, c2);  // Вектор v2

                // Длина вектора v1
                Console.WriteLine($"Длина вектора v1: {v1.Length():F2}");

                // Угол между векторами v1 и v2 (в радианах и градусах)
                double angleRadians = Vector3.Angle(v1, v2);
                double angleDegrees = angleRadians * (180 / Math.PI);
                Console.WriteLine($"Угол между векторами v1 и v2: {angleDegrees:F2} градусов");

                // Операции с векторами
                Vector3 sum = v1 + v2;        // Сложение
                Vector3 diff = v1 - v2;       // Вычитание
                double dotProduct = v1 * v2;  // Скалярное произведение

                // Операции умножения и деления на скаляр
                Vector3 scaled = v1 * 2;      // Умножение на целое число
                Vector3 divided = v2 / 2;     // Деление на целое число

                Console.WriteLine($"Сумма векторов v1 и v2: {sum}");
                Console.WriteLine($"Разность векторов v1 и v2: {diff}");
                Console.WriteLine($"Скалярное произведение v1 и v2: {dotProduct}");
                Console.WriteLine($"Вектор v1, умноженный на 2: {scaled}");
                Console.WriteLine($"Вектор v2, делённый на 2: {divided}");
            }
            catch (Exception ex)
            {
                // Обработка исключений
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
