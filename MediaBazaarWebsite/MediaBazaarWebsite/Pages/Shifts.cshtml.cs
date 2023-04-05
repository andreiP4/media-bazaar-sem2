using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;

namespace MediaBazaarWebsite.Pages
{
    public class Shifts : PageModel
    {
        public Employee _loggedInEmployee;
        private EmployeeController _employeeController = new EmployeeController();
        private ShiftController _shiftController = new ShiftController();
        public Shift[] _assignedShifts;
        private DBHelper _dbHelper = new DBHelper();
        public Shifts()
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
            }
            _assignedShifts = _shiftController.GetAll(_loggedInEmployee);


        }
    }
}
