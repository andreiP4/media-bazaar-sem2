using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
	internal class Employee
	{
		private int _id;
		private string _username;
		private string _password;
		private string _email;
		private string _name;
		private List<ShiftType> _availableShifts;
		private string _profilePicture;
		private decimal _salary;
		private DateTime _registrationDate;

		public Employee(int id, string username, string password, string email, string name, List<ShiftType> availableShifts, string profilePicture, decimal salary)
		{
			_id = id;
			_username = username;
			_password = password;
			_email = email;
			_name = name;
			_availableShifts = availableShifts;
			_profilePicture = profilePicture;
			_salary = salary;
			_registrationDate = DateTime.Today;
		}

		public string Password
		{
			get;
			set;
		}

	}
}
