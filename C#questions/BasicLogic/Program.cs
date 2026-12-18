using System;
public class BasicLogic{
    public static void Main(string[] args)
    {
        {
            Console.WriteLine("Select which logic do you want to Run ");
            Console.WriteLine("1:Even or Odd");
            Console.WriteLine("2:Largest of three numbers");
            Console.WriteLine("3:Reverse for a number");
            Console.WriteLine("4:Palindrome");
            Console.WriteLine("5:Sum of digits");
            Console.WriteLine("6:Multiplication table");
            Console.WriteLine("7:Factorial");
            Console.WriteLine("8:Prime number");
            Console.WriteLine("9:Exit");
            Console.WriteLine("Enter your choice (1 to 9):");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    EvenOdd evenOdd = new EvenOdd();
                    evenOdd.start();
                    break;
                case 2:
                    LargestOfThree LargestOfThree = new LargestOfThree();
                    LargestOfThree.start();
                    break;
                case 3:
                    ReverseNumber reverseNumber = new ReverseNumber();
                    reverseNumber.start();
                    break ;
                case 4:
                    PalindromeNumber palindrome =new PalindromeNumber();
                    palindrome.start();
                    break;
                case 5:
                    SumOfDigit sumOfDigit = new SumOfDigit();  
                    sumOfDigit.Start();
                    break;
                case 6:
                    MultiplicationTable multiplicationTable = new MultiplicationTable();   
                    multiplicationTable.start();
                    break;
                case 7:
                    Factorial factorial = new Factorial();
                    factorial.start();
                    break;
                case 8:
                    PrimeNumber primeNumber = new PrimeNumber();    
                    primeNumber.Start();
                    break;              
                case 9:
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }


            }
}
}
