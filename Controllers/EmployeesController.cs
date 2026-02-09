using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using depemp.Database;
using depemp.modles;
using depemp.DTOs;
using Microsoft.EntityFrameworkCore;

namespace depemp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDatabaseContext _context;

        public EmployeeController(AppDatabaseContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .ToList()
                .Select(e => new EmployeeDto
                {
                    Id = e.id,
                    Name = e.Name,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department?.Name ?? string.Empty
                })
                .ToList();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee = _context.Employees
                .Include(e => e.Department)
                .Where(e => e.id == id)
                .ToList()
                .Select(e => new EmployeeDto
                {
                    Id = e.id,
                    Name = e.Name,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department?.Name ?? string.Empty
                })
                .FirstOrDefault();

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        [HttpPost]
        public IActionResult CreateEmployee(EmployeeDto employeeDto)
        {
            var department = _context.Departments.Find(employeeDto.DepartmentId);
            if (department == null)
            {
                return BadRequest("Department not found");
            }

            var employee = new Employee
            {
                Name = employeeDto.Name,
                DepartmentId = employeeDto.DepartmentId
            };

            _context.Employees.Add(employee);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.id },
                new EmployeeDto
                {
                    Id = employee.id,
                    Name = employee.Name,
                    DepartmentId = employee.DepartmentId,
                    DepartmentName = department.Name
                });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(Guid id, EmployeeDto employeeDto)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.id == id);
            if (employee == null)
            {
                return NotFound();
            }

            var department = _context.Departments.FirstOrDefault(d => d.id == employeeDto.DepartmentId);
            if (department == null)
            {
                return BadRequest("Department not found");
            }

            employee.Name = employeeDto.Name;
            employee.DepartmentId = employeeDto.DepartmentId;

            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(Guid id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.id == id);
            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
