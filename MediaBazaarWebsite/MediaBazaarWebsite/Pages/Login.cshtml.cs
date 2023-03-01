using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace MediaBazaarWebsite.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; }
        [BindProperty]
        public string Password { get; set; }
        public string ErrorMessage { get; set; }

        public void OnGet()
        {
            // do nothing on page load
        }

        public IActionResult OnPost()
        {
            // validate Email and password
            if (Email == "test@yes.com" && Password == "password")
            {
                // set authentication cookie and redirect to home page
                return RedirectToPage("/Index");
            }
            else
            {
                return Page();                
            }
        }
    }
}
