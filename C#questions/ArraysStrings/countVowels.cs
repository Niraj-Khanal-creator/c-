using System;
public class CountVowels
{
    public void Start()
    {
        Console.WriteLine("Enter a String to count the vowels:");
        string input = Convert.ToString(Console.ReadLine());
        input = input.ToLower();
        int vowelCount = 0;
        foreach (char c in input)
        {
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
            {
                vowelCount++;
                Console.Write(c + " ");
            }
        }
        Console.WriteLine();
        Console.WriteLine($"The number of vowels in the string {input} is: {vowelCount}");
    }
}