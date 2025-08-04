using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CRUDEmployee.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(100, ErrorMessage = "Max Length 100 char.")]
        [Remote(action: "IsNameAvailable", controller: "Student", ErrorMessage = "The name already exist. ")]
        public string FullName { get; set; }

        [Range(18, 60, ErrorMessage = "Age between 18 and 60")]
        public int Age { get; set; }

        [Required]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; } = null!;
    }
}
