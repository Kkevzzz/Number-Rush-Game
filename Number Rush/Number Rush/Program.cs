using System;
using System.Threading;

namespace NumberRush
{
    class Program
    {
        static void Main(string[] args)
        {
            // Game title and introduction
            Console.WriteLine("================================");
            Console.WriteLine("    WELCOME TO NUMBER RUSH!     ");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("HOW TO PLAY:");
            Console.WriteLine("- Numbers will fall from the top");
            Console.WriteLine("- Type the TARGET number when you see it");
            Console.WriteLine("- Collect 5 target numbers to win!");
            Console.WriteLine("- Don't let 10 numbers pass by!");
            Console.WriteLine();
            Console.WriteLine("Press any key to start...");
            Console.ReadKey();
            Console.Clear();

            // Main loop to allow replay
            bool playAgain = true;

            while (playAgain)
            {
                // Start the game
                PlayGame();

                // Ask if player wants to play again
                playAgain = AskToPlayAgain();
            }

            // Final goodbye message
            Console.Clear();
            Console.WriteLine("Thanks for playing Number Rush!");
            Console.WriteLine("Goodbye!");
        }

        static void PlayGame()
        {
            // Create a random number generator
            Random random = new Random();

            // Game variables
            int targetNumber = random.Next(1, 10); // The number player needs to find
            int score = 0; // How many target numbers collected
            int missed = 0; // How many numbers passed by
            int numbersShown = 0; // Total numbers displayed

            // Win/lose conditions
            int numbersToWin = 5;
            int maxMissed = 10;

            // Main game loop - continues until win or lose
            while (score < numbersToWin && missed < maxMissed)
            {
                // Generate a random number to show (sometimes it's the target)
                int currentNumber;

                // 30% chance to show the target number
                if (random.Next(1, 101) <= 30)
                {
                    currentNumber = targetNumber;
                }
                else
                {
                    // Show a different random number
                    currentNumber = random.Next(1, 10);
                }

                // Display the game status
                Console.Clear();
                Console.WriteLine("================================");
                Console.WriteLine($"TARGET NUMBER: {targetNumber}");
                Console.WriteLine($"Score: {score}/{numbersToWin} | Missed: {missed}/{maxMissed}");
                Console.WriteLine("================================");
                Console.WriteLine();

                // Show the falling number
                Console.WriteLine("               |");
                Console.WriteLine("               |");
                Console.WriteLine($"              [{currentNumber}]");
                Console.WriteLine("               |");
                Console.WriteLine("               V");
                Console.WriteLine();
                Console.WriteLine("Type the number if it matches the target!");
                Console.Write("Your answer: ");

                // Give player limited time to respond
                // We'll check if they pressed a key within a short time
                DateTime startTime = DateTime.Now;
                string userInput = "";

                // Wait for 1.5 seconds for input
                while ((DateTime.Now - startTime).TotalSeconds < 1.5)
                {
                    if (Console.KeyAvailable)
                    {
                        // Read what the user typed
                        ConsoleKeyInfo key = Console.ReadKey(true);

                        // If they press Enter, stop collecting input
                        if (key.Key == ConsoleKey.Enter)
                        {
                            break;
                        }
                        // Add the character to their input
                        else if (char.IsDigit(key.KeyChar))
                        {
                            userInput += key.KeyChar;
                            Console.Write(key.KeyChar);
                        }
                    }

                    // Small delay to prevent high CPU usage
                    Thread.Sleep(10);
                }

                Console.WriteLine(); // Move to next line
                Console.WriteLine();

                // Check if player's answer is correct
                if (!string.IsNullOrEmpty(userInput))
                {
                    int playerAnswer = int.Parse(userInput);

                    // Did they catch the target number?
                    if (playerAnswer == targetNumber && currentNumber == targetNumber)
                    {
                        // Display success message in GREEN
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("[+] CORRECT! You caught it!");
                        Console.ResetColor(); // Reset color back to default

                        score++; // Increase score

                        // Give a new target number after catching one
                        targetNumber = random.Next(1, 10);
                    }
                    else if (playerAnswer == currentNumber && currentNumber != targetNumber)
                    {
                        // Display error message in RED
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[X] Wrong! That wasn't the target number.");
                        Console.ResetColor(); // Reset color back to default

                        missed++; // Count as missed
                    }
                    else
                    {
                        // Display error message in RED
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[X] Wrong number!");
                        Console.ResetColor(); // Reset color back to default

                        missed++; // Count as missed
                    }
                }
                else
                {
                    // Player didn't type anything
                    if (currentNumber == targetNumber)
                    {
                        // Display error message in RED
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[X] You missed the target number!");
                        Console.ResetColor(); // Reset color back to default

                        missed++; // Count as missed
                    }
                    else
                    {
                        Console.WriteLine("- Number passed by...");
                    }
                }

                numbersShown++;

                // Short pause so player can see the result
                Thread.Sleep(1000);
            }

            // Game Over - Show results
            Console.Clear();
            Console.WriteLine("================================");

            // Check if player won or lost
            if (score >= numbersToWin)
            {
                Console.WriteLine("            YOU WIN!");
                Console.WriteLine($"   You caught {score} target numbers!");
            }
            else
            {
                Console.WriteLine("           GAME OVER");
                Console.WriteLine("  You missed too many numbers!");
                Console.WriteLine($"      Final Score: {score}/{numbersToWin}");
            }

            Console.WriteLine("================================");
            Console.WriteLine();
        }

        static bool AskToPlayAgain()
        {
            // Ask the player if they want to play another round
            Console.WriteLine();
            Console.WriteLine("Would you like to play again? (Y/N)");
            Console.Write("Your choice: ");

            // Get the player's response
            string response = Console.ReadLine().ToUpper();

            // Check if they said yes
            if (response == "Y" || response == "YES")
            {
                Console.Clear();
                return true; // Play again
            }
            else
            {
                return false; // Exit the game
            }
        }
    }
}