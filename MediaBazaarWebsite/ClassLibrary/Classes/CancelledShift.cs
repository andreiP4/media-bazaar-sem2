using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Classes
{
	public class CancelledShift
	{
        public CancelledShift()
        {
            
        }
        public CancelledShift(int id, Shift shift, Employee assignedEmployee, Employee? newEmployee, string reason)
        {
            Id = id;
            Shift = shift;
            AssignedEmployee = assignedEmployee;
            NewEmployee = newEmployee;
            Reason = reason;
        }
        public int Id { get; set; }
        public Shift Shift { get; set; }
        public Employee AssignedEmployee { get; set; }
        public string Reason { get; set; }
        public Employee? NewEmployee { get; set; }
    }
}
