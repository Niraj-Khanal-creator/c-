using System;

public class PalindromeNumber
{
   public void start()
    {
       Console.WriteLine("Enter a number to check if it is a palindrone number:");
       int number = Convert.ToInt32(Console.ReadLine());
       int orignalNumber = number;
       int reversedNumber =0;
        while(number != 0){
            int digit=number % 10;
            reversedNumber = reversedNumber * 10 + digit;
            number /= 10;   
        }

        if (orignalNumber == reversedNumber)
        {
            Console.WriteLine($"{orignalNumber} is a palindrome.");
        }
        else
        {
            Console.WriteLine($"{orignalNumber} is not a palindrome.");
        }


    }
}