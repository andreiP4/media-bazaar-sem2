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
        public EmployeeController()
        {
            _employees = new List<Employee>();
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
        public bool 
    }
}
