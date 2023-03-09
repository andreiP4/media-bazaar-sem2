using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
	internal class Shift
	{
		private DateTime _startTime;
		private DateTime _endTime;
		private Employee _employee;
		private ShiftType _shiftType;

		public Shift(DateTime startTime, DateTime endTime, Employee employee, ShiftType shiftType)
		{
			_startTime = startTime;
			_endTime = endTime;
			_employee = employee;
			_shiftType = shiftType;
		}

		public Employee Employee
		{
			get;
		}
	}
}
