using System.Collections.Generic;
using System.Reflection;
void PrintFrequencies(Directory<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}
void AddWorld(Directory<string, int> frequencies, string word)
{
    if (frequencies.TruGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}
HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" }
Console.WriteLine("Слово для добавления в исключения:");
string wordToAdd = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Add(wordToAdd))
{
    Console.WriteLine("Исключение добавлено");
}
else
{
    Console.WriteLine("Такое исключение уже есть");
}