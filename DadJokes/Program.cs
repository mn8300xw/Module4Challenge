using System;
class Program

{
    static void Main(string[] args)
    {
        Random rnd = new();
        string[] dadJokes = [
            "Did you hear about the circus fire? It was in tents!",
             "How do you catch a squirrel? Climb a tree and act like a nut!",
            "I told my wife she should embrace her mistakes. She gave me a hug.",
            "Why don't eggs tell jokes? They might crack up!",
            "I would avoid the sushi if I was you. It’s a little fishy.",
            "Want to hear a joke about construction? I’m still working on it.",
            "I used to play piano by ear, but now I use my hands.",
            "Why did the scarecrow win an award? Because he was outstanding in his field!",
            "Why don't scientists trust atoms? Because they make up everything!",
            "Why did the bicycle fall over? Because it was two-tired!",
            "What do you call fake spaghetti? An impasta!",
            "Why did the math book look sad? Because it had too many problems."
        ];

        // Display 2 random dad jokes
        for (int i = 0; i < 2; i++)
        {
            int mIndex = rnd.Next(dadJokes.Length);
            Console.WriteLine(dadJokes[mIndex]);
        }

        // While loop to show more jokes
        while (true)
        {
            Console.Write("see another joke? (y/n): ");
            string? response = Console.ReadLine()?.Trim().ToLower();

                if (response == "y")
                {
                    int mIndex = rnd.Next(dadJokes.Length);
                    Console.WriteLine(dadJokes[mIndex]);
                }
                else if (response == "n")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
                }
        }
    }
}