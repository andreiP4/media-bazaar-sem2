using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace MediaBazaarWebsite.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public Employee employee { get; set; }

        private EmployeeController _employeeController = new EmployeeController();

        public void OnGet()
        {
            _employeeController.AddEmployee(new Employee("test1", "123", "Ida"));
            _employeeController.AddEmployee(new Employee("test2", "123", "Cata"));
            _employeeController.AddEmployee(new Employee("test3", "123", "Andrei"));
            _employeeController.AddEmployee(new Employee("test4", "123", "Leon"));
        }

        public IActionResult OnPost()
        {
            foreach (var emp in _employeeController.GetAll())
            {
                if (emp.Username == employee.Username && emp.Password == employee.Password)
                {
                    //// If a matching user is found, set a cookie indicating that the user is logged in
                    //Response.Cookies.Append("LoggedIn", "true");

                    // Redirect to the home page
                    return RedirectToPage("/Index");
                }
            }

            // If no matching user is found, show an error message
            ModelState.AddModelError("", "Invalid username or password");
            return Page();
        }
    }
}
