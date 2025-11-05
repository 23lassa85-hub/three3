using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Программа находит количество сотен и тысяч в числе.");

        Console.Write("Введите натуральное число (n > 999): ");
        int n = Convert.ToInt32(Console.ReadLine());

        // находим количество сотен
        int hundreds = (n / 100) % 10;

        // находим количество тысяч
        int thousands = (n / 1000) % 10;

        Console.WriteLine("Число сотен = " + hundreds);
        Console.WriteLine("Число тысяч = " + thousands);

        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
