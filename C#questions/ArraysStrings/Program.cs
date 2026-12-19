using System;
public class BasicLogic{
    public static void Main(string[] args)
    {
        {
            Console.WriteLine("Select which logic do you want to Run ");
            Console.WriteLine("1:Armstrong number");
            Console.WriteLine("2:Fibbonacci series");
            Console.WriteLine("3:second largest number");
            Console.WriteLine("4:Count vowels");
            Console.WriteLine("5:Anagram check");
            Console.WriteLine("6:Remove duplicates");
            Console.WriteLine("7:Missing number");
            Console.WriteLine("8:Exit");
            Console.WriteLine("Enter your choice (1 to 8):");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Armstrong Armstrong =new Armstrong();
                    Armstrong.Start();
                    break;
                case 2:
                    Fibonacci fib = new Fibonacci();
                    fib.start();
                    break;
                case 3:
                    secondLargest secondLargest = new secondLargest();
                    secondLargest.start();
                    break ;
                case 4:
                    CountVowels countVowels = new CountVowels();
                    countVowels.Start();
                    break;
                case 5:
                    Anagram anagram = new Anagram();
                    anagram.Start();
                    break;
                case 6:
                    break;
                case 7:
                    break;             
                case 8:
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}

