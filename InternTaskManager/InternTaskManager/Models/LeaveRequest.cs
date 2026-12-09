
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace InternTaskManager.Models
{
    public enum LeaveType
    {
        Annual,
        sick,
        FamilyResponsibility,
        Unpaid
    }
    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }
    public class LeaveRequest : IValidatableObject
    {
        public int Id { get; set; }

        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }

        [JsonIgnore]
        public Employee? Employee { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "start Date")]
        public DateTime StartDate { get; set; }


        [Required, DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }


        [Display(Name = "Leave Type")]
        public LeaveType LeaveType { get; set; }


        [Required, StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(EndDate < StartDate)
            {
                yield return new ValidationResult(
                    "End Date cannot be ealier than start Date",
                    new[] { nameof(EndDate) });
            }
        }
    }
}
