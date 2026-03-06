using Calculator.Logic.Models;

namespace Calculator.Logic.Comparers;

public class IsSuccessComparer : IComparer<CalculationResult>
{
    public int Compare(CalculationResult x, CalculationResult y) => x.IsSuccess.CompareTo(y.IsSuccess);
}
