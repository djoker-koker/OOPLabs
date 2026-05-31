using System;
using System.Numerics;

namespace Study.LabWork1.Features.Task1
{
    /// <summary>
    /// Рациональное число в виде несократимой дроби.
    /// </summary>
    public class RationalNumber : IEquatable<RationalNumber>, IComparable<RationalNumber>
    {
        /// <summary>
        /// Числитель дроби.
        /// </summary>
        public long Numerator { get; }

        /// <summary>
        /// Знаменатель дроби.
        /// </summary>
        public long Denominator { get; }

        /// <summary>
        /// Создает рациональное число и приводит дробь к нормальной форме.
        /// </summary>
        /// <param name="numerator">Числитель дроби.</param>
        /// <param name="denominator">Знаменатель дроби.</param>
        /// <exception cref="DivideByZeroException">Знаменатель равен нулю.</exception>
        public RationalNumber(long numerator, long denominator)
        {
            if (denominator == 0)
            {
                throw new DivideByZeroException("Знаменатель рационального числа не может быть равен нулю.");
            }

            if (numerator == 0)
            {
                Numerator = 0;
                Denominator = 1;
                return;
            }

            long sign = denominator < 0 ? -1 : 1;
            long greatestCommonDivisor = GetGreatestCommonDivisor(Math.Abs(numerator), Math.Abs(denominator));

            Numerator = sign * numerator / greatestCommonDivisor;
            Denominator = Math.Abs(denominator) / greatestCommonDivisor;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Строка в формате "числитель/знаменатель" или целое число.</returns>
        public override string ToString()
        {
            return Denominator == 1 ? Numerator.ToString() : $"{Numerator}/{Denominator}";
        }

        /// <summary>
        /// Складывает два рациональных числа.
        /// </summary>
        public static RationalNumber operator +(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            return new RationalNumber(
                first.Numerator * second.Denominator + second.Numerator * first.Denominator,
                first.Denominator * second.Denominator);
        }

        /// <summary>
        /// Вычитает второе рациональное число из первого.
        /// </summary>
        public static RationalNumber operator -(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            return new RationalNumber(
                first.Numerator * second.Denominator - second.Numerator * first.Denominator,
                first.Denominator * second.Denominator);
        }

        /// <summary>
        /// Меняет знак рационального числа.
        /// </summary>
        public static RationalNumber operator -(RationalNumber number)
        {
            ThrowIfNull(number);

            return new RationalNumber(-number.Numerator, number.Denominator);
        }

        /// <summary>
        /// Умножает два рациональных числа.
        /// </summary>
        public static RationalNumber operator *(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            return new RationalNumber(
                first.Numerator * second.Numerator,
                first.Denominator * second.Denominator);
        }

        /// <summary>
        /// Делит первое рациональное число на второе.
        /// </summary>
        /// <exception cref="DivideByZeroException">Второе число равно нулю.</exception>
        public static RationalNumber operator /(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            if (second.Numerator == 0)
            {
                throw new DivideByZeroException("Нельзя делить на рациональное число, равное нулю.");
            }

            return new RationalNumber(
                first.Numerator * second.Denominator,
                first.Denominator * second.Numerator);
        }

        /// <summary>
        /// Проверяет равенство двух рациональных чисел.
        /// </summary>
        public static bool operator ==(RationalNumber first, RationalNumber second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (first is null || second is null)
            {
                return false;
            }

            return first.Numerator == second.Numerator && first.Denominator == second.Denominator;
        }

        /// <summary>
        /// Проверяет неравенство двух рациональных чисел.
        /// </summary>
        public static bool operator !=(RationalNumber first, RationalNumber second)
        {
            return !(first == second);
        }

        /// <summary>
        /// Проверяет, что первое рациональное число меньше второго.
        /// </summary>
        public static bool operator <(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            return first.CompareTo(second) < 0;
        }

        /// <summary>
        /// Проверяет, что первое рациональное число больше второго.
        /// </summary>
        public static bool operator >(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            return first.CompareTo(second) > 0;
        }

        /// <summary>
        /// Проверяет, что первое рациональное число меньше или равно второму.
        /// </summary>
        public static bool operator <=(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            return first.CompareTo(second) <= 0;
        }

        /// <summary>
        /// Проверяет, что первое рациональное число больше или равно второму.
        /// </summary>
        public static bool operator >=(RationalNumber first, RationalNumber second)
        {
            ThrowIfNull(first);
            ThrowIfNull(second);

            return first.CompareTo(second) >= 0;
        }

        /// <summary>
        /// Сравнивает текущее рациональное число с другим.
        /// </summary>
        /// <param name="other">Рациональное число для сравнения.</param>
        /// <returns>Отрицательное число, ноль или положительное число согласно результату сравнения.</returns>
        public int CompareTo(RationalNumber other)
        {
            ThrowIfNull(other);

            BigInteger firstValue = new BigInteger(Numerator) * other.Denominator;
            BigInteger secondValue = new BigInteger(other.Numerator) * Denominator;

            return firstValue.CompareTo(secondValue);
        }

        /// <summary>
        /// Проверяет равенство текущего рационального числа с другим.
        /// </summary>
        /// <param name="other">Рациональное число для сравнения.</param>
        /// <returns>True, если рациональные числа равны.</returns>
        public bool Equals(RationalNumber other)
        {
            return this == other;
        }

        /// <summary>
        /// Проверяет равенство текущего рационального числа с объектом.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>True, если объект является равным рациональным числом.</returns>
        public override bool Equals(object obj)
        {
            return Equals(obj as RationalNumber);
        }

        /// <summary>
        /// Возвращает хэш-код рационального числа.
        /// </summary>
        /// <returns>Хэш-код нормализованных числителя и знаменателя.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(Numerator, Denominator);
        }

        private static long GetGreatestCommonDivisor(long first, long second)
        {
            while (second != 0)
            {
                long remainder = first % second;
                first = second;
                second = remainder;
            }

            return first;
        }

        private static void ThrowIfNull(RationalNumber number)
        {
            if (number is null)
            {
                throw new ArgumentNullException(nameof(number));
            }
        }
    }
}
