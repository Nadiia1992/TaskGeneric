/*
 Завдання 2
Створіть generic-версію методу пошуку суми елементів у масиві.
Напишіть код, який використовує generic-метод для різних типів масивів.
 */

using System;
using System.Numerics;

class Program
{
    public static T SumArray<T>(T[] arr) where T : INumber<T>
    {
        if (arr == null || arr.Length == 0)
            return default;


        T sum = default;

        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];

        }
        return sum;
    }


    static void Main()
    {
        try
        {

            int[] nums = { 1, 2, 5, 8, 7, 33, 54 };
            double[] nums2 = { 1.5, 2.2, 0.8, 9.2, 3.8 };


            double res1 = SumArray(nums);
            double res2 = SumArray(nums2);

            Console.WriteLine("Sum of int Array:" + res1);
            Console.WriteLine("Sum of double Array:" + res2);


        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}