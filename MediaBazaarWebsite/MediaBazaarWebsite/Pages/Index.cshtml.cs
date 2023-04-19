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
        private EmployeeController _employeeController = new EmployeeController();
        private ShiftController _shiftController = new ShiftController();
        private CancelledShiftController _cancelledController = new CancelledShiftController();
		[BindProperty]
		public Shift[] _assignedShifts { get; set; }
        private DBHelper _dbHelper = new DBHelper();
        public bool _loggedIn = false;
        [BindProperty]
        [Required]
        public string _reason { get; set; }
        [BindProperty]
        [HiddenInput]
        public int index { get; set; }
        [BindProperty]
        public Shift _selectedShift { get; set; }

		public HomeModel()
        {
            foreach (Employee employee in _dbHelper.ReadEmployees())
            {
                _employeeController.AddEmployee(employee);
            }
            foreach (Shift shift in _dbHelper.ReadShifts(_employeeController))
            {
                _shiftController.AddShift(shift);
            }
        }
        public void OnGet()
        {
            if (HttpContext.Session.GetString("username") != null)
            {
                _loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));
                _loggedIn = true;
            }
            _assignedShifts = _shiftController.GetAll(_loggedInEmployee);
		}
        //public void OnPost()
        //{
        //    CancelledShift _cancelledShift = new CancelledShift();
        //    _cancelledShift.AssignedEmployee = _loggedInEmployee;
        //    _cancelledShift.Reason = _reason;

        //    //int index = Convert.ToInt32(Request.Form["Index"]);

        //    _cancelledShift.Shift = _assignedShifts[index];

        //    _cancelledController.Add(_cancelledShift);

        //}
    }
}
