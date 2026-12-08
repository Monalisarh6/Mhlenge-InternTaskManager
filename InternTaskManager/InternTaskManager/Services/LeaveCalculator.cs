namespace InternTaskManager.Services
{
    public static class LeaveCalculator
    {
        public static int CountWorkingDays(DateTime start, DateTime end, List<DateTime> holidays)
        {
            int workingDays = 0;
            DateTime day = start.Date;

            while (day <= end.Date)
            {
                bool isWeekend = day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday;
                bool isHoliday = holidays.Contains(day);

                if(!isWeekend && !isHoliday)
                {
                    workingDays++;
                }
                day = day.AddDays(1);
            }
            return workingDays;
        }
    }
}
