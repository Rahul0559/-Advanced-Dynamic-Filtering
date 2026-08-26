using EmployeeApi.DTOs.Request;
using EmployeeApi.DTOs.Response;
using EmployeeApi.Helpers.AdavnceFilter;
namespace EmployeeApi.Reposities.Interface;

public interface IEmployeesPost
{
    Task<bool> PostEmployeeAsync(List<EmployeeRequestDto> employeeRequestDto);
    Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesByPostAsync(AdvanceFilteringDto query);
}