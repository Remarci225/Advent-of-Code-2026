using Advent_of_Code_2026.Utilities;

namespace Advent_of_Code_2026.Day_3;

public class Day3 : DayBase<int, int>
{
    #region Fields
    private const char _TreeMarker = '#';
    private readonly List<string> _input = [];
    private readonly int _width;
    private readonly int _height;
    #endregion


    #region Properties
    public override int Number => 3;
    public override string Name => "Foggy Forest";
    #endregion


    #region Constructors
    public Day3()
    {
        foreach (string line in FileReader.ReadLines(this, "input3.txt"))
        {
            _input.Add(line);
        }

        _width = _input[0].Length;
        _height = _input.Count;
    }
    #endregion


    #region Methods
    protected override int Solution1Implementation()
    {
        CountRotatedSquares(2, 1, 2);


        int result = 0;

        for (int y = 0; y < _height - 1; ++y)
        {
            for (int x = 0; x < _width - 1; ++x)
            {
                if (_input[y][x] == _TreeMarker)
                {
                    int offset = 1;
                    while (y + offset < _height && x + offset < _width)
                    {
                        if (IsAtSquareLeftCorner(x, y, offset++))
                        {
                            ++result;
                        }
                    }
                }
            }
        }

        return result;
    }

    protected override int Solution2Implementation()
    {
        int result = 0;

        for (int y = 0; y < _height - 1; ++y)
        {
            for (int x = 0; x < _width - 1; ++x)
            {
                if (_input[y][x] == _TreeMarker)
                {
                    int offset = 1;
                    while (y + offset < _height && x + offset < _width)
                    {
                        if (IsAtSquareLeftCorner(x, y, offset++))
                        {
                            ++result;
                        }
                    }

                    offset = 1;
                    int maxDimension = _height >= _width ? _height : _width;
                    while (offset < maxDimension)
                    {
                        result += CountRotatedSquares(x, y, offset++);
                    }
                }
            }
        }

        return result;
    }

    private bool IsAtSquareLeftCorner(int x, int y, int offset)
    {
        int xOffset = x + offset;
        int yOffset = y + offset;

        return _input[yOffset][xOffset] == _TreeMarker
            && _input[y][xOffset] == _TreeMarker
            && _input[yOffset][x] == _TreeMarker;
    }

    private int CountRotatedSquares(int x, int y, int offset)
    {
        int result = 0;

        int j;
        int x1, y1;
        int x2, y2;
        int x3, y3;

        for (int i = offset - 1; i > 0; --i)
        {
            j = offset - i;

            x1 = x + i;
            y1 = y + j;

            x2 = x1 - j;
            y2 = y1 + i;

            x3 = x2 - i;
            y3 = y2 - j;

            if (x1 < _width && y1 < _height && _input[y1][x1] == _TreeMarker
                && x2 > -1 && y2 < _height && _input[y2][x2] == _TreeMarker
                && x3 > -1 && y3 > -1 && _input[y3][x3] == _TreeMarker)
            {
                ++result;
            }
        }

        return result;
    }
    #endregion
}