using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace InternTaskManager.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Employee Number")]
        public string EmployeeNumber { get; set; } = string.Empty;

        public string? IdentityUserId { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Department {  get; set; } = string.Empty;


        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [JsonIgnore]
        public List<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();


        //im testing something
        /*[Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
       //end*/


        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}
