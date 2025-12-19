using System.ComponentModel.DataAnnotations;

namespace CustomerRegistrationform.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100")]
        [Required(ErrorMessage = "Please enter age")]
        public int Age { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "PhoneNumber must be 10 digits")]
        public string Number { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 7,ErrorMessage = "Password must be of length 7 to 30")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="Passwords does not match")]
        [Display(Name = "Re-Enter Password")]
        public string Repassword { get; set; }

        [Required]
        public string PaymentMethods {  get; set; }
    }
}
