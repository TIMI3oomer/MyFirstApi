using System.ComponentModel.DataAnnotations;

namespace depemp.modles
{
    public class Department
    {
        [Key]
        public Guid id { get; set; } = Guid.NewGuid();
        [Required]
        public required string Name { get; set; }
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }
}
