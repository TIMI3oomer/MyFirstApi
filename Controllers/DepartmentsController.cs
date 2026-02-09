using depemp.Database;
using depemp.modles;
using depemp.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace depemp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly AppDatabaseContext _context;

        public DepartmentController(AppDatabaseContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetDepartments()
        {
            var departments = _context.Departments.Select(d => new DepartmentDto
            {
                Id = d.id,
                Name = d.Name,
                Employees = d.Employees.Select(e => new EmployeeDto
                {
                    Id = e.id,
                    Name = e.Name,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = d.Name
                }).ToList()
            }).ToList();
            return Ok(departments);
        }
        [HttpGet("{id}")]
        public IActionResult GetDepartmentById(Guid id)
        {
            var department = _context.Departments
                .Select(d => new DepartmentDto
                {
                    Id = d.id,
                    Name = d.Name,
                    Employees = d.Employees.Select(e => new EmployeeDto
                    {
                        Id = e.id,
                        Name = e.Name,
                        DepartmentId = e.DepartmentId,
                        DepartmentName = d.Name
                    }).ToList()
                })
                .FirstOrDefault(d => d.Id == id);

            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }
        [HttpPost]
        public IActionResult CreateDepartment(DepartmentDto departmentDto)
        {
            var department = new Department
            {
                Name = departmentDto.Name
            };
            _context.Departments.Add(department);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetDepartmentById), new { id = department.id }, new DepartmentDto { Id = department.id, Name = department.Name });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateDepartment(Guid id, DepartmentDto departmentDto)
        {
            var department = _context.Departments.FirstOrDefault(d => d.id == id);
            if (department == null)
            {
                return NotFound();
            }
            department.Name = departmentDto.Name;
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDepartment(Guid id)
        {
            var department = _context.Departments.FirstOrDefault(d => d.id == id);
            if (department == null)
            {
                return NotFound();
            }
            _context.Departments.Remove(department);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
