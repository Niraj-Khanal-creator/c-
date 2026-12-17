
using System;
public class  RockPaper
{
   public void start()
    {
        string playAgain = "";
        playAgain = playAgain.ToUpper();
        Random random = new Random();

        string[] choices = { "ROCK", "PAPER", "SCISSORS" };

        Console.WriteLine("Rock Paper Scissors Game");

        while (playAgain != "NO")
        {
            Console.WriteLine("\nEnter your choice (rock, paper, or scissors):");
            string userChoice = Console.ReadLine().ToUpper();

            string computerChoice = choices[random.Next(choices.Length)];

            Console.WriteLine($"Computer chose: {computerChoice}");

            if (userChoice == computerChoice)
            {
                Console.WriteLine($"It's a tie! Both chose {userChoice}.");
            }
            else if ((userChoice == "ROCK" && computerChoice == "SCISSORS") ||
                     (userChoice == "PAPER" && computerChoice == "ROCK") ||
                     (userChoice == "SCISSORS" && computerChoice == "PAPER"))
            {
                Console.WriteLine($"You win! {userChoice} beats {computerChoice}.");
            }
            else if (userChoice == "ROCK" || userChoice == "PAPER" || userChoice == "SCISSORS")
            {
                Console.WriteLine($"You lose! {computerChoice} beats {userChoice}.");
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }

            Console.WriteLine("\nDo you want to play again? (yes/no)");
            playAgain = Console.ReadLine().ToUpper();
        }

        Console.WriteLine("Thanks for playing!");
    }
}
