using System;
using System.IO;

public struct Position
{
    public int X { get; }
    public int Y { get; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public enum CellType
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Cell
{
    public CellType Type { get; }

    public Cell(CellType type)
    {
        Type = type;
    }
}

public struct Player
{
    public bool IsPlaced { get; }
    public Position Position { get; }

    public Player(Position position)
    {
        Position = position;
        IsPlaced = true;
    }
}

public class MapSnapshot
{
    private readonly Cell[,] _cells;
    internal Player Player { get; }
    public Position PlayerPosition => Player.Position;

    internal MapSnapshot(Cell[,] cells, Player player)
    {
        _cells = (Cell[,])cells.Clone();
        Player = player;
    }

    internal Cell[,] CopyCells()
    {
        return (Cell[,])_cells.Clone();
    }
}

public class Map
{
    // Символы расположены в порядке значений CellType.
    private const string Symbols = ".#W^";
    private Cell[,] _cells;

    public int Width => _cells.GetLength(1);
    public int Height => _cells.GetLength(0);
    public Player Player { get; private set; }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Ширина и высота должны быть больше нуля.");

        _cells = new Cell[height, width];
    }

    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0)
            throw new FormatException("Файл карты пуст.");

        string[] size = lines[0].Split('|');
        if (size.Length != 2 || !int.TryParse(size[0], out int width) || !int.TryParse(size[1], out int height)
            || width <= 0 || height <= 0 || lines.Length - 1 != height)
        {
            throw new FormatException("В первой строке нужны размеры width|height. Ниже идут строки карты.");
        }

        for (int y = 0; y < height; y++)
        {
            if (lines[y + 1].Length != width)
                throw new FormatException($"Длина строки карты {y + 2} отличается от её ширины.");
        }

        Map map = new Map(width, height);
        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];
                if (symbol == 'P')
                {
                    if (map.Player.IsPlaced)
                        throw new FormatException("В файле может быть только один игрок.");
                    map.MovePlayer(new Position(x, y));
                    continue;
                }

                int type = Symbols.IndexOf(symbol);
                if (type == -1)
                    throw new FormatException($"Неизвестный символ «{symbol}» в строке {y + 2}.");

                map._cells[y, x] = new Cell((CellType)type);
            }
        }

        return map;
    }

    public Cell GetCell(Position position)
    {
        CheckPosition(position);
        return _cells[position.Y, position.X];
    }

    public void SetCell(Position position, CellType type)
    {
        CheckPosition(position);
        int typeNumber = (int)type;
        if (typeNumber < 0 || typeNumber >= Symbols.Length)
            throw new ArgumentOutOfRangeException(nameof(type), "Неизвестный тип клетки.");
        if (type == CellType.Wall && IsPlayerAt(position.X, position.Y))
            throw new InvalidOperationException("Нельзя поставить стену на клетку с игроком.");

        _cells[position.Y, position.X] = new Cell(type);
    }

    public void MovePlayer(Position position)
    {
        if (GetCell(position).Type == CellType.Wall)
            throw new InvalidOperationException("Игрок не может оказаться в стене.");

        Player = new Player(position);
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(_cells, Player);
    }

    public void Restore(MapSnapshot snapshot)
    {
        _cells = snapshot.CopyCells();
        Player = snapshot.Player;
    }

    public void Print()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                char symbol = Symbols[(int)_cells[y, x].Type];
                if (IsPlayerAt(x, y))
                    symbol = 'P';
                Console.Write(symbol);
            }
            Console.WriteLine();
        }
    }

    private bool IsPlayerAt(int x, int y)
    {
        return Player.IsPlaced && Player.Position.X == x && Player.Position.Y == y;
    }

    private void CheckPosition(Position position)
    {
        if (position.X < 0 || position.X >= Width || position.Y < 0 || position.Y >= Height)
            throw new ArgumentOutOfRangeException(nameof(position), "Координаты за пределами карты.");
    }
}
