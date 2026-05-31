/*
 Завдання 4
Створіть метод розширення (extension method) для підрахунку
кількості голосних у рядку. Напишіть код для тестування методу.
*/

using System;

public static class StringExtension
{
    public static int VowelCount(this string str)
    {
        int count = 0;
        string vowels = "aeiouAEIOU";

        for (int i = 0; i < str.Length; i++)
        {
            if (vowels.Contains(str[i]))
                count++;
        }
        return count;
    }
}

class Program
{
    static void Main()
    {
        string text = "Hello World";

        Console.WriteLine(text.VowelCount());
    }
}
    