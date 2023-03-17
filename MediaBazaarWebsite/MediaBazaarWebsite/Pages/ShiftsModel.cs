using Microsoft.AspNetCore.Mvc;

namespace MediaBazaarWebsite
{
    public class ShiftsModel
    {
        [BindProperty]   
        public List<Shift> ShiftsList { get; set; }
        
        public ShiftsModel()
        {
            ShiftsList = new List<Shift>()
            {
                new Shift { Date = new DateTime(2023, 3, 20), ShiftType = "Morning", EmployeeName = "Cata" },
                new Shift { Date = new DateTime(2023, 3, 20), ShiftType = "Afternoon", EmployeeName = "Ida" },
                new Shift { Date = new DateTime(2023, 3, 21), ShiftType = "Evening", EmployeeName = "Andrei" },
                new Shift { Date = new DateTime(2023, 3, 22), ShiftType = "Morning", EmployeeName = "Cata" },
                new Shift { Date = new DateTime(2023, 3, 23), ShiftType = "Afternoon", EmployeeName = "Cata" },
                new Shift { Date = new DateTime(2023, 3, 23), ShiftType = "Evening", EmployeeName = "Ida" },
                new Shift { Date = new DateTime(2023, 3, 24), ShiftType = "Morning", EmployeeName = "Leon" },
            };
        }
    }

    public class Shift
    {
        [BindProperty]
        public DateTime Date { get; set; }
        [BindProperty]
        public string ShiftType { get; set; }
        [BindProperty]
        public string EmployeeName { get; set; }
    }
}
    

