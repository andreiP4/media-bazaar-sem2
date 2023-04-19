using ClassLibrary.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Controllers
{
	public class CancelledShiftController
	{
        private List<CancelledShift> _cancelledShifts = new List<CancelledShift>();
        public CancelledShiftController()
        {
            
        }
        public CancelledShift[] GetAll()
        {
            return _cancelledShifts.ToArray();
        }
        public void Add(CancelledShift cancelledShift)
        {
            _cancelledShifts.Add(cancelledShift);
        }
        public void Delete(CancelledShift cancelledShift)
        {
            _cancelledShifts.Remove(cancelledShift);
        }
        public void Search()
        {
            // later change
        }
    }
}
