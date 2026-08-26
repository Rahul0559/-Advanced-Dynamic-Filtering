using EmployeeApi.Reposities.Interface;
using EmployeeApi.DTOs.Request;
using EmployeeApi.Data;
using Microsoft.EntityFrameworkCore;
namespace EmployeeApi.Reposities;

public class EmployeeDelete : IEmployeeDelete
{
    private readonly AppDbContext _dbcontext;

    public EmployeeDelete(AppDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }
    public async Task<bool> EmployeeDeleteAysnc(int id){
        try
        {
           var employee = await _dbcontext.Employees
           .Where(e => e.IsActive == true)
           .FirstOrDefaultAsync(e => e.EmployeeId == id);

           if (employee == null)
           {
            return false;
           }
           employee.IsActive = false;
           employee.IsDeleted = true;

           await _dbcontext.SaveChangesAsync();
           return true;
        }
        catch
        {
           return false;
        }
    }
}
