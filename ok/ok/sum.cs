using System;

public class Twonumber
{
	public static void Main(string[] args)
	{
		int a, b, sum;
		Console.WriteLine("Enter first number:");
		a = Convert.ToInt32(Console.ReadLine());
		Console.WriteLine("Enter second number:");
		b = Convert.ToInt32(Console.ReadLine());
		sum = a + b;
		Console.WriteLine("Sum of {0} and {1} is: {2}", a, b, sum);
    }
}
