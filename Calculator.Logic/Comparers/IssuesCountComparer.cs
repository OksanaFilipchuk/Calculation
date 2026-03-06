using Calculator.Logic.Models;

namespace Calculator.Logic.Comparers;


public class IssuesCountComparer : IComparer<CalculationResult>
{
    public int Compare(CalculationResult x, CalculationResult y) => x.Issues.Count.CompareTo(y.Issues.Count);
}



