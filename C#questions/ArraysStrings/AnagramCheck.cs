using System;
public class Anagram
{
    public void Start()
    {
        string str1, str2;
        Console.WriteLine("Enter the first string:");
        str1 = Console.ReadLine();
        Console.WriteLine("Enter the second string:");
        str2 = Console.ReadLine();
        if (IsAnagram(str1, str2))
        {
            Console.WriteLine($"'{str1}' and '{str2}' are anagrams.");
        }
        else
        {
            Console.WriteLine($"'{str1}' and '{str2}' are not anagrams.");
        }
    }
        public bool IsAnagram(string str1, string str2)
             {
                char[] arr1 = str1.ToLower().Replace(" ", "").ToCharArray();
                char[] arr2 = str2.ToLower().Replace(" ", "").ToCharArray();

                Array.Sort(arr1);
                Array.Sort(arr2);

                return new string(arr1) == new string(arr2);
        }
}