using System.Collections.Concurrent;

var counter = new ConcurrentDictionary<int, int>();

foreach(int id in (await File.ReadAllLinesAsync("input1.txt"))
    .Select(l => int.Parse(l)))
{
    counter.AddOrUpdate(id, 1, (_, oldValue) => oldValue + 1);
}

var first = new KeyValuePair<int, int>();
var second = new KeyValuePair<int, int>();
var third = new KeyValuePair<int, int>();

var least = new KeyValuePair<int, int>();
var secondLeast = new KeyValuePair<int, int>();
var thirdLeast = new KeyValuePair<int, int>();

foreach (var kvp in counter)
{
    if (kvp.Value > first.Value)
    {
        (third, second, first) = (second, first, kvp);
    }
    else if (kvp.Value > second.Value)
    {
        (third, second) = (second, kvp);
    }
    else if (kvp.Value > third.Value)
    {
        third = kvp;
    }

    if (kvp.Value < least.Value || least.Value == 0)
    {
        (thirdLeast, secondLeast, least) = (secondLeast, least, kvp);
    }
    else if (kvp.Value < secondLeast.Value || secondLeast.Value == 0)
    {
        (thirdLeast, secondLeast) = (secondLeast, kvp);
    }
    else if (kvp.Value < thirdLeast.Value || thirdLeast.Value == 0)
    {
        thirdLeast = kvp;
    }
}

Console.WriteLine($"First: {first.Key} ({first.Value}), Second: {second.Key} ({second.Value}), Third: {third.Key} ({third.Value})");
Console.WriteLine($"Product: {first.Key * second.Key * third.Key}");
Console.WriteLine();
Console.WriteLine($"Least: {least.Key} ({least.Value}), Second Least: {secondLeast.Key} ({secondLeast.Value}), Third Least: {thirdLeast.Key} ({thirdLeast.Value})");
Console.WriteLine($"Product: {least.Key * secondLeast.Key * thirdLeast.Key}");
