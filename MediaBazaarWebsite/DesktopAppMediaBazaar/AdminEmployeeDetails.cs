using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using DataAccessLayer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DesktopAppMediaBazaar
{
	public partial class AdminEmployeeDetails : Form
	{
		DepartmentController _departmentController = new(new DALDepartments());
		EmployeeController _employeeController;
		ShiftController _shiftController;
		Employee _employee;
		LoginForm _login;

		public AdminEmployeeDetails(LoginForm login, Employee employee)
		{
			InitializeComponent();
			_login = login;
			_employee = employee;
			_employeeController = _login.EmployeeController;
			_shiftController = _login.ShiftController;

			tbxName.Text = _employee.Name;
			tbxPhone.Text = _employee.Phone;
			tbxUsername.Text = _employee.Username;
			lblResistrationDate.Text = DateOnly.FromDateTime(_employee.HireDate).ToString();
			numUpDownSalary.Value = _employee.Salary;
			
			lbxShiftsWorked.Items.Clear();
			lbxFutureShifts.Items.Clear();

			foreach (Department department in _departmentController.GetAll())
			{
				comboBoxDepartment.Items.Add(department.Name);
			}

			comboBoxDepartment.SelectedIndex = _employee.Department.Id - 1;

			if (_employee.Shifts.HasShift(ShiftType.Morning))
			{
				cklMorning.Checked = true;
			}
			if (_employee.Shifts.HasShift(ShiftType.Afternoon))
			{
				cklAfternoon.Checked = true;
			}
			if (_employee.Shifts.HasShift(ShiftType.Evening))
			{
				cklEvening.Checked = true;
			}

			foreach (Shift shift in _shiftController.GetAll())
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
			AdminEmployeesForm form = new AdminEmployeesForm(_login);
			this.Hide();
			form.ShowDialog();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			string name = tbxName.Text;
			string username = tbxUsername.Text;
			string phone = tbxPhone.Text;
			decimal salary = numUpDownSalary.Value;
			int shifts = 0;

			string departmentName = null;
			if (comboBoxDepartment.SelectedIndex != -1)
			{
				departmentName = comboBoxDepartment.SelectedItem.ToString();
			}
			Department? department = _departmentController.Get(departmentName);

			if (cklMorning.Checked == true && cklAfternoon.Checked == true && cklEvening.Checked == true)
			{
				MessageBox.Show("You cannot select more than 2 preferred shifts!");
				return;
			}
			else
			{
				if (cklMorning.Checked == false && cklAfternoon.Checked == false && cklEvening.Checked == false)
				{
					MessageBox.Show("Please select at least one preferred shift!");
					return;
				}
				else
				{
					if (cklMorning.Checked == true && cklAfternoon.Checked == true)
					{
						shifts.AddShift(ShiftType.Morning);
						shifts.AddShift(ShiftType.Afternoon);

					}
					else if (cklMorning.Checked == true && cklEvening.Checked == true)
					{
						shifts.AddShift(ShiftType.Morning);
						shifts.AddShift(ShiftType.Evening);
					}
					else if (cklAfternoon.Checked == true && cklEvening.Checked == true)
					{
						shifts.AddShift(ShiftType.Afternoon);
						shifts.AddShift(ShiftType.Evening);
					}
					else if (cklMorning.Checked == true) shifts.AddShift(ShiftType.Morning);
					else if (cklAfternoon.Checked == true) shifts.AddShift(ShiftType.Afternoon);
					else if (cklEvening.Checked == true) shifts.AddShift(ShiftType.Evening);
				}
			}

			Employee employee = new Employee(_employee.Id, username, _employee.Password, department, name, _employee.Email, phone, salary, _employee.HireDate, _employee.ProfilePicture, shifts);

			_employee = employee;

			_employeeController.UpdateEmployee(_employee);

			AdminEmployeesForm form = new AdminEmployeesForm(_login);
			this.Hide();
			form.ShowDialog();
		}

		private void AdminEmployeeDetails_FormClosing(object sender, FormClosingEventArgs e)
		{
			_login.Close();
		}
	}
}
