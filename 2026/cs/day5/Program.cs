using System.Text.RegularExpressions;
using Operations;

partial class Program
{
    [GeneratedRegex(@"\[\S*\]")]
    private static partial Regex  OperationRegex();

    private const int Iterations = 3;

    static void Main()
    {
        var input = File.ReadAllText("input.txt");

        var operations = OperationRegex().Matches(input).Select(m => 
        {
            if (Operation.TryParse(m.Value, out var op))
            {
                return op;
            }
            throw new InvalidOperationException($"Invalid operation: {m.Value}");
        });

        var visitedNumbers = new HashSet<int>();
        var toVisitNumbers = new HashSet<int> { 0 };

        for (var i = 0; i < Iterations; i++)
        {
            var numbersToVisit = toVisitNumbers.ToArray();
            visitedNumbers.UnionWith(numbersToVisit);
            toVisitNumbers.Clear();

            foreach (var number in numbersToVisit)
            {
                foreach (var op in operations)
                {
                    if (op is null)
                    {
                        continue;
                    }

                    var result = op.Apply(number);
                    if (!visitedNumbers.Contains(result))
                    {
                        toVisitNumbers.Add(result);
                    }   
                }
            }
        }

        visitedNumbers.UnionWith(toVisitNumbers);
        Console.WriteLine($"PART 1 - Reachable numbers: {string.Join(", ", visitedNumbers)}");
        Console.WriteLine($"PART 1 - Sum: {visitedNumbers.Sum()}");

        visitedNumbers.Clear();
        toVisitNumbers.Clear();
        toVisitNumbers.Add(0);

        while (toVisitNumbers.Count > 0)
        {
            var numbersToVisit = toVisitNumbers.ToArray();
            visitedNumbers.UnionWith(numbersToVisit);
            toVisitNumbers.Clear();

            foreach (var number in numbersToVisit)
            {
                foreach (var op in operations)
                {
                    if (op is null)
                    {
                        continue;
                    }

                    var result = op.Apply(number);
                    if (result < 10_000 && !visitedNumbers.Contains(result))
                    {
                        toVisitNumbers.Add(result);
                    }   
                }
            }
        }

        Console.WriteLine($"PART 2 - Reachable numbers count: {visitedNumbers.Count}");
        Console.WriteLine($"PART 2 - Sum: {visitedNumbers.Sum()}");
    }
}