using System;
 public class secondLargest
{
    public void start()
    {
        int[] numbers = new int [5];
        Console.WriteLine("Enter 5 numbers:");
        for (int i = 0; i < 5; i++)
        {
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }
        int largest=int.MinValue;
        int secondLargest=int.MinValue;
        foreach (int number in numbers)
        {
            if (number > largest)
            {
                secondLargest=largest;
                largest=number;
            }
            else if (number > secondLargest && number != largest)
            {
                secondLargest=number;
            }
        }
        Console.WriteLine("The second largest number is: " + secondLargest);
    }  
}