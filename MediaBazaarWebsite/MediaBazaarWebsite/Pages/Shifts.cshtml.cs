using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWebsite.Pages
{
    public class ShiftsModel : PageModel
    {

        public ShiftsModel _shiftsModel { get; }
        
        public ShiftsModel()
        {
            
        }

        public void OnGet()
        {
        }
        
        public ShiftsModel GetShifts()
        {
            return _shiftsModel;
        }
    }
}