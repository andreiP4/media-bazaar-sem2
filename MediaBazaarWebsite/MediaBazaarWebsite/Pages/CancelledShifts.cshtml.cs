using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using ClassLibrary.Interfaces;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWebsite.Pages
{
    public class CancelledShiftsModel : PageModel
    {
        CancelledShiftController _cancelledShiftController;
        [BindProperty]
        public CancelledShift[] _cancelledShifts { get; set; }
        Employee _loggedInEmployee;
        EmployeeController _employeeController;
        public CancelledShiftsModel()
        {
			_cancelledShiftController = new(new DALCancelledShiftController());
            _employeeController = new(new DALEmployeeController());
		}
        public void OnGet()
        {
			_loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));

            _cancelledShifts = _cancelledShiftController.GetAllAssigned(_loggedInEmployee);

		}
    }
}
