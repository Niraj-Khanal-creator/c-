using System;

public class ReverseNumber
{
    public void start()
    {
        Console.WriteLine("Enter a number to reverse:");
        int number = Convert.ToInt32(Console.ReadLine());
        int reversedNumber = 0;
        while (number != 0)
        {
            int digit = number % 10;
            reversedNumber = reversedNumber * 10 + digit;
            number /= 10;
        }
        Console.WriteLine($"Reversed number: {reversedNumber}");
    }
}