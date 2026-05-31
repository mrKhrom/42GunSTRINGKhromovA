//Task1
static string ConcatenateStrings(string first, string second)
{
    return first + second;
}

//Task2
static string GreetUser(string name, int age)
{
    return $"Hello, {name}! You are {age} years old.\nWelcome to the world of anime adventures!";
}

//Task3
static string GetStringInfo(string input)
{
    return $"Character count: {input.Length}\nUppercase: {input.ToUpper()}\nLowercase: {input.ToLower()}";
}

//Task4
static string GetFirstFiveChars(string input)
{
    if (input.Length < 5) return input;
    return input.Substring(0, 5);
}

//Task5
static System.Text.StringBuilder BuildAnimeSentence(string[] words)
{
    var sb = new System.Text.StringBuilder();
    foreach (var word in words)
    {
        sb.Append(word).Append(" ");
    }
    return sb;
}

//Task6
static string ReplaceWords(string inputString, string wordToReplace, string replacementWord)
{
    return inputString.Replace(wordToReplace, replacementWord);
}

Console.WriteLine("=== Anime String Operations Demo ===");

// Task 1 example
Console.WriteLine("Task 1: " + ConcatenateStrings("Naruto", " Uzumaki"));

// Task 2 example
Console.WriteLine("Task 2: " + GreetUser("Luffy", 19));

// Task 3 example
Console.WriteLine("Task 3:\n" + GetStringInfo("One Piece"));

// Task 4 example
Console.WriteLine("Task 4: " + GetFirstFiveChars("SailorMoon"));

// Task 5 example
string[] animeWords = { "Attack", "on", "Titan" };
var sentenceBuilder = BuildAnimeSentence(animeWords);
Console.WriteLine("Task 5: " + sentenceBuilder.ToString().Trim());

// Task 6 example
Console.WriteLine("Task 6: " + ReplaceWords("Goku is the strongest Saiyan", "Saiyan", "warrior"));
