using ClassLibrary.Classes;
using ClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Controllers
{
	public class CancelledShiftController
	{
        private ICancelledShiftController _cancelledShiftDal;
        public CancelledShiftController(ICancelledShiftController cancelledShiftController)
        {
            _cancelledShiftDal = cancelledShiftController;
        }
        public bool Add(CancelledShift cancelledShift, IShiftController shiftController)
        {
            cancelledShift.Shift.IsCancelled = true;
            shiftController.Update(cancelledShift.Shift);
            return _cancelledShiftDal.Create(cancelledShift);
        }
        public bool Delete(CancelledShift cancelledShift)
        {
            return _cancelledShiftDal.Delete(cancelledShift);
        }
        public CancelledShift GetById(int id)
        {
            return _cancelledShiftDal.GetById(id);
        }
        public CancelledShift[] GetAllAssigned(Employee employee) // currently working for the Assigned Employee
        {
            return _cancelledShiftDal.GetAllAssigned(employee);
        }
		public CancelledShift[] GetAll()
		{
			return _cancelledShiftDal.GetAll();
		}

        public CancelledShift[] GetAllAssignedFiltered(string filters, int id)
        {
            return _cancelledShiftDal.GetAllAssignedFiltered(filters, id);
        }

        public string Filter(string[] filters, int id)
        {
            string filter = "SELECT c.Id, c.ShiftID, c.AssignedEmployeeID, c.NewEmployeeID, c.Reason, c.IsViewed FROM CancelledShift AS c INNER JOIN Shift AS s ON c.ShiftID = s.Id WHERE c.AssignedEmployeeID = @id";


			if (filters[0] == "Date Ascending")
            {
                if (filters[1] == "Viewed")
                {
                    filter = filter + " AND c.IsViewed = 1 ORDER BY s.Date";
                }
                else if (filters[1] == "Sent")
                {
					filter = filter + " AND c.IsViewed = 0 ORDER BY s.Date";
				}
                else if (filters[1] == "All Shifts")
                {
					filter = filter + " ORDER BY s.Date";
				}
			}
            else if (filters[0] == "Date Descending")
            {
				if (filters[1] == "Viewed")
				{
					filter = filter + " AND c.IsViewed = 1 ORDER BY s.Date DESC";
				}
				else if (filters[1] == "Sent")
				{
					filter = filter + " AND c.IsViewed = 0 ORDER BY s.Date DESC";
				}
				else if (filters[1] == "All Shifts")
				{
					filter = filter + " ORDER BY s.Date DESC";
				}
			}
			return filter;
        }
    }
}
