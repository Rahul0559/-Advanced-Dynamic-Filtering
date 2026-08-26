using EmployeeApi.Reposities.Interface;
using EmployeeApi.DTOs.Response;
using EmployeeApi.Data;
using EmployeeApi.Helpers;
using Microsoft.EntityFrameworkCore;
using EmployeeApi.Models;
using EmployeeApi.Helpers.Filters;
namespace EmployeeApi.Reposities;
public class EmployessGet : IEmployessGet{
    private readonly AppDbContext _dbcontext;
    private readonly FilterBuilder _filterBuilder;

    public EmployessGet(AppDbContext dbcontext,FilterBuilder filterBuilder)
    {
        _dbcontext = dbcontext;
        _filterBuilder = filterBuilder;
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync(QueryParameters query)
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
        // filtering accrording to department
        if (!string.IsNullOrEmpty(query.department))
        {
            employees = employees.Where(e => e.Department == query.department);
        }
        // soting accounding name department and id 
        if(!string.IsNullOrEmpty(query.sortBy))
        {
            string checkquery = query.sortBy.ToLower();
            switch (checkquery)
            {
                case "name":
                    employees = employees.OrderBy(e => e.EmployeeName);
                    break;
                case "department":
                    employees = employees.OrderBy(e => e.Department);
                    break;
                case "id":
                    employees = employees.OrderBy(e => e.EmployeeId);
                    break;
            }
        }

        if (!string.IsNullOrWhiteSpace(query.search))
        {
            employees = employees.Where(e =>
                e.EmployeeName.Contains(query.search) ||
                e.Address!.Contains(query.search) ||
                e.Contact!.Contains(query.search) ||
                e.Department!.Contains(query.search)
            );
        }
        
                //pagination
        employees = employees
            .Skip((query.pageNumber - 1) * query.pageSize)
            .Take(query.pageSize);

        // sending back response
        var result = await employees
        .Select(e => new EmployeeResponseDto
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
    public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
    {
        var employee = await _dbcontext.Employees
        .Where(e => e.EmployeeId == id && e.IsActive == true)
        .Select(e => new EmployeeResponseDto
        {
            EmployeeId = e.EmployeeId,
            EmployeeName = e.EmployeeName,
            Address = e.Address,
            Contact = e.Contact,
            Department = e.Department,
            IsDeleted = e.IsDeleted,
            IsActive = e.IsActive   
        }).FirstOrDefaultAsync();

        return employee;
    }
}
