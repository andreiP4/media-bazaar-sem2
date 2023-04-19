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
		private Employee _loggedInEmployee;

		public CallInSickModel()
		{
            _shiftController = new(new DALShiftController());
			_employeeController = new(new DALEmployeeController());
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
			//_shiftController.DeleteShift(_selectedShift);
			return RedirectToPage("Index");
		}
    }
}
