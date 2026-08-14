using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "{0} can't be empty or null")]
        [StringLength(40, MinimumLength = 3)]
        [RegularExpression("^[A-Za-z .]+$")]
        public string? FirstName { get; set; }

        [StringLength(40, MinimumLength = 3, ErrorMessage = "{0} should be between {2} and {1} characters long")]
        [RegularExpression("^[A-Za-z .]$", ErrorMessage = "{0} should contain only alphabets, space and dot (.)")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "{0} can't be empty or null")]
        [EmailAddress]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int DepartmentId { get; set; }
        public string? Designation { get; set; }
        public decimal Salary { get; set; }
        public DateTime DateOfJoining { get; set; }
        public bool IsActive { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Gender gender { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }
}
