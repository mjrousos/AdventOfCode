using System.IO;

var lines = File.ReadAllLines("input.txt");

var width = lines[0].Length;
var height = lines.Length;

var positions = new bool[width, height];

for (var y = 0; y < height; y++)
{
    if (lines[y].Length != width) throw new InvalidOperationException("Non-rectangular input!");

    for (var x = 0; x < width; x++)
    {
        positions[x, y] = lines[y][x] == '#';
    }
}

var squareCount = 0;
var rotatedSquareCount = 0;

for (var x = 0; x < width; x++)
{
    for (var y = 0; y < height; y++)
    {
        squareCount += CountSquares(positions, (x, y));
        rotatedSquareCount += CountRotatedSquares(positions, (x, y));
    }
}
Console.WriteLine($"Total squares: {squareCount}");
Console.WriteLine($"Total rotated squares: {rotatedSquareCount}");

int CountSquares(bool[,] positions, (int x, int y) topLeft)
{
    if (!positions[topLeft.x, topLeft.y])
    {
        return 0;
    }

    var count = 0;

    for (var i = 1; i + topLeft.x < positions.GetLength(0) && i + topLeft.y < positions.GetLength(1); i++)
    {
        if (
            positions[topLeft.x + i, topLeft.y] &&
            positions[topLeft.x, topLeft.y + i] &&
            positions[topLeft.x + i, topLeft.y + i])
        {
            count++;
        }
    }
    return count;
}

int CountRotatedSquares(bool[,] positions, (int x, int y) topLeft)
{
    if (!positions[topLeft.x, topLeft.y])
    {
        return 0;
    }

    var count = 0;

    for (var xdiff = 1; topLeft.x + xdiff < positions.GetLength(0); xdiff++)
    {
        for (var ydiff = 0; topLeft.y + ydiff < positions.GetLength(1); ydiff++)
        {
            if (xdiff == 0 && ydiff == 0) continue;

            var corner = (x: topLeft.x + xdiff, y: topLeft.y + ydiff);
            if (corner.x >= positions.GetLength(0) || corner.y >= positions.GetLength(1) || corner.x < 0 || corner.y < 0) continue;
            if (!positions[corner.x, corner.y]) continue;

            corner = (x: corner.x - ydiff, y: corner.y + xdiff);
            if (corner.x >= positions.GetLength(0) || corner.y >= positions.GetLength(1) || corner.x < 0 || corner.y < 0) continue;
            if (!positions[corner.x, corner.y]) continue;

            corner = (x: corner.x - xdiff, y: corner.y - ydiff);
            if (corner.x >= positions.GetLength(0) || corner.y >= positions.GetLength(1) || corner.x < 0 || corner.y < 0) continue;
            if (!positions[corner.x, corner.y]) continue;

            // Console.WriteLine($"Square at ({topLeft.x}, {topLeft.y}), with xdiff {xdiff} and ydiff {ydiff}");
            count++;
        }
    }

    // Console.WriteLine($"Top-left corner at ({topLeft.x}, {topLeft.y}) has {count} rotated squares.");
    
    return count;
}