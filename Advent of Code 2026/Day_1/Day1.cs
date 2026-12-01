using Advent_of_Code_2026.Utilities;

namespace Advent_of_Code_2026.Day_1;

public class Day1 : IDay
{
    #region Fields
    private readonly Dictionary<int, int> _idCounts = [];
    #endregion


    #region Properties
    public int Number => 1;
    public string ChallengeName1 => "Day 1: Dusty Shed";
    public string ChallengeName2 => "Day 1: Dusty Shed - Part Two";
    #endregion


    #region Methods
    public string SolveChallenge1()
    {
        int id;
        int newCount;
        foreach (string line in FileReader.ReadLines(Path.Join("Day_1", "input1.txt")))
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

        return result.ToString();
    }

    public string SolveChallenge2()
    {
        int result = 1;
        foreach (KeyValuePair<int, int> entry in _idCounts.OrderBy(entry => entry.Value).Take(3))
        {
            result *= entry.Key;
        }

        return result.ToString();
    }
    #endregion
}