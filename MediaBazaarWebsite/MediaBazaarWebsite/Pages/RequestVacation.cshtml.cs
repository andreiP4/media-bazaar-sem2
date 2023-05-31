using ClassLibrary.Classes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWebsite.Pages
{
    public class RequestVacationModel : PageModel
    {
        public Vacation Vacation { get; set; }

        [BindProperty]
        public DateOnly StartDate { get; set; }
        [BindProperty]
        public DateOnly EndDate { get; set; }
        [BindProperty]
        public string Reason { get; set; }

        public void OnGet()
        {
        }
    }
}
