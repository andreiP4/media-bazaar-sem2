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
        public Employee Employee { get; set; }

        private EmployeeController _employeeController = new EmployeeController();
        private DBHelper _dbHelper = new DBHelper();
        public LoginModel()
        {
			foreach (Employee employee in _dbHelper.ReadEmployees())
            {
                _employeeController.AddEmployee(employee);
            }
            
            //_employeeController.AddEmployee(new Employee("test1", "123", "Ida", "ida@gmail.com", "032193912", 3000));
            //_employeeController.AddEmployee(new Employee("test2", "123", "Cata", "cata@yahoo.com", "0312931321", 3000));
            //_employeeController.AddEmployee(new Employee("test3", "123", "Andrei", "andr@gmail.com", "03128931231", 3000));
            //_employeeController.AddEmployee(new Employee("test4", "123", "Leon", "leon@outlook.com", "03812738132", 3000));
        }

        public IActionResult OnPost()
        {
            bool isLoggedIn = _employeeController.Login(Employee.Username, Employee.Password);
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
