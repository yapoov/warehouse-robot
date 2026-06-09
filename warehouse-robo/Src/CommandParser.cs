public interface ICommandParser
{
    public (RobotState, List<ICommand>) Parse(IEnumerable<string> lines);
}

public class CommandParser : ICommandParser
{
    public (RobotState, List<ICommand>) Parse(IEnumerable<string> lines)
    {
        return (ParseStart(lines.First()), ParseCommands(lines.Skip(1)));
    }

    public RobotState ParseStart(string line)
    {
        // START 0 0 N
        var parts = line
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 4 || parts[0] != "START")
            throw new ArgumentException($"Invalid START line: {line}");

        int x = int.Parse(parts[1]);
        int y = int.Parse(parts[2]);
        var dir = DirectionExtensions.Parse(parts[3]);

        return new RobotState((x, y), dir);
    }

    public List<ICommand> ParseCommands(IEnumerable<string> lines)
    {
        var commands = new List<ICommand>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var tokens = line
                .Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var token in tokens)
            {
                var cmd = ParseSingle(token);

                if (cmd == null)
                {
                    continue;
                }

                commands.Add(cmd);
            }
        }

        return commands;
    }

    private ICommand? ParseSingle(string token)
    {
        return token switch
        {
            "L" => new TurnLeftCommand(),
            "R" => new TurnRightCommand(),
            "M" => new MoveCommand(),
            "P" => new PickCommand(),
            _ => null
        };
    }
}