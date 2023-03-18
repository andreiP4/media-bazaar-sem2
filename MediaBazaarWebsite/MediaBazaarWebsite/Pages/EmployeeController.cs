using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaBazaarWebsite.Pages
{
    public class EmployeeController
    {
        public List<Employee> _employees;
        private Employee _loggedInEmployee;
        public EmployeeController()
        {
            _employees = new List<Employee>();
        }

        public Employee LoggedInEmployee { get; set; }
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
