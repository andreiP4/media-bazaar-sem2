using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.Classes;

namespace ClassLibrary.Controllers
{
    public class ShiftController
    {
        private List<Shift> _shifts;

        public ShiftController()
        {
            _shifts = new List<Shift>();
        }

        public void AddShift(Shift shift)
        {
            _shifts.Add(shift);
        }

        public void DeleteShift(Shift shift)
        {
            _shifts.Remove(shift);
        }

        public Shift[] GetAll()
        {
            return _shifts.ToArray();
        }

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

        public Shift GetById(int id)
        {
            foreach (Shift shift in _shifts)
            {
                if (shift.Id == id) return shift;
            }
            return null;
        }
    }
}
