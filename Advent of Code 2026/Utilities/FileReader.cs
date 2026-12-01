namespace Advent_of_Code_2026.Utilities;

public static class FileReader
{
    #region Methods
    public static IEnumerable<string> ReadLines(string filePath)
    {
        return File.ReadLines(filePath, System.Text.Encoding.UTF8);
    }
    #endregion
}