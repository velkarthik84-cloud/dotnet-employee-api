using System.ComponentModel.DataAnnotations;

namespace EmployeeApi.Models
{
    public class EmployeeUpdateDto
    {
        [StringLength(50, MinimumLength = 1)]
        public string? FirstName { get; set; }

        [StringLength(50, MinimumLength = 1)]
        public string? LastName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? Department { get; set; }

        [StringLength(100)]
        public string? JobTitle { get; set; }

        [Range(0, 1000000)]
        public decimal? Salary { get; set; }

        public bool? IsActive { get; set; }
    }
}