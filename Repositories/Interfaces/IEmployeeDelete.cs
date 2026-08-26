using EmployeeApi.DTOs.Request;
namespace EmployeeApi.Reposities.Interface;

public interface IEmployeeDelete
{
     Task<bool> EmployeeDeleteAysnc(int id);
}