using System.ComponentModel.DataAnnotations;
namespace InternTaskManager.Models
{
    public class LeaveType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(60)]
        public string Name { get; set; } = string.Empty;

        public int DefaultDays { get; set; }

        public bool AllowPastDates { get; set; }

        public bool IsActive { get; set; } = true;

       // public bool RequiredAttachment { get; set; } = true;
    }
}
