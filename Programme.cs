Console.WriteLine("Welcome to the Age Calculator!");

// infinite loop (無限ループ)
while (true)
{
    Console.WriteLine("\n----------------------------------");
    Console.WriteLine("Enter your birth year (or type 'exit' to quit):");
    
    string? input = Console.ReadLine();

    // Check if user wants to quit
    if (input == "exit")
    {
        Console.WriteLine("Goodbye! See you later.");
        break; // Loopを脱出します
    }

    int birthYear;
    // Try to parse the number
    bool isSuccess = int.TryParse(input, out birthYear);

    if (isSuccess)
    {
        int age = 2025 - birthYear;
        Console.WriteLine("You are " + age + " years old.");
    }
    else
    {
        Console.WriteLine("That is not a valid number. Please try again.");
    }
}