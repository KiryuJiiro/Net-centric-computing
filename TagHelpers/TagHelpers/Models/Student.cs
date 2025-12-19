// Models/Student.cs
using System.ComponentModel.DataAnnotations;

namespace MvcDemo.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [EmailAddress]
        [Display(Name = "Student Email")]
        public string Email { get; set; }

        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }

        public string Course { get; set; }
    }
}
