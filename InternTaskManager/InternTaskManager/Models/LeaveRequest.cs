using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace InternTaskManager.Models
{
    public enum LeaveStatus { Pending, Approved, Rejected }

    public class LeaveRequest
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;   // who requested it
        public IdentityUser? User { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required, StringLength(500)]
        public string Reason { get; set; } = string.Empty;   // why they want leave

        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

        [StringLength(500)]
        public string? DecisionReason { get; set; }          // admin's reason
        public string? DecidedByUserId { get; set; }
        public DateTime? DecidedOn { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}