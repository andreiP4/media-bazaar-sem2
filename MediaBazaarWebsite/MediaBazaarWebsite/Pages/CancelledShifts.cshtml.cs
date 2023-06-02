using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using ClassLibrary.Interfaces;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography.Xml;

namespace MediaBazaarWebsite.Pages
{
	public class CancelledShiftsModel : PageModel
	{
		CancelledShiftController _cancelledShiftController;
		VacationController _vacationController;
		[BindProperty]
		public CancelledShift[] _cancelledShifts { get; set; }

		[BindProperty]
		public Vacation[] _vacations { get; set; }

		public string[] AllFilters { get; set; } = new string[5] { "Date Ascending", "All Shifts", "Start Date Ascending", "End Date Ascending", "All Vacations" };

		public string[] AllDisplays = new string[5] { "Date Descending", "All Shifts", "Start Date Descending", "End Date Descending", "All Vacations" };

		[BindProperty]
		public string DateFilter { get; set; }

		[BindProperty]
		public string ShiftFilter { get; set; }

		[BindProperty]
		public string StartDateFilter { get; set; }

		[BindProperty]
		public string EndDateFilter { get; set; }

		[BindProperty]
		public string VacationFilter { get; set; }

		[BindProperty]
		public string DateDisplay { get; set; }

		[BindProperty]
		public string ShiftDisplay { get; set; }

		[BindProperty]
		public string StartDateDisplay { get; set; }

		[BindProperty]
		public string EndDateDisplay { get; set; }

		[BindProperty]
		public string VacationDisplay { get; set; }

		public static string date;
		public static string shift;
		public static string startdate;
		public static string enddate;
		public static string vacation;
		public static string datedisplay;
		public static string shiftdisplay;
		public static string startdatedisplay;
		public static string enddatedisplay;
		public static string vacationdisplay;

		Employee _loggedInEmployee;
        EmployeeController _employeeController;
        public CancelledShiftsModel()
        {
			_cancelledShiftController = new(new DALCancelledShiftController());
            _employeeController = new(new DALEmployeeController());
            _vacationController = new(new DALVacationController());
		}
        public void OnGet()
        {
			DateDisplay = AllDisplays[0];
			ShiftDisplay = AllDisplays[1];
			StartDateDisplay = AllDisplays[2];
			EndDateDisplay = AllDisplays[3];
			VacationDisplay = AllDisplays[4];

			DateFilter = AllFilters[0];
			ShiftFilter = AllFilters[1];
			StartDateFilter = AllFilters[2];
			EndDateFilter = AllFilters[3];
			VacationFilter = AllFilters[4];

			date = DateFilter;
			shift = ShiftFilter;
			startdate = StartDateFilter;
			enddate = EndDateFilter;
			vacation = VacationFilter;

			datedisplay = DateDisplay;
			shiftdisplay = ShiftDisplay;
			startdatedisplay = StartDateDisplay;
			enddatedisplay = EndDateDisplay;
			vacationdisplay = VacationDisplay;

			_loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));

			string[] filters = new[] {date, shift, startdate, enddate, vacation};
			string[] displays = new[] {datedisplay, shiftdisplay, startdatedisplay, enddatedisplay, vacationdisplay};

			string filterShifts = _cancelledShiftController.Filter(filters, _loggedInEmployee.Id);
			string filterVacations = _vacationController.Filter(filters, _loggedInEmployee.Id);

            _cancelledShifts = _cancelledShiftController.GetAllAssignedFiltered(filterShifts, _loggedInEmployee.Id);

            _vacations = _vacationController.ReadAllByMemberFiltered(filterVacations, _loggedInEmployee.Id);

		}

		public IActionResult OnPostApplyFilters(string filter)
		{ 
			switch (filter)
			{
				case "Date Ascending":
					{
						date = filter;
						DateDisplay = "Date Descending";
						datedisplay = DateDisplay;
						DateFilter = filter;
						break;
					}
				case "Date Descending":
					{
						date = filter;
						DateDisplay = "Date Ascending";
						datedisplay = DateDisplay;
						DateFilter = filter;
						break;
					}
				case "Start Date Ascending":
					{
						startdate = filter;
						StartDateDisplay = "Start Date Descending";
						startdatedisplay = StartDateDisplay;
						EndDateDisplay = "End Date Descending";
						enddatedisplay = EndDateDisplay;
						StartDateFilter = filter;
						EndDateFilter = "End Date Ascending";
						break;
					}
				case "Start Date Descending":
					{	
						startdate = filter;
						StartDateDisplay = "Start Date Ascending";
						startdatedisplay = StartDateDisplay;
						EndDateDisplay = "End Date Descending";
						enddatedisplay = EndDateDisplay;
						StartDateFilter = filter;
						EndDateFilter = "End Date Ascending";
						break;
					}
				case "End Date Ascending":
					{
						enddate = filter;
						StartDateDisplay = "Start Date Descending";
						startdatedisplay = StartDateDisplay;
						EndDateDisplay = "End Date Descending";
						enddatedisplay = EndDateDisplay;
						StartDateFilter = "Start Date Ascending";
						EndDateFilter = filter;
						break;
					}
				case "End Date Descending":
					{
						enddate = filter;
						StartDateDisplay = "Start Date Descending";
						startdatedisplay = StartDateDisplay;
						EndDateDisplay = "End Date Ascending";
						enddatedisplay = EndDateDisplay;
						StartDateFilter = "Start Date Ascending";
						EndDateFilter = filter;
						break;
					}
				case "Viewed":
					{
						shift = filter;
						ShiftDisplay = "Viewed";
						shiftdisplay = ShiftDisplay;
						ShiftFilter = filter;
						break;
					}
				case "Sent":
					{
						shift = filter;
						ShiftDisplay = "Sent";
						shiftdisplay = ShiftDisplay;
						ShiftFilter = filter;
						break;
					}
				case "All Shifts":
					{
						shift = filter;
						ShiftDisplay = "All Shifts";
						shiftdisplay = ShiftDisplay;
						ShiftFilter = filter;
						break;
					}
				case "Pending":
					{
						vacation = filter;
						VacationDisplay = "Pending";
						vacationdisplay = VacationDisplay;
						VacationFilter = filter;
						break;
					}
				case "Approved":
					{
						vacation = filter;
						VacationDisplay = "Approved";
						vacationdisplay = VacationDisplay;
						VacationFilter = filter;
						break;
					}
				case "Rejected":
					{
						vacation = filter;
						VacationDisplay = "Rejected";
						vacationdisplay = VacationDisplay;
						VacationFilter = filter;
						break;
					}
				case "All Vacations":
					{
						vacation = filter;
						VacationDisplay = "All Vacations";
						vacationdisplay = VacationDisplay;
						VacationFilter = filter;
						break;
					}
			}

			return OnPost();
		}

		public IActionResult OnPostClearFilters(int id)
		{
			if (id == 0) 
			{
				date = AllFilters[0];
				shift = AllFilters[1];

				datedisplay = AllDisplays[0];
				shiftdisplay = AllDisplays[1];
			}
			else
			{
				startdate = AllFilters[2];
				enddate = AllFilters[3];
				vacation = AllFilters[4];

				startdatedisplay = AllDisplays[2];
				enddatedisplay = AllDisplays[3];
				vacationdisplay = AllDisplays[4];

			}

			string[] filters = new[] { date, shift, startdate, enddate, vacation };

			DateDisplay = datedisplay;
			ShiftDisplay = shiftdisplay;
			StartDateDisplay = startdatedisplay;
			EndDateDisplay = enddatedisplay;
			VacationDisplay = vacationdisplay;

			_loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));

			string filterShifts = _cancelledShiftController.Filter(filters, _loggedInEmployee.Id);
			string filterVacations = _vacationController.Filter(filters, _loggedInEmployee.Id);

			_cancelledShifts = _cancelledShiftController.GetAllAssignedFiltered(filterShifts, _loggedInEmployee.Id);

			_vacations = _vacationController.ReadAllByMemberFiltered(filterVacations, _loggedInEmployee.Id);

			return Page();
		}

        public IActionResult OnPost()
        {
			string[] filters = new[] { date, shift, startdate, enddate, vacation};

			DateDisplay = datedisplay;
			ShiftDisplay = shiftdisplay;
			StartDateDisplay = startdatedisplay;
			EndDateDisplay = enddatedisplay;
			VacationDisplay = vacationdisplay;

			_loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));

			string filterShifts = _cancelledShiftController.Filter(filters, _loggedInEmployee.Id);
			string filterVacations = _vacationController.Filter(filters, _loggedInEmployee.Id);

			_cancelledShifts = _cancelledShiftController.GetAllAssignedFiltered(filterShifts, _loggedInEmployee.Id);

			_vacations = _vacationController.ReadAllByMemberFiltered(filterVacations, _loggedInEmployee.Id);

			return Page();
		}
    }
}
