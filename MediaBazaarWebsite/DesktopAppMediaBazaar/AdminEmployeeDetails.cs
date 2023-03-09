using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopAppMediaBazaar
{
    public partial class AdminEmployeeDetails : Form
    {
        EmployeeController _employeeController;
        Employee _employee;
        public AdminEmployeeDetails(EmployeeController employeeController, Employee employee)
        {
            InitializeComponent();
            _employeeController = employeeController;
            _employee = employee;

            tbxName.Text = employee.Name;
            tbxEmail.Text = employee.Email;
            tbxUsername.Text = employee.Username;
            lblResistrationDate.Text = employee.RegistrationDate.ToString();
            numUpDownSalary.Value = employee.Salary;
            // Add here more
        }
    }
}
