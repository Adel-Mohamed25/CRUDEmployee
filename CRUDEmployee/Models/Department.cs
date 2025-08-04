using CRUDEmployee.Models;
using System.ComponentModel.DataAnnotations;

public class Department
{
    public int Id { get; set; }

    [Required(ErrorMessage = $"{nameof(Name)} is required.")]
    [MaxLength(100, ErrorMessage = "Max Length 100 char.")]
    public string Name { get; set; }

    [Range(1, 500, ErrorMessage = "{0} should be between {1} and {2}")]
    public int Capacity { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();

}
