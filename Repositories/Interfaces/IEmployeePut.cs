using EmployeeApi.DTOs.Request;
namespace EmployeeApi.Reposities.Interface;
public interface IEmployessPut
{
    Task<bool> PutEmployeeAsync(int id, EmployeeRequestDto employeeRequestDto);
}