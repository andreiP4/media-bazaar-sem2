using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassLibrary;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using ClassLibrary.Interfaces;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;

namespace MediaBazaarWebsite.Pages
{
    public class Shifts : PageModel
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<Shifts> _logger;
        public Employee _loggedInEmployee;
        private readonly EmployeeController employeeController = new EmployeeController(new DALEmployeeController());
        private readonly ShiftController shiftController = new ShiftController(new DALShiftController());
        public bool[][] Shift { get; set; } = new bool[7][];
        public List<string> WeekDays { get; set; } = new List<string> { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        public DateTime CurrentDate { get; set; } = DateTime.Today;
        public Shifts(ILogger<Shifts> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            int numShiftTypes = Enum.GetValues(typeof(ShiftType)).Length - 1;
            for (int i = 0; i < 7; i++)
            {
                Shift[i] = new bool[numShiftTypes];
            }
        }

        public IActionResult OnGet(User user)
        {
            if (HttpContext.Session.GetString("username") != null)
            {
                _loggedInEmployee = employeeController.Get(HttpContext.Session.GetString("username"));
            }

            var now = DateTime.Now;
            var startOfWeek = now.AddDays(-(int)now.DayOfWeek + 1);
            int numShiftTypes = Enum.GetValues(typeof(ShiftType)).Length - 1;
            for (int i = 0; i < 7; i++)
            {
                Shift[i] = new bool[numShiftTypes];
                for (int j = 0; j < numShiftTypes; j++)
                {
                    var type = (ShiftType)(j + 1);
                    var shifts = shiftController.GetAllAssigned(_loggedInEmployee);
                    bool isWorking = shifts.Length > 0;

                    if (isWorking)
                    {
                        Shift[i][j] = true;
                    }
                    else
                    {
                        Shift[i][j] = false;
                    }
                }
            }
            return Page();
        }
    }
}