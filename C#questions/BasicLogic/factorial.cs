using System;

public class Factorial
{
    public void start()
    {
        Console.WriteLine("Enter a Number to find its factorial:");
        int number = Convert.ToInt32(Console.ReadLine());
        if (number < 0)
        {
            Console.WriteLine("Factorial is not defined for negative numbers.");
            return;
        }
        int factorial=1;
        for (int i = 1; i <= number; i++)
        {
            factorial = factorial*i;
            if (factorial == 0)
            {
                factorial = 1;
            }
        }
        Console.WriteLine($"Factorial of {number} is: {factorial}");
    }
}