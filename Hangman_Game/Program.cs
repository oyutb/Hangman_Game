namespace Hangman
{
    class Program
    {
        static void Main()
        {
            List<string> wordList = new List<string>
            {
                "dog",
                "cat",
                "bird",
                "fish",
                "lion",
                "wolf",
                "crocodile",
                "elephant",
                "tiger",
                "parrot",
                "penguin",
                "bear",
                "dolphin",
                "whale",
                "hamster",
                "squirrel",
                "koala",
                "giraffe",
                "gazelle",
                "panda"
            };
            
            string[] hangmanStages =
            {
                
                @"
   _______
  |       |
  |
  |
  |
  |
  |
  |
 _|_

",

                @"
   _______
  |       |
  |     .---.
  |    | o o |    
  |     '---'
  |
  |
  |
 _|_

",

                @"
   _______
  |       |
  |     .---.
  |    | o o |
  |     '---'
  |       |
  |       |
  |       
 _|_

",

                @"
   _______
  |       |
  |     .---.
  |    | o o |
  |     '---'
  |      /|
  |       |
  |      
 _|_

",

                @"
   _______
  |       |
  |     .---.
  |    | o o |
  |     '---'
  |      /|\
  |       |
  |       
 _|_

",

                @"
   _______
  |       |
  |     .---.
  |    | o o |
  |     '---'
  |      /|\
  |       |
  |      /
 _|_

",

                @"
   _______
  |       |
  |     .---.
  |    | o o |
  |     '---'
  |      /|\
  |       |
  |      / \
 _|_

",

                @"
GAME OVER
   _______
  |       |
  |     .---.
  |    | x x |
  |     '---'
  |      /|\
  |       |
  |      / \
 _|_

",
                @"

   ____________
  '._==_==_==_.'
  .-\:       /-.
 | (|:.      |) |
  '-|:WINNER |-'
    \::.     /
     '::.  .'
       )  (
     _.'  '._
     \======/

"            };

            int randomFromList = Random.Shared.Next(0, wordList.Count);
            string wordToGuess = wordList[randomFromList];

            char[] wordStorage = new char[wordToGuess.Length];

            for (int i = 0; i < wordStorage.Length; i++)
            {
                wordStorage[i] = '_';
            }

            int maxAttempts = 7;
            int attemptsLeft = maxAttempts;
            

            while (attemptsLeft > 0 && new string(wordStorage) != wordToGuess)
            {
                Console.Clear();
                Console.WriteLine("(for testing) The word to guess is: " + wordToGuess);
                
                int wrongGuesses = maxAttempts - attemptsLeft;
                
                Console.WriteLine(hangmanStages[wrongGuesses]);
                
                Console.WriteLine("\nGuess the word: " + new string(wordStorage));
                Console.WriteLine("Attempts left: " + attemptsLeft);
                Console.WriteLine("Enter a letter: ");

                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter a letter.");
                    continue;
                }

                char userGuess = input[0];

                bool foundLetter = false;

                for (int i = 0; i < wordToGuess.Length; i++)
                {
                    if (wordToGuess[i] == userGuess)
                    {
                        wordStorage[i] = userGuess;
                        foundLetter = true;
                    }
                }

                if (!foundLetter)
                {
                    attemptsLeft--;
                    Console.WriteLine("Wrong guess!");
                }
                else
                {
                    Console.WriteLine("Correct guess!");
                }
            }

            Console.WriteLine();

            if (new string(wordStorage) == wordToGuess)
            {   
                Console.Clear();
                Console.WriteLine(hangmanStages[8]);
                Console.WriteLine("You won! The word was: " + wordToGuess);
            }
            else
            {
                Console.Clear();
                Console.WriteLine(hangmanStages[7]);
                Console.WriteLine("You lost! The word was: " + wordToGuess);
            }
        }
    }
}