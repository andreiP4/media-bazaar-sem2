using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.Classes;
using ClassLibrary.Interfaces;

namespace ClassLibrary.Controllers
{
    public class ShiftController
    {
        private IShiftController _shiftDal;

        public ShiftController(IShiftController shiftController)
        {
            _shiftDal = shiftController;
        }

        public bool AddShift(Shift shift)
        {
            return _shiftDal.Create(shift);
        }

        public bool DeleteShift(Shift shift)
        {
            return _shiftDal.Delete(shift);
        }

        public Shift[] GetAll()
        {
            return _shiftDal.GetAll();
        }

        public Shift[] GetAllAssigned(DateOnly dateOnly, int type, Employee employee)
        {
            return _shiftDal.GetAllAssigned(dateOnly, type, employee);
        }

        public Shift GetById(int id)
        {
            return _shiftDal.GetById(id);
        }
    }
}
