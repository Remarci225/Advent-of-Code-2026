namespace Advent_of_Code_2026.Utilities;

public interface IDay
{
    #region Properties
    int Number { get; }
    string ChallengeName1 { get; }
    string ChallengeName2 { get; }
    #endregion


    #region Methods
    string SolveChallenge1();
    string SolveChallenge2();
    #endregion
}