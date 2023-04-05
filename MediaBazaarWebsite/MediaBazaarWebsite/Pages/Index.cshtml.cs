using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;

namespace MediaBazaarWebsite.Pages
{
    public class HomeModel : PageModel
    {
        public Employee _loggedInEmployee;
        private EmployeeController _employeeController = new EmployeeController();
        private DBHelper _dbHelper = new DBHelper();
        public bool _loggedIn = false;
        public HomeModel()
        {
            foreach (Employee employee in _dbHelper.ReadEmployees())
            {
                _employeeController.AddEmployee(employee);
            }
        }
        public void OnGet()
        {
            if (HttpContext.Session.GetString("username") != null)
            {
                _loggedInEmployee = _employeeController.Get(HttpContext.Session.GetString("username"));
                _loggedIn = true;
            }
        }
    }
}
