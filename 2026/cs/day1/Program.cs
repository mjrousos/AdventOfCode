var counter = File.ReadAllLines("input1.txt")
    .Select(int.Parse)
    .CountBy(id => id);

var first = (Id: 0, Count: 0);
var second = (Id: 0, Count: 0);
var third = (Id: 0, Count: 0);

var least = (Id: 0, Count: 0);
var secondLeast = (Id: 0, Count: 0);
var thirdLeast = (Id: 0, Count: 0);

foreach (var (id, count) in counter)
{
    if (count > first.Count)
    {
        (third, second, first) = (second, first, (Id: id, Count: count));
    }
    else if (count > second.Count)
    {
        (third, second) = (second, (Id: id, Count: count));
    }
    else if (count > third.Count)
    {
        third = (Id: id, Count: count);
    }

    if (count < least.Count || least.Count == 0)
    {
        (thirdLeast, secondLeast, least) = (secondLeast, least, (Id: id, Count: count));
    }
    else if (count < secondLeast.Count || secondLeast.Count == 0)
    {
        (thirdLeast, secondLeast) = (secondLeast, (Id: id, Count: count));
    }
    else if (count < thirdLeast.Count || thirdLeast.Count == 0)
    {
        thirdLeast = (Id: id, Count: count);
    }
}

Console.WriteLine($"First: {first.Id} ({first.Count}), Second: {second.Id} ({second.Count}), Third: {third.Id} ({third.Count})");
Console.WriteLine($"Product: {first.Id * second.Id * third.Id}");
Console.WriteLine();
Console.WriteLine($"Least: {least.Id} ({least.Count}), Second Least: {secondLeast.Id} ({secondLeast.Count}), Third Least: {thirdLeast.Id} ({thirdLeast.Count})");
Console.WriteLine($"Product: {least.Id * secondLeast.Id * thirdLeast.Id}");
