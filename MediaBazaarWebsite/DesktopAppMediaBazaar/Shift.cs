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
		private List<ShiftType> _shiftTypes;
		private DateOnly _date;

        public Shift()
        {
            _id = _idSeeder++;
			_shiftTypes = new List<ShiftType>();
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

		public void AddShiftType(ShiftType shiftType)
		{
			_shiftTypes.Add(shiftType);
		}
		public ShiftType[] GetAllShiftTypes()
		{
			return _shiftTypes.ToArray();
		}
		public override string ToString()
		{
			string shiftTypes = String.Join(", ", _shiftTypes.ToArray());

			return $"{Id}: {Employee.Name} on {Date} in the {shiftTypes}";
		}
	}
}
