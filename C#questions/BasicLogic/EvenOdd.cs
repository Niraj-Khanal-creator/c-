using System;
public class EvenOdd
{
    public void start()
    {
        Console.WriteLine("Enter a number to check if it is even or odd:");
        int number = Convert.ToInt32(Console.ReadLine());
        if (number %2==0)
            {
            Console.WriteLine($"{number} is an even number.");
            }
            else
            {
                Console.WriteLine($"{number} is an odd number.");
            }
    } 
}  
