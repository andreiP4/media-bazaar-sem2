using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWebsite.Pages
{
    public class CallInSickModel : PageModel
    {
        public Shift _selectedShift;
		[BindProperty]
		public string _reason { get; set; }
		private int Id { get; set; } = 5;
        private ShiftController _shiftController;
		private EmployeeController _employeeController;
		//private Employee _loggedInEmployee;

		public CallInSickModel()
		{
            _shiftController = new(new DALShiftController());
			_employeeController = new(new DALEmployeeController());
		}
        public void OnGet(int id)
        {
			Id = id;
			_selectedShift = _shiftController.GetById(id);
			_employeeController.LoggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username")); ;
		}
		public IActionResult OnPost()
		{
			CancelledShift cancelledShift = new CancelledShift();
			cancelledShift.AssignedEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));
			cancelledShift.Shift = _shiftController.GetById(Id);
			cancelledShift.Reason = _reason;

			CancelledShiftController cancelledShiftController = new(new DALCancelledShiftController());
			cancelledShiftController.Add(cancelledShift);
			//_shiftController.DeleteShift(_selectedShift);
			return RedirectToPage("Index");
		}
    }
}
