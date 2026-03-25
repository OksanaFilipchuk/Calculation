using Calculator.Logic;
using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;

namespace DTOs.DTO;

public class ComputationDTO
{
    public int Id { get; set; }
    public Guid SessionId { get; set; }

    public bool IsSuccess { get; set; }
    public double? Value { get; set; }
    public string Expression { get; set; } = string.Empty;

    public List<ValidationError> Issues { get; set; } = new List<ValidationError>();
    public int Position { get; set; }
    public IEnumerator GetEnumerator()
    {
        foreach (PropertyInfo prop in this.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            yield return new KeyValuePair<string, object>(prop.Name, prop.GetValue(this));
        }
    }
    public string IssuesString() {
        StringBuilder  text = new StringBuilder();
        foreach (ValidationError error in Issues) {
            text.Append(error.ValidationErrorType+": ");
            text.Append("character '" + error.TargetValue + "' after '" + error.StringBefore +"'. ");
        }
        return text.ToString();
    }
}
