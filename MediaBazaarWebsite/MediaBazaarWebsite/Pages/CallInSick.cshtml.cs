using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWebsite.Pages
{
    public class CallInSickModel : PageModel
    {
        public Shift _selectedShift;
		[BindProperty]
		public string _reason { get; set; }
        private ShiftController _shiftController;
		private EmployeeController _employeeController;
		private DBHelper _dbHelper = new DBHelper();
		private Employee _loggedInEmployee;

		public CallInSickModel()
		{
            _shiftController = new();
			_employeeController = new();
			foreach (Shift shift in _dbHelper.ReadShifts(_employeeController))
			{
				_shiftController.AddShift(shift);
			}
			foreach (Employee employee in _dbHelper.ReadEmployees())
			{
				_employeeController.AddEmployee(employee);
			}
		}
        public void OnGet(int id)
        {
			_selectedShift = _shiftController.GetById(id);
			_loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));
			
		}
		public IActionResult OnPost()
		{
			CancelledShift cancelledShift = new CancelledShift();
			cancelledShift.AssignedEmployee = _loggedInEmployee;
			cancelledShift.Shift = _selectedShift;
			cancelledShift.Reason = _reason;

			CancelledShiftController cancelledShiftController = new();
			cancelledShiftController.Add(cancelledShift);
			_shiftController.DeleteShift(_selectedShift);
			return RedirectToPage("Index");
		}
    }
}
