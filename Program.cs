using System.Collections.Generic;
Dictionary<string, int> frequencies = new Dictionary<string, int>();

frequencies.Add("код", 2);
frequencies.Add("тест", 1);

Console.WriteLine(frequencies.Count);
Console.WriteLine(frequencies["код"]);
