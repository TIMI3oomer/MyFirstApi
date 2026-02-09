using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Data;
using MyFirstApi.Models;
using MyFirstApi.DTOs.Employee;

namespace MyFirstApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetEmployees()
    {
        var employees = _context.Employees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            Name = e.FirstName + " " + e.LastName,
            DepartmentId = e.DepartmentId,
            DepartmentName = e.Department != null ? e.Department.Name : ""
        }).ToList();

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public IActionResult GetEmployeeById(int id)
    {
        var employee = _context.Employees
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.FirstName + " " + e.LastName,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : ""
            })
            .FirstOrDefault(e => e.Id == id);

        if (employee == null)
        {
            return NotFound();
        }

        return Ok(employee);
    }

    [HttpGet("department/{departmentId}")]
    public IActionResult GetEmployeesByDepartment(int departmentId)
    {
        var departmentExists = _context.Departments.Any(d => d.Id == departmentId);
        if (!departmentExists)
        {
            return NotFound();
        }

        var employees = _context.Employees
            .Where(e => e.DepartmentId == departmentId)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.FirstName + " " + e.LastName,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : ""
            })
            .ToList();

        return Ok(employees);
    }

    [HttpPost]
    public IActionResult CreateEmployee(CreateEmployeeDto employeeDto)
    {
        var department = _context.Departments.FirstOrDefault(d => d.Id == employeeDto.DepartmentId);
        if (department == null)
        {
            return BadRequest(new { message = "Department not found" });
        }

        var employee = new Employee
        {
            FirstName = employeeDto.FirstName,
            LastName = employeeDto.LastName,
            Email = employeeDto.Email,
            HireDate = employeeDto.HireDate,
            Salary = employeeDto.Salary,
            DepartmentId = employeeDto.DepartmentId
        };

        _context.Employees.Add(employee);
        _context.SaveChanges();

        return CreatedAtAction(
            nameof(GetEmployeeById),
            new { id = employee.Id },
            new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.FirstName + " " + employee.LastName,
                DepartmentId = employee.DepartmentId,
                DepartmentName = department.Name
            }
        );
    }

    [HttpPut("{id}")]
    public IActionResult UpdateEmployee(int id, CreateEmployeeDto employeeDto)
    {
        var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
        {
            return NotFound();
        }

        var departmentExists = _context.Departments.Any(d => d.Id == employeeDto.DepartmentId);
        if (!departmentExists)
        {
            return BadRequest(new { message = "Department not found" });
        }

        employee.FirstName = employeeDto.FirstName;
        employee.LastName = employeeDto.LastName;
        employee.Email = employeeDto.Email;
        employee.HireDate = employeeDto.HireDate;
        employee.Salary = employeeDto.Salary;
        employee.DepartmentId = employeeDto.DepartmentId;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteEmployee(int id)
    {
        var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

        if (employee == null)
        {
            return NotFound();
        }

        _context.Employees.Remove(employee);
        _context.SaveChanges();

        return NoContent();
    }
}
