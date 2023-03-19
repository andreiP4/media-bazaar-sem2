using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using ClassLibrary;

namespace MediaBazaarWebsite.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public Employee employee { get; set; }

        private EmployeeController _employeeController = new EmployeeController();
        //private DBHelper _dbHelper = new DBHelper();
        public LoginModel()
        {
			//foreach (Employee employee in _dbHelper.ReadEmployees())
   //         {
   //             _employeeController.AddEmployee(employee);
   //         }

            _employeeController.AddEmployee(new Employee("test1", "123", "Ida"));
            _employeeController.AddEmployee(new Employee("test2", "123", "Cata"));
            _employeeController.AddEmployee(new Employee("test3", "123", "Andrei"));
            _employeeController.AddEmployee(new Employee("test4", "123", "Leon"));
        }

        public IActionResult OnPost()
        {
            bool isLoggedIn = _employeeController.Login(employee.Username, employee.Password);
            if (isLoggedIn)
            {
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
