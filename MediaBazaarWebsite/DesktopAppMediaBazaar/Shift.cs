using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
	internal class Shift
	{
		private Employee _employee;
		private ShiftType _shiftType;

		public Shift(Employee employee, ShiftType shiftType)
		{
			_employee = employee;
			_shiftType = shiftType;
		}

		public Employee Employee
		{
			get;
		}
	}
}
