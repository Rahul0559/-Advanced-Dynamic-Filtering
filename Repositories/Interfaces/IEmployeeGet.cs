using EmployeeApi.DTOs.Response;
using EmployeeApi.Helpers;
namespace EmployeeApi.Reposities.Interface;
public interface IEmployessGet
{
    Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync(QueryParameters query);

    Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);
}