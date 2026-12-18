using System;
 public class Fibonacci
{
    public void start()
    {
        int n1 = 0, n2 = 1, n3, i, number;
        Console.Write("Enter the number of elements in the Fibonacci series: ");
        number = Convert.ToInt32(Console.ReadLine());
        Console.Write(n1 + " " + n2 + " "); 
        for (i = 2; i < number; i++)
        {
            n3 = n1 + n2;
            Console.Write(n3 + " ");
            n1 = n2;
            n2 = n3;
        }
    }
}