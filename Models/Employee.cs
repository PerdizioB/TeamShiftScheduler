using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamShiftScheduler.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Position { get; set; }
        public bool Active { get; set; } = true;
        public int? ShiftTypeId { get; set; }        
        public ShiftType? ShiftType { get; set; }      
    }

}
