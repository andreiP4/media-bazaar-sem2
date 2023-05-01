
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using Microsoft.Build.Framework;

namespace MediaBazaarWebsite.Pages
{
    public class HomeModel : PageModel
    {
        public Employee _loggedInEmployee;
        private EmployeeController _employeeController;
        private ShiftController _shiftController;
		[BindProperty]
		public Shift[] _assignedShifts { get; set; }

        public HomeModel()
        {
            _employeeController = new(new DALEmployeeController());
            _shiftController = new(new DALShiftController());
        }
        public void OnGet()
        {
            if (HttpContext.Session.GetString("username") != null)
            {
                _loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));
            }
            _assignedShifts = _shiftController.GetAllAssigned(_loggedInEmployee);
        }
    }
}
