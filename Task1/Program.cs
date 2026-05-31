/* Завдання 1
Створіть generic-версію методу обчислення максимуму з трьох чисел.
Напишіть код, який використовує generic-метод для різних типів чисел.
*/

using System;

class Program
{
    public static T FindMax<T>(T num1, T num2, T num3) where T : IComparable<T>
    {
        T max = num1;

        if (num2.CompareTo(max) > 0)
        {
            max = num2;
        }
        if (num3.CompareTo(max) > 0)
        {
            max = num3;
        }
        return max;
    }
    static void Main()
    {
        try
        {
            Console.WriteLine("Max in int");
            Console.WriteLine(FindMax(10, 25, 15));

            Console.WriteLine("\nMax in double");
            Console.WriteLine(FindMax(3.15, 7.85, 5.65));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}