namespace EmployeeApi.DTOs.Request;

public class EmployeeRequestDto
{
    public string EmployeeName { get; set; } = null!;

    public string? Address { get; set; }

    public string? Contact { get; set; }

    public string? Department { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

}