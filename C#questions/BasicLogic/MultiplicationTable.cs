using System;

public class MultiplicationTable
{
    public void start()
    {
    Console.WriteLine("Enter a number to Generate its Multipliaction Table:");
    int number =Convert.ToInt32(Console.ReadLine());
    for (int i=1; i<=10;i++)
    {
        Console.WriteLine($"{number}x{i}={number*i}");
    }
    }
}