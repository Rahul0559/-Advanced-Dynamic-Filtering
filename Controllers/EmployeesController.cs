using Microsoft.AspNetCore.Mvc;
using EmployeeApi.Reposities.Interface;
using EmployeeApi.DTOs.Request;
using EmployeeApi.Helpers;
using EmployeeApi.Helpers.AdavnceFilter;
namespace EmployeeApi.Controller;

[Route("api/employees")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly IEmployessGet _IemployeesGet;
    private readonly IEmployessPut _IemployeesPut;
    private readonly IEmployeesPost _IemployessPost;
    private readonly IEmployeeDelete _IemployeesDelete;
    public EmployeesController(IEmployessGet IemployessGet, IEmployessPut IemployessPut, IEmployeesPost IemployessPost, IEmployeeDelete IemployeesDelete)
    {
        _IemployeesGet = IemployessGet;
        _IemployeesPut = IemployessPut;
        _IemployessPost = IemployessPost;
        _IemployeesDelete = IemployeesDelete;
    }
    [HttpPost("search")]
    public async Task<IActionResult> SearchEmployees(
        [FromBody] AdvanceFilteringDto query)
    {
        var employees =
            await _IemployessPost.GetAllEmployeesByPostAsync(query);

        return Ok(employees);
    }
    [HttpGet]
    public async Task<IActionResult> GetEmployees([FromQuery] QueryParameters query)
    { 

        try
        {
           var employees = await _IemployeesGet.GetAllEmployeesAsync(query);
           return Ok(employees);   
        }
        catch(Exception ex)
        {
            return StatusCode(500, $"Internal Server Error : {ex.Message}");
        }

    }
    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        try
        {
            var employee = await _IemployeesGet.GetEmployeeByIdAsync(id);
            if(employee == null)
            {
              return NotFound($"Employee with ID {id} not found.");  
            }

            return Ok(employee); 
        }
        catch(Exception ex)
        {
         return StatusCode(500,$"Internal Server Error: {ex.Message}");   
        }
    }
    [HttpPost]
    public async Task<IActionResult> PostEmployee(List<EmployeeRequestDto> employeeRequestDto)
    {
        try
        {
            bool result = await _IemployessPost.PostEmployeeAsync(employeeRequestDto);
            if(result == false)
            {
                return StatusCode(500,$"Internal Server Error");
            }
            return Ok(
                new
                {
                    message="Data added Successfully",
                    count=employeeRequestDto.Count
                }
            );
        }
        catch(Exception ex)
        {
            return StatusCode(500,$"Internal Server Error: {ex.Message}");
        }
    }
    [HttpPut]
    [Route("{id}")]
    public async Task<IActionResult> PutEmployees(int id,EmployeeRequestDto employeeRequestDto)
    {
        try
        {

            await _IemployeesPut.PutEmployeeAsync(id, employeeRequestDto);

            return Ok(new
            {
                message = $"Employees id: {id} updated successfully"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal Server Error: {ex.Message}");
        }
    }
    
    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeleteEmployees(int id)
    {
        try
        {
            bool result = await _IemployeesDelete.EmployeeDeleteAysnc(id);
            if(result == false)
            {
                return StatusCode(500, $"Internal Server Error");   
            }
            return Ok(new
            {
                Message=$"{id} data deleted Successfully"
            });
        }
        catch(Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}