using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
    public class Employee
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public DateTime RegistrationDate { get; set; }
        public List<ShiftType> AvailableTime { get; set; }
        public string ProfilePicture { get; set; }

        public Employee(int id, string username, string password, string name)
        {
            Id = id;
            Username = username;
            Password = password;
            Name = name;
            RegistrationDate = DateTime.Now.Date; // this gives a date AND the time because that's how DateTime works. If we need only date than we can store RegistrationDate as a string
            AvailableTime = new List<ShiftType>();
        }
        public Employee()
        {
            AvailableTime = new List<ShiftType>();
            RegistrationDate = DateTime.Today.Date;// this gives a date AND the time because that's how DateTime works. If we need only date than we can store RegistrationDate as a string
        }
        public void AddAvailableTime(ShiftType shiftType)
        {
            AvailableTime.Add(shiftType);
        }
        public string ToString()
        {
            return $"{Id}: {Name} ({Username}) - {Email}";
        }
    }
}
