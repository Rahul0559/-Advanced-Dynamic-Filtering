using EmployeeApi.Helpers;

namespace EmployeeApi.Helpers;

public class FilterRequest
{
    public string Field { get; set; } = string.Empty;

    public string Operator { get; set; } = string.Empty;

    public List<string> Values { get; set; } = new();

    public FilterCondition Condition { get; set; }
        = FilterCondition.And;
}