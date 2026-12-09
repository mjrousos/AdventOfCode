enum Waypoint { r, o, y, g, b, v }

class Robot(Waypoint CurrentWaypoint)
{
    public int MoveToWaypoint(Waypoint targetWaypoint)
    {
        var distance = (int)targetWaypoint - (int)CurrentWaypoint;
        if (distance < 1)
        {
            distance += 6;
        }

        CurrentWaypoint = targetWaypoint;

        return distance;
    }
}

class Program
{
    static void Main()
    {
        var robot = new Robot(Waypoint.r);
        var instructions = File.ReadAllText("input.txt")
            .Trim()
            .Select(c => Enum.Parse<Waypoint>(c.ToString()))
            .ToArray();

        var totalDistance = 0;
        foreach (var instruction in instructions)
        {
            totalDistance += robot.MoveToWaypoint(instruction);
        }

        Console.WriteLine("Part 1:");
        Console.WriteLine($"Total distance: {totalDistance}");

        robot = new Robot(Waypoint.r);
        var sortedInstructions = instructions.OrderByDescending(i => (int)i switch { 0 => 6, _ => (int)i });
        var totalSortedDistance = 0;
        foreach (var instruction in sortedInstructions)
        {
            totalSortedDistance += robot.MoveToWaypoint(instruction);
        }

        Console.WriteLine("Part 2:");
        Console.WriteLine($"Total distance: {totalSortedDistance}");
    }
}