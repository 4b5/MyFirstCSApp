using System.Collections.Generic;
using System.IO;

Console.WriteLine("Welcome to the Age Calculator!");

List<int> ageHistory = new List<int>();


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
        int age = CalculateAge(birthYear);
        Console.WriteLine("You are " + age + " years old.");
        ageHistory.Add(age);

        SaveLog("Calculated: Born in " + birthYear + " -> Age " + age);
    }
    else
    {
        Console.WriteLine("That is not a valid number. Please try again.");
    }
}

ShowResults(ageHistory);

int CalculateAge(int year)
{
    int currentYear = 2025;
    return currentYear - year;
}

void ShowResults(List<int> history)
{
    // Summary (集計結果)
    Console.WriteLine("\n=== Session Summary ===");

    Console.WriteLine("You calculated " + ageHistory.Count + " people.");

    Console.Write("Ages: ");
    // Show all ages in the list (リストの中身を全部表示)
    foreach (int a in ageHistory)
    {
        Console.Write(a + ", ");
    }
    Console.WriteLine("\nGoodbye!");
}

void SaveLog(string text)
{
    string filePath = "log.txt";
    string textToSave = DateTime.Now + " | " + text + Environment.NewLine;
    
    File.AppendAllText(filePath, textToSave);
    
    Console.WriteLine(">> Log saved to " + filePath);
}