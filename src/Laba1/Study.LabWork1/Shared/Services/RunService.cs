using Study.LabWork1.Features.Task1;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1()
    {
        var first = new RationalNumber(1, 2);
        var second = new RationalNumber(3, 4);

        Console.WriteLine($"Первое число: {first}");
        Console.WriteLine($"Второе число: {second}");
        Console.WriteLine($"{first} + {second} = {first + second}");
        Console.WriteLine($"{first} - {second} = {first - second}");
        Console.WriteLine($"{first} * {second} = {first * second}");
        Console.WriteLine($"{first} / {second} = {first / second}");
        Console.WriteLine($"{first} < {second}: {first < second}");
        Console.WriteLine($"Сокращение 5/10: {new RationalNumber(5, 10)}");
        Console.WriteLine($"Отрицательный знаменатель 2/-6: {new RationalNumber(2, -6)}");
    }

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2() => throw new NotImplementedException();

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3() => throw new NotImplementedException();
}
