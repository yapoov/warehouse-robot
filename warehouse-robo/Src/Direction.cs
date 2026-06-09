public enum Direction : byte
{
    North = 0,
    East = 1,
    South = 2,
    West = 3
}

public static class DirectionExtensions
{
    public static Direction TurnRight(this Direction current)
    {
        return (Direction)((int)(current + 1) % 4);
    }

    public static Direction TurnLeft(this Direction current)
    {
        return (Direction)((int)(current + 3) % 4);
    }

    public static (int dX, int dY) ToOffset(this Direction current)
    {
        return current switch
        {
            Direction.North => (0, 1),
            Direction.East => (1, 0),
            Direction.South => (0, -1),
            Direction.West => (-1, 0),
            _ => (0, 0)
        };
    }

    public static Direction Parse(string input)
    {
        return input.ToUpper() switch
        {
            "N" => Direction.North,
            "E" => Direction.East,
            "S" => Direction.South,
            "W" => Direction.West,
            _ => throw new ArgumentException($"'{input}' is not a valid cardinal direction.")
        };
    }
}