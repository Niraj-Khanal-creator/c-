using System;
public class GuessGame
{
    public void start()
    {
        Random random =new Random();
        int SecretNumber =random.Next(1,101);
        int guess=0;
        int attempts=0;
        Console.WriteLine("Guess the number between 1 to 100");
        while (SecretNumber != guess)
        {  
          
            Console.WriteLine("Enter your guess");
            guess =Convert.ToInt32(Console.ReadLine());
            attempts++;
            if (guess > SecretNumber)
            {
                 Console.WriteLine("Guess is too High");
            }
            else if (guess < SecretNumber)
            {
                Console.WriteLine("Guess is too low"); 
            }
            else
            {
                Console.WriteLine($"you winn in {attempts} attempts");
            }            
        }
        
    }
}

