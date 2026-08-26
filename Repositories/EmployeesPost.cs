using EmployeeApi.Reposities.Interface;
using EmployeeApi.DTOs.Request;
using EmployeeApi.Data;
using EmployeeApi.Models;
using EmployeeApi.DTOs.Response;
using EmployeeApi.Helpers.AdavnceFilter;
using Microsoft.EntityFrameworkCore;
using EmployeeApi.Helpers.Filters;
namespace EmployeeApi.Reposities;

public class EmployeesPost : IEmployeesPost
{
    private readonly AppDbContext _dbcontext;
    private readonly FilterBuilder _filterBuilder;
    public EmployeesPost(AppDbContext dbcontext, FilterBuilder filterBuilder)
    {
        _dbcontext = dbcontext;    
        _filterBuilder = filterBuilder;
    }
    public async Task<bool> PostEmployeeAsync(List<EmployeeRequestDto> employeeRequestDto)
    {
        var employees = employeeRequestDto.Select(e => new Employee
            {
                EmployeeName = e.EmployeeName,
                Address = e.Address,
                Contact = e.Contact,
                Department = e.Department,
                IsActive = e.IsActive,
                IsDeleted = e.IsDeleted,
            }
        ).ToList();
        await _dbcontext.Employees.AddRangeAsync(employees);
        await _dbcontext.SaveChangesAsync();
        return true;
    }
    
    
    
    public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesByPostAsync(AdvanceFilteringDto query)
    {
        IQueryable<Employee> employees = _dbcontext.Employees
            .Where(e => e.IsActive == true);


    // Advanced filters
        if (query.Filters != null &&
            query.Filters.Any())
        {
            employees =
                _filterBuilder.ApplyFilters(
                    employees,
                    query.Filters);
        }

        var result = await employees.Select(e => new EmployeeResponseDto
        {
            EmployeeId = e.EmployeeId,
            EmployeeName = e.EmployeeName,
            Address = e.Address,
            Contact = e.Contact,
            Department = e.Department,
            IsDeleted = e.IsDeleted,
            IsActive = e.IsActive
        }).ToListAsync();


        return result;

    }

}