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
        DBHelper _dbHelper;
        public AdminEmployeeDetails(EmployeeController employeeController, Employee employee)
        {
            InitializeComponent();
            _employeeController = employeeController;
            _employee = employee;

            tbxName.Text = _employee.Name;
            tbxEmail.Text = _employee.Email;
            tbxUsername.Text = _employee.Username;
            lblResistrationDate.Text = _employee.RegistrationDate.ToString();
            numUpDownSalary.Value = _employee.Salary;
            
            if (_employee.AvailableTime.Contains(ShiftType.Morning))
                cklMorning.Checked = true;
            if (_employee.AvailableTime.Contains(ShiftType.Afternoon))
                cklAfternoon.Checked = true;
            if (_employee.AvailableTime.Contains(ShiftType.Evening))
                cklEvening.Checked = true;
		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _dbHelper);
            this.Hide();
            form.ShowDialog();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
            _employee.Name = tbxName.Text;
            _employee.Username = tbxUsername.Text;
            _employee.Email = tbxEmail.Text;
            _employee.Salary = numUpDownSalary.Value;

            if (cklMorning.Checked == true && cklAfternoon.Checked == true && cklEvening.Checked == true)
            {
                MessageBox.Show("You cannot select more than 2 preferred shifts!");
                return;
            }
            else
            {
                _employee.AvailableTime.Clear();
                if (cklMorning.Checked == true)
                    _employee.AvailableTime.Add(ShiftType.Morning);
                if (cklAfternoon.Checked == true)
                    _employee.AvailableTime.Add(ShiftType.Afternoon);
                if (cklEvening.Checked == true)
                    _employee.AvailableTime.Add(ShiftType.Evening);
            }

            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _dbHelper);
			this.Hide();
			form.ShowDialog();
		}
	}
}
