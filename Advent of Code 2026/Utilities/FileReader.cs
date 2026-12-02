namespace Advent_of_Code_2026.Utilities;

public static class FileReader
{
    #region Fields
    private const string _DirectoryNamePrefix = "Day_";
    #endregion


    #region Methods
    public static IEnumerable<string> ReadLines(IDay day, string fileName)
    {
        return File.ReadLines(Path.Join($"{_DirectoryNamePrefix}{day.Number}", fileName), System.Text.Encoding.UTF8);
    }

    public static string ReadLine(IDay day, string fileName)
    {
        IEnumerator<string> lineEnumerator = ReadLines(day, fileName).GetEnumerator();
        lineEnumerator.MoveNext();

        return lineEnumerator.Current;
    }
    #endregion
}