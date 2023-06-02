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

        public CancelledShift[] Filter(CancelledShift[] shifts, string filter)
        {
            List<CancelledShift> results = new();

            switch (filter)
            {
                case "Date Ascending":
                    {
                        results = shifts.ToList();
                        break;
                    }
                case "Date Descending":
                    {
                        for (int i = shifts.Length - 1; i >= 0; i--)
                        {
                            results.Add(shifts[i]);
                        }
                        break;
                    }
                case "Viewed":
                    {
                        foreach (CancelledShift shift in shifts)
                        {
                            if (shift.IsViewed) 
                            {
                                results.Add(shift);
                            }
                        }
                        break;
                    }
                case "Sent":
                    {
						foreach (CancelledShift shift in shifts)
						{
							if (!shift.IsViewed)
							{
								results.Add(shift);
							}
						}
						break;
					}
                case "All Shifts":
                    {
                        results = shifts.ToList();
                        break;
                    }
            }
            return results.ToArray();
        }
    }
}
