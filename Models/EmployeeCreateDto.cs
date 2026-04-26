using System.ComponentModel.DataAnnotations;

namespace EmployeeApi.Models
{
    public class EmployeeCreateDto
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, MinimumLength = 1)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, MinimumLength = 1)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Job title is required")]
        [StringLength(100)]
        public string JobTitle { get; set; } = string.Empty;

        [Range(0, 1000000)]
        public decimal Salary { get; set; }

        // Example for Swagger UI
        public static EmployeeCreateDto Example => new()
        {
            FirstName  = "John",
            LastName   = "Smith",
            Email      = "john.smith@company.com",
            Department = "Engineering",
            JobTitle   = "Software Developer",
            Salary     = 75000
        };
    }
}