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
        public Shift(Employee employee, DateTime date, int shift)
        {
            Employee = employee;
            Date = date;
            Type = shift;
        }

        public Shift(int id, DateTime date, int shift)
        {
            Id = id;
            Date = date;
            Type = shift;
        }
        public Shift(int id, Employee employee, DateTime date, int shift, bool isCancelled)
        {
            Id = id;
            Date = date;
            Type = shift;
            Employee = employee;
            IsCancelled = isCancelled;
        }
        public int Id { get; private set; }
        public Employee Employee { get; private set; }
        public DateTime Date { get; private set; }
        public int Type { get; private set; }
        public bool IsCancelled { get; set; }

        public void SetEmployee(Employee employee)
        {
            Employee = employee;
        }
        public string GetType()
        {
            return Enum.GetName((ShiftType)Type);
        }

        public override string ToString()
        {
            return $"{Id}: {Employee.Name} on {DateOnly.FromDateTime(Date)} in the {GetType()}";
        }
        public void Deconstruct(out DateTime date, out Dictionary<ShiftType, bool> shifts)
        {
            date = Date;
            shifts = new Dictionary<ShiftType, bool>
            {
                { ShiftType.Morning, Type == (int)ShiftType.Morning },
                { ShiftType.Afternoon, Type == (int)ShiftType.Afternoon },
                { ShiftType.Evening, Type == (int)ShiftType.Evening }
            };
        }
    }
}
