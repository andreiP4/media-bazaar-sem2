using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace MediaBazaarWebsite.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public User UserModel { get; set; }

        // Define a list of users
        private readonly List<User> _users = new List<User>
        {
            new User { Username = "test1", Password = "123" },
            new User { Username = "test2", Password = "456" },
            new User { Username = "test3", Password = "789" },
            new User { Username = "test4", Password = "qwerty"},
            new User { Username = "test5", Password = "password"}
        };

        public IActionResult OnPost()
        {
            // Check if the email and password match any of the users in the list
            foreach (var user in _users)
            {
                if (user.Username == UserModel.Username && user.Password == UserModel.Password)
                {
                    // If a matching user is found, set a cookie indicating that the user is logged in
                    Response.Cookies.Append("LoggedIn", "true");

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
