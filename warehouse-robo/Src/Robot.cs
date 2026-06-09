public class RobotState
{
    public RobotState((int x, int y) position, Direction direction)
    {
        Position = position;
        Direction = direction;
    }
    public (int x, int y) Position { get; set; }
    public Direction Direction { get; set; }
}


public class RobotContext
{
    public World World { get; }
    public RobotState State { get; }
    public List<string> PickList { get; }
    public HashSet<string> Picked { get; } = new();

    public RobotContext(World world, RobotState state, List<string> pickList)
    {
        World = world;
        State = state;
        PickList = pickList;
    }
}

public class RobotEngine
{
    private readonly RobotContext _context;
    private readonly List<string> _log = new();
    private int _ignored;
    private readonly ILogWriter _logWriter;

    public RobotEngine(RobotContext context, ILogWriter logWriter)
    {
        _context = context;
        _logWriter = logWriter;
    }

    public void Run(IEnumerable<ICommand> commands)
    {
        _logWriter.Write(
            $"START: ({_context.State.Position.x},{_context.State.Position.y}) {_context.State.Direction}");

        foreach (var cmd in commands)
        {
            var result = cmd.Execute(_context);

            _log.Add(result.Message);

            if (result.WasIgnored)
                _ignored++;
        }

        var end = _context.State;
        _logWriter.Write($"END: ({end.Position.x},{end.Position.y}) {end.Direction}");

        _logWriter.Write($"Collected: {string.Join(", ", _context.Picked)}");

        var missing = _context.PickList.Except(_context.Picked);
        _logWriter.Write($"Missing: {string.Join(", ", missing)}");

        _logWriter.Write($"Ignored commands: {_ignored}");
    }
}