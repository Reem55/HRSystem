using System;

namespace HRSystem.Leaves
{
    public static class WorkingDaysCalculator
    {
        public static int Calculate(DateTime startDate, DateTime endDate)
        {
            if (endDate < startDate)
            {
                return 0;
            }

            var days = 0;
            var current = startDate.Date;
            var end = endDate.Date;

            while (current <= end)
            {
                if (current.DayOfWeek != DayOfWeek.Friday && current.DayOfWeek != DayOfWeek.Saturday)
                {
                    days++;
                }
                current = current.AddDays(1);
            }

            return days;
        }
    }
}
