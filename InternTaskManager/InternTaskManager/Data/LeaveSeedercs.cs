using InternTaskManager.Migrations;
using InternTaskManager.Models;
using Microsoft.IdentityModel.Tokens;
namespace InternTaskManager.Data
{
    public class LeaveSeedercs
    {
        public static void Seed(ApplicationDbContext db)
        {
            if (!db.LeaveTypes.Any())
            {
                db.LeaveTypes.Add(new LeaveType { Name = "Annual", DefaultDays = 15, AllowPastDates = false });
                db.LeaveTypes.Add(new LeaveType { Name = "Sick", DefaultDays = 10, AllowPastDates = true }); // RequiredAttachment = true });
                db.LeaveTypes.Add(new LeaveType { Name = "Family Responsibility", DefaultDays = 3, AllowPastDates = true });
                db.SaveChanges();

            }
            if (!db.PublicHolidays.Any())
            {
                AddHoliday(db, DateTime.Now.Year, 1, 1, "New Year's Day");
                AddHoliday(db, DateTime.Now.Year, 3, 21, "Human Rights Day");
                AddHoliday(db, DateTime.Now.Year, 4, 3, "Good Friday");
                AddHoliday(db, DateTime.Now.Year, 4, 6, "Family Day");
                AddHoliday(db, DateTime.Now.Year, 4, 27, "Freedom Day");
                AddHoliday(db, DateTime.Now.Year, 5, 1, "Workers' Day");
                AddHoliday(db, DateTime.Now.Year, 8, 9, "National Women's Day");
                AddHoliday(db, DateTime.Now.Year, 9, 24, "Heritage Day");
                AddHoliday(db, DateTime.Now.Year, 12, 16, "Day of Reconcilliation");
                AddHoliday(db, DateTime.Now.Year, 12, 25, "Christmas Day");
                AddHoliday(db, DateTime.Now.Year, 12, 26, "Day of Goodwill");
                db.SaveChanges();
            }
        }
        private static void AddHoliday(ApplicationDbContext db, int year, int month, int day, string name)
        {
            db.PublicHolidays.Add(new PublicHoliday { Date = new DateTime(year, month, day), Name = name });

        }
    }
}
