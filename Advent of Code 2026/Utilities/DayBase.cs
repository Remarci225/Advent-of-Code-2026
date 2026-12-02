namespace Advent_of_Code_2026.Utilities;

public abstract class DayBase<S1, S2> : IDay
{
    #region Fields
    protected S1? _solution1;
    protected S2? _solution2;
    #endregion


    #region Properties
    public abstract int Number { get; }
    public abstract string Name { get; }
    public S1? Solution1 => _solution1;
    public S2? Solution2 => _solution2;
    #endregion


    #region Methods
    public string? SolveTask1()
    {
        _solution1 = Solution1Implementation();

        return _solution1?.ToString();
    }

    protected abstract S1 Solution1Implementation();

    public string? SolveTask2()
    {
        _solution2 = Solution2Implementation();

        return _solution2?.ToString();
    }

    protected abstract S2 Solution2Implementation();
    #endregion
}