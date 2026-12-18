using System;

class LargestOfThree
{
   public void start()
    {
        Console.WriteLine("enter three number to find the largest number");
        int num1 = Convert.ToInt32(Console.ReadLine());
        int num2 =Convert.ToInt32(Console.ReadLine());
        int num3 = Convert.ToInt32(Console.ReadLine());
        if (num1 > num2 && num1>num3)
        {
            Console.WriteLine($"{num1} is the largest number");
        }
        else if (num2 > num1 && num2>num3)
        {
            Console.WriteLine($"{num2} is the largest number");
        }
        else
        {
            Console.WriteLine($"{num3} is the largest number");
        }

    }
}