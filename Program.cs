HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };
System.Console.Write("Слово для добавления в исключения");
string a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Add(a))
{
    Console.WriteLine("Исключение добавлено");
}
else{
    Console.WriteLine("Такое исключение уже есть");}
System.Console.Write("Слово для удаления из исключений");
string b = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Remove(b))
{
    Console.WriteLine("Исключение удалено");
}
else
{
    Console.WriteLine("Такого исключения нет");
}

   Console.Write("Введите текст: ");
   string text = Console.ReadLine() ?? "";

   string[] words = text.ToLowerInvariant()
       .Split(' ', StringSplitOptions.RemoveEmptyEntries);
Dictionary<string, int> dict = new Dictionary<string, int>();
for (int i = 0; i < words.Length; i++)
{
    if (!excludedWords.Contains(words[i]))
    {
    AddWord(dict, words[i]);;
    }
}
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {words.Length}");
Console.WriteLine($"Пропущено слов: {words.Length - SumFrequencies(dict) }");
Console.WriteLine($"Учтено слов: {SumFrequencies(dict)}");
Console.WriteLine($"Разных учтённых слов: {dict.Count}");
Console.WriteLine("Частоты слов:");
PrintFrequencies(dict);

Console.Write("Слово для поиска: ");
string d = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (dict.TryGetValue(d, out int found))
    Console.WriteLine($"Количество вхождений: {found}");
else
    Console.WriteLine("Слово не найдено");

void PrintFrequencies(Dictionary<string, int> frequencies)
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




void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}




int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;
    foreach (KeyValuePair<string, int> entry in frequencies)
        sum += entry.Value;
    return sum;
}



Dictionary<string, int> test = new Dictionary<string, int>();

Console.WriteLine(SumFrequencies(test));
PrintFrequencies(test);

AddWord(test, "код");
AddWord(test, "код");
AddWord(test, "тест");

Console.WriteLine(test.Count);
Console.WriteLine(test["код"]);
Console.WriteLine(SumFrequencies(test));
Console.WriteLine(test.ContainsKey("план"));



