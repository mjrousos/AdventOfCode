byte GetByteForChar(char input) =>
    input switch
    {
        '?' => 0,
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6,
        _ => throw new InvalidOperationException($"Invalid character: {input}")
    };

bool CheckKey(byte[] key, string input)
{
    if (key.Length < input.Length)
    {
        throw new InvalidOperationException($"Key length ({key.Length}) does not match input length ({input.Length}).");
    }

    for (var i = 0; i < input.Length; i++)
    {
        var inputByte = GetByteForChar(input[i]);
        if (inputByte != key[i] && inputByte != 0)
        {
            if (key[i] == 0)
            {
                key[i] = inputByte;
            }
            else
            {
                return false;
            }
        }
    }

    return true;
}

int FindShortestKey(string input)
{
    var key = new byte[0];
    var solutionFound = false;

    while (key.Length < input.Length && !solutionFound)
    {
        key = new byte[key.Length + 1];

        var index = 0;
        solutionFound = true;

        while (index < input.Length)
        {
            if (!CheckKey(key, input[index..Math.Min(index + key.Length, input.Length)]))
            {
                solutionFound = false;
                break;
            }

            index += key.Length;
        }
    }    

    if (!solutionFound)
    {
        throw new InvalidOperationException("No valid key found.");
    }

    return key.Length;
}

var totalLength = 0;
foreach (var line in File.ReadAllLines("input.txt"))
{
    var keyLength = FindShortestKey(line);
    totalLength += keyLength;
    Console.WriteLine($"Key length for {line}: {keyLength}");
}

Console.WriteLine();
Console.WriteLine($"Total key length: {totalLength}");

var longInput = File.ReadAllText("input.txt").Replace("\n", "").Replace("\r", "");
var longKeyLength = FindShortestKey(longInput);
Console.WriteLine($"Key length for long input: {longKeyLength}");