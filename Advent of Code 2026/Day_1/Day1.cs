using Advent_of_Code_2026.Utilities;

namespace Advent_of_Code_2026.Day_1;

public class Day1 : DayBase<int, int>
{
    #region Fields
    private readonly Dictionary<int, int> _idCounts = [];
    #endregion


    #region Properties
    public override int Number => 1;
    public override string Name => "Dusty Shed";
    #endregion


    #region Methods
    protected override int Solution1Implementation()
    {
        int id;
        int newCount;
        foreach (string line in FileReader.ReadLines(this, "input1.txt"))
        {
            id = int.Parse(line);
            if (_idCounts.TryGetValue(id, out int count))
            {
                newCount = count + 1;
                _idCounts[id] = newCount;
            }
            else
            {
                _idCounts[id] = 1;
            }
        }

        int result = 1;
        foreach (KeyValuePair<int, int> entry in _idCounts.OrderBy(entry => entry.Value).TakeLast(3))
        {
            result *= entry.Key;
        }

        return result;
    }

    protected override int Solution2Implementation()
    {
        int result = 1;
        foreach (KeyValuePair<int, int> entry in _idCounts.OrderBy(entry => entry.Value).Take(3))
        {
            result *= entry.Key;
        }

        return result;
    }
    #endregion
}