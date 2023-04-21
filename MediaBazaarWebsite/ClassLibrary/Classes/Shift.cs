using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Classes
{
    public class Shift
    {
        public Shift() { }
        public Shift(Employee employee, DateTime date, ShiftType shift)
        {
            Employee = employee;
            Date = date;
            ShiftType = shift;
            IsCancelled = false;
        }

        public Shift(int id, DateTime date, ShiftType shift)
        {
            Id = id;
            Date = date;
            ShiftType = shift;
            IsCancelled = false;
        }
		public Shift(int id, Employee employee, DateTime date, ShiftType shift, bool isCancelled)
		{
			Id = id;
			Date = date;
			ShiftType = shift;
            Employee = employee;
            IsCancelled = isCancelled;
		}
		public int Id { get; private set; }
		public Employee Employee { get; private set; }
		public DateTime Date { get; private set; }
		public ShiftType ShiftType { get; private set; }
        public bool IsCancelled { get; set; }

		public void SetEmployee(Employee employee)
        {
            Employee = employee;
        }
        public string GetType()
        {
            return Enum.GetName(ShiftType);
        }

        public override string ToString()
        {
            return $"{Id}: {Employee.Name} on {DateOnly.FromDateTime(Date)} in the {ShiftType}";
        }
    }
}
