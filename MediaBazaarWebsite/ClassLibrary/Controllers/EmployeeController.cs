using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.Classes;

namespace ClassLibrary.Controllers
{
    public class EmployeeController
    {
        public List<Employee> _employees;

        public Employee? LoggedInEmployee { get; private set; }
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

        public Employee Get(string username)
        {
            foreach (Employee employee in GetAll())
            {
                if (employee.Username == username) return employee;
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

    }
}
