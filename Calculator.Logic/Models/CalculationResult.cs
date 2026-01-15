namespace Calculator.Logic.Models;

public class CalculationResult
{
    public bool IsSuccess { get; set; }
    public double Value { get; set; }
    public List<ValidationError> Issues { get; set; }
    public string Expression { get; set; }

}
