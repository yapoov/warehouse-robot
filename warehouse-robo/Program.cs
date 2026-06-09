if (args.Length != 2)
{
    Console.WriteLine("Usage: dotnet run -- <world-file> <command-file>");
    return;
}

string worldFile = args[0];
string commandFile = args[1];

if (!File.Exists(worldFile))
{
    Console.WriteLine($"Error: World file '{worldFile}' does not exist.");
    return;
}

if (!File.Exists(commandFile))
{
    Console.WriteLine($"Error: Command file '{commandFile}' does not exist.");
    return;
}


try
{
    string[] worldLines = File.ReadAllLines(worldFile);
    string[] commandLines = File.ReadAllLines(commandFile);

    var worldParser = new WorldParser();
    var (world, pickList) = worldParser.Parse(worldLines);

    ICommandParser commandParser = new CommandParser();
    var (startState, commands) = commandParser.Parse(commandLines);

    RobotEngine robotEngine = new RobotEngine(new RobotContext(world, startState, pickList), new ConsoleLogWriter());
    robotEngine.Run(commands);
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Error: Permission denied while reading a file.");
}
catch (IOException ex)
{
    Console.WriteLine($"Error reading file: {ex.Message}");
}