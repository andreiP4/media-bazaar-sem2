using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
	public class Shift
	{
		private int _id;
		private static int _idSeeder = 0;
		private Employee _employee;
		private ShiftType _shiftType;
		private DateOnly _date;

        public Shift()
        {
            _id = _idSeeder++;
        }
  //      public Shift(Employee employee, ShiftType shiftType, DateOnly date)
		//{
		//	_id = _idSeeder++;
		//	_employee = employee;
		//	_shiftType = shiftType;
		//	_date = date;
		//}

		public Employee Employee { get; set; }
		public DateOnly Date { get; set; }
		public int Id { get; set; }
		public ShiftType ShiftType { get; set; }

		public override string ToString()
		{

			return $"{Id}: {Employee.Name} on {Date} in the {ShiftType}";
		}
	}
}
