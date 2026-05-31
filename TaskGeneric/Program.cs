/*
 Завдання 3
Створіть метод розширення (extension method) для перевірки чи є
ціле число простим. Напишіть код для тестування методу.
*/

using System;

static class Extension
{
    public static bool isSimple(this int number)
    {
        if (number < 2) return false;

        for (int i = 2; i < number; i++)
        {
            if (number % i == 0)
                return false;
        }
        return true;
    }
}

class Program
{
    static void Main()

    {
        try
        {
            Console.WriteLine(7.isSimple());
            Console.WriteLine(10.isSimple());
            Console.WriteLine(1.isSimple());
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}