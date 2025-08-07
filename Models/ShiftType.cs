using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamShiftScheduler.Models
{
    public class ShiftType
    {
        public int Id { get; set; }

        public string Name { get; set; }         // Ex: "Day Shift", "Night Shift"
        public TimeSpan StartTime { get; set; }  // Ex: 08:00
        public TimeSpan EndTime { get; set; }    // Ex: 16:30 ou 18:00

        public double DurationHours { get; set; }   // 8.5 ou 10.0

        public int DaysOffAfterShift { get; set; }  // 2 se 8.5h, 3 se 10h

        public ICollection<WorkSchedule> WorkSchedules { get; set; } // 1:N Um ShiftType pode estar em muitos WorkSchedules

    }
}
