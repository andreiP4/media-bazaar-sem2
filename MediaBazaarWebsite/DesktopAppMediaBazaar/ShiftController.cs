using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
	internal class ShiftController
	{
		private List<Shift> _shifts;

		public Shift[] GetAll(Employee employee)
		{
			List<Shift> foundShifts = new();
			foreach (Shift shift in _shifts)
			{
				if (shift.Employee == employee)
					foundShifts.Add(shift);
			}
			return foundShifts.ToArray();
		}

		public void CreateShift(DateTime startDate, DateTime endDate, Employee employee, ShiftType shiftType)
		{
			Shift shift = new Shift(startDate, endDate, employee, shiftType);
			_shifts.Add(shift);
		}

		public void DeleteShift(Shift shift)
		{
			_shifts.Remove(shift);
		}
	}
}
