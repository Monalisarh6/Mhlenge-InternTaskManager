using InternTaskManager.Data;
using InternTaskManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InternTaskManager.Services
{
    public class LeaveCheckResult
    {
        public List<string> Errors { get; set; } = new List<String>();
        public int WorkingDays { get; set; }

        public bool IsValid
        {
            get { return Errors.Count == 0; }
        }
    }
    public class LeaveService
    {
        private readonly ApplicationDbContext _db;

       public  LeaveService(ApplicationDbContext db)
        {
            _db = db;
        }

        public LeaveBalance GetOrCreateBalance(string userId, LeaveType leaveType, int year)
        {


            LeaveBalance? balance = _db.LeaveBalances.FirstOrDefault(b => 
                                    b.UserId == userId &&
                                    b.LeaveTypeId == leaveType.Id && b.Year == year);
            if (balance == null)
            {
                balance = new LeaveBalance
                {
                    UserId = userId,
                    LeaveTypeId = leaveType.Id,
                    Year = year,
                    EntitledDays = leaveType.DefaultDays
                };
                _db.LeaveBalances.Add(balance);
                _db.SaveChanges();
            }
            return balance;


         
        }
        public LeaveCheckResult CheckRequest(string userId, int leaveTypeId, DateTime start, DateTime end)
        {
            LeaveCheckResult result = new LeaveCheckResult();
            start = start.Date;
            end = end.Date;

            LeaveType? leaveType = _db.LeaveTypes.FirstOrDefault(t => t.Id == leaveTypeId && t.IsActive);
            if (leaveType == null)
            {
                result.Errors.Add("Please choose a valid leave type");
                return result;
            }

            if(end < start)
            {
                result.Errors.Add("The end date cannot be before the start date");
                return result;
            }

            if(start.Year != end.Year)
            {
                result.Errors.Add("A request cannot span two Calender years, Please two separate requests");
                return result;
            }

            if(!leaveType.AllowPastDates && start < DateTime.Today)
            {
                result.Errors.Add(leaveType.Name + "Leave cannot start in the past.");

            }
            

            List<DateTime> holidays = _db.PublicHolidays.Where(h => h.Date >= start && h.Date <= end).Select(h => h.Date).ToList();

            result.WorkingDays = LeaveCalculator.CountWorkingDays(start, end, holidays);
            if(result.WorkingDays == 0)
            {
                result.Errors.Add("The dates you chose only cover weekends or public holidays. ");
                return result;
            }
            bool overlaps = _db.LeaveRequests.Any(r => 
            r.UserId == userId && 
            (r.Status == LeaveStatus.Pending || r.Status == LeaveStatus.Approved) && 
            r.StartDate <= end && 
            r.EndDate >= start);

            if(overlaps)
            {
                result.Errors.Add("You already have a pending or approved request that overlaps these dates");
            }

            LeaveBalance balance = GetOrCreateBalance(userId, leaveType, start.Year);
            if(result.WorkingDays > balance.RemainingDays)
            {
                result.Errors.Add("Not enough " + leaveType.Name + "leave. you asked for" + result.WorkingDays + " working day(s) but have " + balance.RemainingDays + " left for " + start.Year + " . ");

            }
            return result;
        }

        //check the leave balance
        public List<LeaveBalance> GetBalancesForUser(string userId, int year)
        {
            List<LeaveType> types = _db.LeaveTypes.Where(t => t.IsActive).ToList();

            foreach (LeaveType type in types)
            {
                GetOrCreateBalance(userId, type, year);
            }

            return _db.LeaveBalances
                .Include(b => b.LeaveType)
                .Where(b => b.UserId == userId && b.Year == year)
                .ToList();
        }
    }
}
