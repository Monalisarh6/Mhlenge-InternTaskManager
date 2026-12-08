using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace InternTaskManager.Models
{
    public enum LeaveStatus { Pending, Approved, Rejected }

    public class LeaveRequest
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;   
        public IdentityUser? User { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required, StringLength(500)]
        public string Reason { get; set; } = string.Empty;   

        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

        [StringLength(500)]
        public string? DecisionReason { get; set; }          
        public string? DecidedByUserId { get; set; }
        public DateTime? DecidedOn { get; set; }

        public int? LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }

        public int WorkingDays { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

       /* [StringLength(260)]
        public string? AttachmentFileName { get; set; }

        [StringLength(100)]
        public string? AttachmentGeneratedName { get; set; }*/
    }
}