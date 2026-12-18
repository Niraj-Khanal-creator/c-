using System;

public class Armstrong
{
    public void Start()
    {
        Console.WriteLine("Enter a number to check if it is an Armstrong number:");
        int number =Convert.ToInt32(Console.ReadLine());
        int originalNumber = number;
        int sum =0;
        while (number !=0){
            int remainder =number%10;
            sum = sum +(remainder*remainder*remainder);
            number = number/10;
        }
        if (sum == originalNumber)
        {
            Console.WriteLine($"{originalNumber} is an Armstrong number.");
        }
        else
        {
            Console.WriteLine($"{originalNumber} is not an Armstrong number.");
        }
    }
}