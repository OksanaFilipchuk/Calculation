namespace Calculator.Logic.Models;

public class CalculationResult : IComparable<CalculationResult>
{
    public bool IsSuccess { get; set; }
    public double? Value { get; set; }
    public List<ValidationError> Issues { get; set; }
    public string Expression { get; set; }

    public int CompareTo(CalculationResult other)
    {
        if (Value == null || Value.Value < other.Value.Value)
        {
            return 1;
        }
        if (other.Value == null || Value.Value > other.Value.Value)
        {
            return -1;
        }

        return 0;
    }
}
