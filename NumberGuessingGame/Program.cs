using System;

namespace NumberGuessingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int max = 100; // max limit number to guess
            int min = 0; // min limit number to guess
            int guess = 0; // Correct Random number
            int guesses = 0; // User guesss
            int number = 0;
            bool playing = true;
            string responce = " ";

            while (playing)
            {
                guess = 0;
                guesses = 0;
                number = random.Next(min, max + 1);

                while (guesses != number)
                {
                    Console.Write("Guess any Number (" + min + "-" + max + "): ");
                    guesses = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Guesses: " + (guess + 1));

                    if (guesses > number)
                    {
                        Console.WriteLine("Your guess is too high");
                    }
                    else if (guesses < number)
                    {
                        Console.WriteLine("Your guess is too low");
                    }
                    guess++;

                }
                Console.WriteLine("Number: "+ number);
                Console.WriteLine("YOU RIGHT!!");
                Console.WriteLine("Number of attempt to guesses: " + guess);

                Console.WriteLine("Would you like to play again? (Y/N)");
                responce = Console.ReadLine();

                if (responce == "Y" || responce == "y") 
                {
                    playing = true;
                }
                else
                {
                    playing = false;
                }

            }
            Console.WriteLine("Thank for playing!!");

            Console.ReadKey();

        }
    }
}
