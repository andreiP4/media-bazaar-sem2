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
        VacationController _vacationController;
        [BindProperty]
        public CancelledShift[] _cancelledShifts { get; set; }

        [BindProperty]
        public Vacation[] _vacations { get; set; }

        [BindProperty]
        public string DateQuery { get; set; }

        [BindProperty]
        public string StartDateQuery { get; set; }

        [BindProperty]
        public string EndDateQuery { get; set; }

        [BindProperty]
        public string ShiftStatus { get; set; }

        [BindProperty]
        public string VacationStatus { get; set; }

		[BindProperty]
		public string FiltersShifts { get; set; }

		[BindProperty]
		public string FiltersVacations { get; set; }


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
			_loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));

            _cancelledShifts = _cancelledShiftController.GetAllAssigned(_loggedInEmployee);

            _vacations = _vacationController.ReadAllByMember(_loggedInEmployee.Id);

			FiltersShifts = "(Date Ascending - All Shifts)";
			FiltersVacations = "(Start Date Ascending - All Vacations)";

            DateQuery = "Date Descending";
            StartDateQuery = "Start Date Descending";
            EndDateQuery = "End Date Descending";
            ShiftStatus = "All Shifts";
            VacationStatus = "All Vacations";

		}

        public IActionResult OnPost(string filter)
        {
			_loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));

			_cancelledShifts = _cancelledShiftController.GetAllAssigned(_loggedInEmployee);

			_vacations = _vacationController.ReadAllByMember(_loggedInEmployee.Id);

            switch (filter)
            {
                case "Date Ascending":
                    {
						_cancelledShifts = _cancelledShiftController.Filter(_cancelledShifts, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
                    }
				case "Date Descending":
					{
						_cancelledShifts = _cancelledShiftController.Filter(_cancelledShifts, filter);

						FiltersShifts = "(Date Descending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - All Vacations)";

						DateQuery = "Date Ascending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "Start Date Ascending":
                    {
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
                    }
				case "Start Date Descending":
					{
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Descending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Ascending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "End Date Ascending":
					{
						_vacations = _vacationController.ReadAllEndDate(_loggedInEmployee.Id);
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(End Date Ascending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "End Date Descending":
					{
						_vacations = _vacationController.ReadAllEndDate(_loggedInEmployee.Id);
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(End Date Descending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Ascending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "Viewed":
					{
						_cancelledShifts = _cancelledShiftController.Filter(_cancelledShifts, filter);

						FiltersShifts = "(Date Ascending - Viewed Shifts)";
						FiltersVacations = "(Start Date Ascending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "Sent":
					{
						_cancelledShifts = _cancelledShiftController.Filter(_cancelledShifts, filter);

						FiltersShifts = "(Date Ascending - Sent Shifts)";
						FiltersVacations = "(Start Date Ascending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "All Shifts":
					{
						_cancelledShifts = _cancelledShiftController.Filter(_cancelledShifts, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "Approved":
					{
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - Approved Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "Pending":
					{
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - Pending Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "Rejected":
					{
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - Rejected Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
				case "All Vacations":
					{
						_vacations = _vacationController.Filter(_vacations, filter);

						FiltersShifts = "(Date Ascending - All Shifts)";
						FiltersVacations = "(Start Date Ascending - All Vacations)";

						DateQuery = "Date Descending";
						StartDateQuery = "Start Date Descending";
						EndDateQuery = "End Date Descending";
						ShiftStatus = "All Shifts";
						VacationStatus = "All Vacations";
						break;
					}
			}
			return Page();
		}
    }
}
