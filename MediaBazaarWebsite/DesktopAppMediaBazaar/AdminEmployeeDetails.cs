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
        ShiftController _shiftController;

        public AdminEmployeeDetails(EmployeeController employeeController, Employee employee, DBHelper dbhelper)
        {
            InitializeComponent();
            _employeeController = employeeController;
            _employee = employee;
            _dbHelper = dbhelper;

            tbxName.Text = _employee.Name;
            tbxEmail.Text = _employee.Email;
            tbxUsername.Text = _employee.Username;
            lblResistrationDate.Text = _employee.HireDate.ToString();
            numUpDownSalary.Value = _employee.Salary;

            if (_employee.AvailableShift1 == ShiftType.Morning || _employee.AvailableShift2 == ShiftType.Morning)
            {
                cklMorning.Checked = true;
            }
            if (_employee.AvailableShift1 == ShiftType.Afternoon || _employee.AvailableShift2 == ShiftType.Afternoon)
            {
                cklAfternoon.Checked = true;
            }
            if (_employee.AvailableShift1 == ShiftType.Evening || _employee.AvailableShift2 == ShiftType.Evening)
            {
                cklEvening.Checked = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = tbxName.Text;
            string username = tbxUsername.Text;
            string email = tbxEmail.Text;
            decimal salary = numUpDownSalary.Value;

            _employee.ChangeDetails(name, username, email, salary);

            if (cklMorning.Checked == true && cklAfternoon.Checked == true && cklEvening.Checked == true)
            {
                MessageBox.Show("You cannot select more than 2 preferred shifts!");
                return;
            }
            else
            {
                if (cklMorning.Checked == true && cklAfternoon.Checked == true)
                    _employee.SetAvailableShifts(ShiftType.Morning, ShiftType.Afternoon);

                if (cklMorning.Checked == true && cklEvening.Checked == true)
                    _employee.SetAvailableShifts(ShiftType.Morning, ShiftType.Evening);

                if (cklEvening.Checked == true && cklAfternoon.Checked == true)
                    _employee.SetAvailableShifts(ShiftType.Afternoon, ShiftType.Evening);
            }

            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }
    }
}
