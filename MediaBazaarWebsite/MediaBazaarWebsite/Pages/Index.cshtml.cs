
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
            var now = DateTime.Now;
            var startOfWeek = now.AddDays(-(int)now.DayOfWeek + 1);
            List<Shift> allAssignedShifts = new List<Shift>();

            for (int i = 0; i < 7; i++)
            {
                var date = startOfWeek.AddDays(i);
                for (int j = 0; j < 3; j++)
                {
                    var type = (ShiftType)j;
                    var shifts = _shiftController.GetAllAssigned(DateOnly.FromDateTime(date), (int)type, _loggedInEmployee);
                    allAssignedShifts.AddRange(shifts);
                }
            }

            _assignedShifts = allAssignedShifts.ToArray();
        }
    }
}
