using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary;

namespace DesktopAppMediaBazaar
{
    public partial class AdminEmployeeDetails : Form
    {
        EmployeeController _employeeController;
        Employee _employee;
        DBHelper _dbHelper;
        LoginForm _login;

        public AdminEmployeeDetails(LoginForm login, Employee employee, DBHelper dbhelper)
        {
            InitializeComponent();
            _login = login;
            _employee = employee;
            _dbHelper = dbhelper;
            _employeeController = _login.EmployeeController;

            tbxName.Text = _employee.Name;
            tbxPhone.Text = _employee.Phone;
            tbxUsername.Text = _employee.Username;
            lblResistrationDate.Text = DateOnly.FromDateTime(_employee.HireDate).ToString();
            numUpDownSalary.Value = _employee.Salary;
            lbxShiftsWorked.Items.Clear();
            lbxFutureShifts.Items.Clear();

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

            foreach(Shift shift in _dbHelper.ReadShifts(_employeeController))
            {
                if (shift.Date <= DateTime.Now)
                {
                    lbxShiftsWorked.Items.Add(shift);
                }
                else
                {
                    lbxFutureShifts.Items.Add(shift);
                }
            }



        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_login, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = tbxName.Text;
            string username = tbxUsername.Text;
            string phone = tbxPhone.Text;
            decimal salary = numUpDownSalary.Value;

            _employee.ChangeDetails(name, username, phone, salary);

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

            _dbHelper.UpdateEmployee(_employee);

            AdminEmployeesForm form = new AdminEmployeesForm(_login, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

		private void AdminEmployeeDetails_FormClosing(object sender, FormClosingEventArgs e)
		{
            _login.Close();
 		}
	}
}
