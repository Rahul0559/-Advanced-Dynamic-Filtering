using EmployeeApi.Reposities.Interface;
using EmployeeApi.DTOs.Request;
using EmployeeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Reposities;
public class EmployessPut : IEmployessPut
{
    private readonly AppDbContext _dbcontext;
    public EmployessPut(AppDbContext dbContext)
    {
        _dbcontext = dbContext;
    }
    public async Task<bool> PutEmployeeAsync(int id, EmployeeRequestDto employeeRequestDto)
    {
       var employee = await _dbcontext.Employees
       .Where(e => e.IsActive == true)
       .FirstOrDefaultAsync(e => e.EmployeeId == id);
       if(employee == null){
         return false;
       }
        employee.EmployeeName = employeeRequestDto.EmployeeName;
        employee.Address = employeeRequestDto.Address;
        employee.Contact = employeeRequestDto.Contact;
        employee.Department = employeeRequestDto.Department;
        employee.IsActive = employeeRequestDto.IsActive;

        await _dbcontext.SaveChangesAsync();
        return true;
    }
}