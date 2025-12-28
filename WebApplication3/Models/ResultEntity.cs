namespace WebApplication.Models;

public class ResultEntity
{
    public int Id { get; set; }

    public bool IsSuccess { get; set; }
    public double Value { get; set; }
    public string Expression { get; set; }
    public string IssuesJson { get; set; }
}