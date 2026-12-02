using Advent_of_Code_2026.Utilities;

namespace Advent_of_Code_2026.Day_2;

public class Day2 : DayBase<int, int>
{
    #region Fields
    private const string _WaypointPattern = "roygbv";
    private const char _FirstWaypoint = 'r';

    private readonly string _input;
    private readonly Dictionary<char, Dictionary<char, int>> _distanceMappings = [];
    #endregion


    #region Properties
    public override int Number => 2;
    public override string Name => "Fulminating Farmland";
    #endregion


    #region Constructors
    public Day2()
    {
        _input = FileReader.ReadLine(this, "input2.txt");
        _distanceMappings['r'] = new Dictionary<char, int>
        {
            { 'r', 6 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };
        _distanceMappings['o'] = new Dictionary<char, int>
        {
            { 'r', 5 },
            { 'o', 6 },
            { 'y', 1 },
            { 'g', 2 },
            { 'b', 3 },
            { 'v', 4 },
        };
        _distanceMappings['y'] = new Dictionary<char, int>
        {
            { 'r', 4 },
            { 'o', 5 },
            { 'y', 6 },
            { 'g', 1 },
            { 'b', 2 },
            { 'v', 3 },
        };
        _distanceMappings['g'] = new Dictionary<char, int>
        {
            { 'r', 3 },
            { 'o', 4 },
            { 'y', 5 },
            { 'g', 6 },
            { 'b', 1 },
            { 'v', 2 },
        };
        _distanceMappings['b'] = new Dictionary<char, int>
        {
            { 'r', 2 },
            { 'o', 3 },
            { 'y', 4 },
            { 'g', 5 },
            { 'b', 6 },
            { 'v', 1 },
        };
        _distanceMappings['v'] = new Dictionary<char, int>
        {
            { 'r', 1 },
            { 'o', 2 },
            { 'y', 3 },
            { 'g', 4 },
            { 'b', 5 },
            { 'v', 6 },
        };
    }
    #endregion


    #region Methods
    protected override int Solution1Implementation()
    {
        int result = 0;
        char currentWaypoint = _FirstWaypoint;
        char targetWaypoint;

        for (int i = 0; i < _input.Length; ++i)
        {
            targetWaypoint = _input[i];

            result += _distanceMappings[currentWaypoint][targetWaypoint];

            currentWaypoint = targetWaypoint;
        }

        return result;
    }

    protected override int Solution2Implementation()
    {
        return _input.Length * 6 - 5;
    }
    #endregion
}