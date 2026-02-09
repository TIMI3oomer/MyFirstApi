namespace depemp.DTOs
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public Guid DepartmentId { get; set; }
        public required string DepartmentName { get; set; }
    }
}
