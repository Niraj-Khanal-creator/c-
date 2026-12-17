using System;

public class Game()
{
 static void Main(string[] args)
    {
        Console.WriteLine("Select which game do you want to play ");
        Console.WriteLine("1:Rock paper and secissiors");
        Console.WriteLine("2:Number guessing game ");
        Console.WriteLine("3:Exit");
        Console.WriteLine("Enter your choice (1 or 2):");
        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 1)
        {
            RockPaper game = new RockPaper();
            game.start();
        }
        else if (choice == 2)
        {
            GuessGame game = new GuessGame();
            game.start();
        }
        else if (choice == 3)
        {
            Console.WriteLine("Goodbye!");
        }
        else
        {
            Console.WriteLine("Invalid choice!");
        }
    }
}