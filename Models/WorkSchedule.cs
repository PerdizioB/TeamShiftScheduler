using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamShiftScheduler.Models
{
    public class WorkSchedule
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public int ShiftTypeId { get; set; }
        public ShiftType ShiftType { get; set; }

        public DateTime WorkDate { get; set; }
        public bool IsOffDay { get; set; }  // Indica folga ou trabalho

    }

}
