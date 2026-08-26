using EmployeeApi.Helpers;
namespace EmployeeApi.Helpers;
public class QueryParameters
{
    public int pageNumber { get; set; } = 1;

    public int pageSize { get; set; } = 10;

    public string? sortBy { get; set; }

    public string? sortOrder { get; set; }

    public string? search { get; set; }

    public string? department { get; set; }

    public List<FilterRequest> Filters { get; set; } = new();
}