using System;

public class SumOfDigit
{
    public void Start()
    {
        Console.WriteLine("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());
        int sum = 0;
        while (number !=0)
        {
            sum = sum + number %10;
            number = number/10;
        }
        Console.WriteLine("Sum of digits: " + sum);

    }
}