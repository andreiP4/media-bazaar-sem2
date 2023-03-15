using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
    public class Employee
    {
        public int Id { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public string Name { get; private set; }
        public string ?Email { get; private set; }
        public string ?Phone { get; private set; }
        public decimal Salary { get; private set; }
        public DateOnly HireDate { get; private set; }
        //public List<ShiftType> AvailableTime { get; set; }
        public ShiftType ?AvailableShift1 { get; private set; }
        public ShiftType ?AvailableShift2 { get; private set; }
        public string ProfilePicture { get; private set; }

        public Employee(int id, string username, string password, string name, decimal salary, ShiftType availableShift1, ShiftType availableShift2)
        {
            Id = id;
            Username = username;
            Password = password;
            Name = name;
            Email = null;
            Phone = null;
            Salary = salary;
            HireDate = DateOnly.FromDateTime(DateTime.Now);
            AvailableShift1 = availableShift1;
            AvailableShift2 = availableShift2;
            ProfilePicture = "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg";


			//AvailableTime = new List<ShiftType>();
		}
        public void AddAvailableTime(ShiftType shiftType)
        {

            //AvailableTime.Add(shiftType);
        }
        public override string ToString()
        {
            if (Email != string.Empty)
                return $"{Id}: {Name} ({Username}) - {Email}";
			return $"{Id}: {Name} ({Username})";
		}
    }
}
