using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;

namespace MediaBazaarWebsite.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public Employee employee { get; set; }

        private EmployeeController _employeeController = new EmployeeController();
        private DBHelper _dbHelper = new DBHelper();
        public LoginModel()
        {
            foreach (Employee employee in _dbHelper.ReadEmployees())
            {
                _employeeController.AddEmployee(employee);
            }
        }

        public IActionResult OnPost()
        {
            bool isLoggedIn = _employeeController.Login(employee.Username, employee.Password);
            if (isLoggedIn)
            {
                HttpContext.Session.SetString("username", employee.Username);

                return RedirectToPage("Index");
            }
            else
            {
                string message = "Invalid login, please try again";
                ViewData["Message"] = message;
            }
            return null;
        }
    }
}
