using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWebsite.Pages
{
    public class Logout : PageModel
    {
		public IActionResult OnGet()
		{
			HttpContext.Session.Clear();
			return new RedirectToPageResult("Login");
		}
	}
}
