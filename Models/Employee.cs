using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace depemp.modles
{
    public class Employee
    {
        [Key]
        public Guid id { get; set; } = Guid.NewGuid();
        [Required]
        public required string Name { get; set; }
        public Guid DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }


    }
}
