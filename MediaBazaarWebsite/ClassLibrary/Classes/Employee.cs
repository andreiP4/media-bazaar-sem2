using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Classes
{
    public class Employee
    {
        public int Id { get; private set; }
        [Required]
        public string Username { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string Name { get; set; }
        public string? Email { get; private set; }
        public string? Phone { get; private set; }
        public decimal Salary { get; private set; }
        public DateTime HireDate { get; private set; }
        public ShiftType? AvailableShift1 { get; private set; }
        public ShiftType? AvailableShift2 { get; private set; }
        public string ProfilePicture { get; private set; }
        public Department Department { get; set; }

        public Employee()
        {

        }


        public Employee(string username, string password, string name)
        {
            Username = username;
            Password = password;
            Name = name;
            HireDate = DateTime.Now;
        }

        public Employee(string username, string password, string name, string email, string phone, decimal salary)
        {
            Username = username;
            Password = password;
            Name = name;
            Email = email;
            Phone = phone;
            Salary = salary;
            HireDate = DateTime.Now;
            ProfilePicture = "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg";
        }

        public Employee(int id, string username, string password, string name, string email, string phone, decimal salary, ShiftType availableShift1, ShiftType availableShift2, DateTime hireDate)
        {
            Id = id;
            Username = username;
            Password = password;
            Name = name;
            Email = email;
            Phone = phone;
            Salary = salary;
            AvailableShift1 = availableShift1;
            AvailableShift2 = availableShift2;
            HireDate = hireDate;
            ProfilePicture = "https://upload.wikimedia.org/wikipedia/commons/2/2c/Default_pfp.svg";
        }

        public void ChangeDetails(string name, string username, string phone, decimal salary)
        {
            Name = name;
            Username = username;
            Phone = phone;
            Salary = salary;
        }

        public void SetAvailableShifts(ShiftType shiftType1, ShiftType shiftType2)
        {
            AvailableShift1 = shiftType1;
            AvailableShift2 = shiftType2;
        }

        public void SetShift(ShiftType shiftType)
        {
            AvailableShift1 = shiftType;
        }

        public override string ToString()
        {
            if (Email != string.Empty)
                return $"{Id}: {Name} ({Username}) - {Email}";
            return $"{Id}: {Name} ({Username})";
        }
    }
}
