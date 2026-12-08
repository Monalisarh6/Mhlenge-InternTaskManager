namespace InternTaskManager.Models
{
    public class LeaveBalance
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }

        public int Year { get; set; }

        public int EntitledDays { get; set; }
        public int UsedDays { get; set; }
        public int PendingDays { get; set; }

        public int RemainingDays
        {
            get { return EntitledDays - UsedDays - PendingDays; }
        }

    }
}
