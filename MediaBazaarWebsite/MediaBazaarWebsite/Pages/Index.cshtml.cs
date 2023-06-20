using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using Microsoft.Build.Framework;
using DataAccessLayer;

namespace MediaBazaarWebsite.Pages
{
    public class HomeModel : PageModel
    {
        public Employee _loggedInEmployee;
        private EmployeeController _employeeController;
        private ShiftController _shiftController;
        private AnnouncemetsController _announcemetsController;
		[BindProperty]
		public Shift[] _assignedShifts { get; set; }
        [BindProperty]
        public Announcements[] _announcements { get; set; }

        public List<int> shiftIdsToCancel = new();

        public HomeModel()
        {
			_employeeController = new(new DALEmployeeController());
			_shiftController = new(new DALShiftController());
            _announcemetsController = new(new DALAnnouncementsController());
		}
        public void OnGet()
        {
            if (HttpContext.Session.GetString("username") != null)
            {
                _loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));
            }
            _assignedShifts = _shiftController.GetFutureShiftsByEmp(_loggedInEmployee);
            _assignedShifts = _assignedShifts.OrderBy(shift => shift.Date).ToArray();

            shiftIdsToCancel = _shiftController.GetShiftIdsToCancelByEmp(_loggedInEmployee, _assignedShifts);

            _announcements = _announcemetsController.GetAllCurrent(); 
		}
    }
}
