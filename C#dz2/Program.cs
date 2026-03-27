using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите число:");
        int n = int.Parse(Console.ReadLine());

        if (n % 2 == 0)
        {
            Console.WriteLine("Четное");
        }
        else
        {
            Console.WriteLine("Не четное");
        }
    }
}