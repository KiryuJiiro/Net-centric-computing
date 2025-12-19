using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace lab5no2.Models
{

    public class Student
    {
        [Key]  // Primary key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // IDENTITY(1,1)
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]  // NVARCHAR(100)
        public string Name { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        [MaxLength(10)]  // NVARCHAR(10)
        public string Grade { get; set; }
    }
}
