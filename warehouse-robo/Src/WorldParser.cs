public record WorldDefinition(World World, List<string> PickList);

public class WorldParser
{
    public WorldDefinition Parse(string[] lines)
    {
        World? world = null;

        var pickList = new List<string>();
        foreach (var raw in lines)
        {
            var line = raw.Trim();

            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                continue;

            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var keyword = parts[0];

            switch (keyword)
            {
                case "GRID":
                    world = ParseGrid(parts);
                    break;
                case "BLOCKED":
                    ParseBlocked(world!, parts);
                    break;
                case "BIN":
                    ParseBin(world!, parts);
                    break;
                case "PICK":
                    pickList = parts.Skip(1).ToList();
                    break;
            }
        }

        if (world == null)
            throw new InvalidOperationException("GRID must be defined before other directives.");

        return new WorldDefinition(world, pickList);
    }

    private World ParseGrid(string[] parts)
    {
        if (parts.Length != 3)
            throw new ArgumentException("GRID must be: GRID <w> <h>");

        int width = int.Parse(parts[1]);
        int height = int.Parse(parts[2]);

        return new World(width, height);
    }

    private void ParseBlocked(World world, string[] parts)
    {
        foreach (var coord in parts.Skip(1))
        {
            var (x, y) = ParseCoord(coord);
            world[x, y] = new BlockedCell();
        }
    }

    private void ParseBin(World world, string[] parts)
    {
        var (x, y) = ParseCoord(parts[1]);
        var sku = parts[2];

        world[x, y] = new BinCell(sku);
    }

    private (int x, int y) ParseCoord(string input)
    {
        var c = input.Split(',');
        return (int.Parse(c[0]), int.Parse(c[1]));
    }
}