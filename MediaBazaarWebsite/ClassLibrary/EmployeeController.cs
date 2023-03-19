using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class EmployeeController
    {
        public List<Employee> _employees;

		public Employee ?LoggedInEmployee { get; private set; }
		public EmployeeController()
        {
            _employees = new List<Employee>();
        }
        public void ClearEmployees()
        {
            _employees.Clear();
        }
        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }
        public void RemoveEmployee(Employee employee)
        {
            _employees.Remove(employee);
        }
        public Employee[] GetAll()
        {
            return _employees.ToArray();
        }

        public Employee Get(int id) 
        {
            foreach (Employee employee in GetAll())
            {
                if (employee.Id == id) return employee;
            }
            return null;
        }

		public bool Login(string username, string password)
		{
			foreach (var emp in _employees)
			{
				if (emp.Username == username && emp.Password == password)
				{
					LoggedInEmployee = emp;
					return true;
				}
			}
			return false;
		}

        public bool Login(Employee employee)
        {
            foreach (Employee emp in _employees)
            {
                if (emp.Username == employee.Username && emp.Password == employee.Password)
                {
                    LoggedInEmployee = employee;
                    return true;
                }
            }
            return false;
        }

	}
}
