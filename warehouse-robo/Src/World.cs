public class World
{
    private Cell[,] _grid;

    public Cell this[int x, int y]
    {
        get => _grid[x, y];
        set => _grid[x, y] = value;
    }

    public Cell this[(int x, int y) pos]
    {
        get => _grid[pos.x, pos.y];
        set => _grid[pos.x, pos.y] = value;
    }


    public World(int width, int height)
    {
        _grid = new Cell[width, height];

        for (int x = 0; x < _grid.GetLength(0); x++)
        {
            for (int y = 0; y < _grid.GetLength(1); y++)
            {
                _grid[x, y] = new EmptyCell();
            }
        }
    }

    public bool IsInBounds((int x, int y) pos)
    {
        return pos.x >= 0 && pos.x < _grid.GetLength(0) &&
               pos.y >= 0 && pos.y < _grid.GetLength(1);
    }

    public override string ToString()
    {
        var output = "";
        for (int y = _grid.GetLength(1) - 1; y >= 0; y--)
        {
            for (int x = 0; x < _grid.GetLength(0); x++)
            {
                output += (_grid[x, y]).ToString();
            }

            output += "\n";
        }

        return output;
    }
}

public abstract class Cell
{
    public virtual bool IsWalkable => true;
}

public class EmptyCell : Cell
{
    public override string ToString()
    {
        return "-";
    }
}

public class BlockedCell : Cell
{
    public override bool IsWalkable => false;

    public override string ToString()
    {
        return "X";
    }
}

public class BinCell : Cell
{
    public string SKU { get; }

    public BinCell(string SKU)
    {
        this.SKU = SKU;
    }

    public override string ToString()
    {
        return "B";
    }
}