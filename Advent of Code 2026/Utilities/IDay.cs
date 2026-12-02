namespace Advent_of_Code_2026.Utilities;

public interface IDay
{
    #region Properties
    public int Number { get; }
    public string Name { get; }
    #endregion


    #region Methods
    string? SolveTask1();

    string? SolveTask2();
    #endregion
}