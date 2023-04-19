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
        public int Id { get; set; }
        public Shift Shift { get; set; }
        public Employee AssignedEmployee { get; set; }
        public string Reason { get; set; }
        public Employee NewEmployee { get; set; }
    }
}
