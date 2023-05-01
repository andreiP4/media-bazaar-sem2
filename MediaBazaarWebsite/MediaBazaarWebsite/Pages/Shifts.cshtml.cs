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
        public Shift[] _assignedShifts;
        public Dictionary<DateOnly, Dictionary<ShiftType, bool>> Shift { get; set; } = new Dictionary<DateOnly, Dictionary<ShiftType, bool>>();

        public Shifts(ILogger<Shifts> logger, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public IActionResult OnGet(User user)
        {
            if (HttpContext.Session.GetString("username") != null)
            {
                _loggedInEmployee = employeeController.Get(HttpContext.Session.GetString("username"));
            }

            var now = DateTime.Now;
            var startOfWeek = now.AddDays(-(int)now.DayOfWeek + 1);
            for (int i = 0; i < 7; i++)
            {
                var date = startOfWeek.AddDays(i);
                Shift[DateOnly.FromDateTime(date)] = new Dictionary<ShiftType, bool>();
                foreach (ShiftType type in Enum.GetValues(typeof(ShiftType)))
                {
                    Shift[DateOnly.FromDateTime(date)][type] = false;
                }
                for (int j = 0; j < 3; j++)
                {
                    var type = (ShiftType)j;
                    var shifts = shiftController.GetAllAssigned(DateOnly.FromDateTime(date), (int)type, _loggedInEmployee);
                    bool isWorking = shifts.Length > 0;

                    if (isWorking)
                    {
                        Shift[DateOnly.FromDateTime(date)][type] = false;
                    }
                    else
                    {
                        Shift[DateOnly.FromDateTime(date)][type] = true;
                    }
                }
            }
            return Page();
        }
    }
}