using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesktopAppMediaBazaar
{
	internal class EmployeeController
	{
		private List<Employee> _employees;

		public void ResetPassword(string newPassword, Employee employee)
		{
			employee.Password = newPassword;
		}
	}
}
