using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MediaBazaarWebsite.Pages
{
    public class Stock : PageModel
    {
        private readonly ILogger<Stock> _logger;

        public Stock(ILogger<Stock> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }
    }
}