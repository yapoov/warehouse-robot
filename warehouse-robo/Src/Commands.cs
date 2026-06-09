public interface ICommand
{
    CommandResult Execute(RobotContext context);
}

public record CommandResult(
    string Message,
    bool WasIgnored = false,
    string? PickedSku = null
);

public class TurnLeftCommand : ICommand
{
    public CommandResult Execute(RobotContext context)
    {
        context.State.Direction = context.State.Direction.TurnLeft();
        return new CommandResult("Turned left");
    }
}

public class TurnRightCommand : ICommand
{
    public CommandResult Execute(RobotContext context)
    {
        context.State.Direction = context.State.Direction.TurnRight();
        return new CommandResult("Turned right");
    }
}

public class PickCommand : ICommand
{
    public CommandResult Execute(RobotContext context)
    {
        if (context.World[context.State.Position] is not BinCell bin)
        {
            return new CommandResult("Pick had no effect.", true);
        }

        if (!context.PickList.Contains(bin.SKU))
        {
            return new CommandResult(
                $"Pick had no effect. {bin.SKU} not on pick list."
                , true);
        }

        if (context.Picked.Contains(bin.SKU))
        {
            return new CommandResult(
                $"Pick had no effect. {bin.SKU} already collected."
                , true);
        }

        context.Picked.Add(bin.SKU);
        return new CommandResult(
            $"Picked {bin.SKU}",
            PickedSku: bin.SKU
        );
    }
}

public class MoveCommand : ICommand
{
    public CommandResult Execute(RobotContext context)
    {
        var delta = context.State.Direction.ToOffset();
        var next = (context.State.Position.x + delta.dX,
            context.State.Position.y + delta.dY);

        if (!context.World.IsInBounds(next) ||
            !context.World[next].IsWalkable)
        {
            return new CommandResult("Move blocked", true);
        }

        context.State.Position = next;
        return new CommandResult($"Moved to {next}");
    }
}