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

namespace DesktopAppMediaBazaar
{
    public partial class AdminAddingShiftForm : Form
	{
		EmployeeController _employeeController;
		ShiftController _shiftController;
		DBHelper _dbHelper;
		LoginForm _login;
		public AdminAddingShiftForm(LoginForm login, DBHelper dbHelper)
		{
			InitializeComponent();
			_login = login;
			_employeeController = _login.EmployeeController;
			_shiftController = _login.ShiftController;
			_dbHelper = dbHelper;

			foreach (var emp in _employeeController.GetAll())
			{
				cmbEmployees.Items.Add(emp);
			}

			dateTimePicker.Format = DateTimePickerFormat.Short;
			dateTimePicker.Value = DateTime.Today;
		}
		private void btnAdd_Click(object sender, EventArgs e)
		{
			int _indexEmployee = cmbEmployees.SelectedIndex;
			Employee _selectedEmployee;
			ShiftType _shiftType;
			DateTime _date;

			if (_indexEmployee != -1)
			{
				_selectedEmployee = _employeeController.GetAll()[_indexEmployee];
			}
			else
			{
				MessageBox.Show("Invalid employee. You have to select one of the employees to create a shift");
				return;
			}

			if (dateTimePicker.Value <= DateTime.Today)
			{
				MessageBox.Show("The datetime is invalid. You cannot select a shift for the past or today.");
				return;
			}
			else
			{
				_date = dateTimePicker.Value;
			}

			if (clbShiftTypes.GetItemCheckState(0) == CheckState.Checked)
			{
				_shiftType = ShiftType.Morning;

				Shift _newShift = new Shift(_selectedEmployee, _date, _shiftType);
				_shiftController.AddShift(_newShift);
				if (_dbHelper.CreateShift(_newShift))
					MessageBox.Show("The shift has been created successfully!");
				else
					MessageBox.Show("Error creating shift");

				AdminShiftsForm form = new AdminShiftsForm(_login, _dbHelper);
				this.Hide();
				form.ShowDialog();
			}
			if (clbShiftTypes.GetItemCheckState(1) == CheckState.Checked)
			{
				_shiftType = ShiftType.Afternoon;

				Shift _newShift = new Shift(_selectedEmployee, _date, _shiftType);
				_shiftController.AddShift(_newShift);
				if (_dbHelper.CreateShift(_newShift))
					MessageBox.Show("The shift has been created successfully!");
				else
					MessageBox.Show("Error creating shift");

				AdminShiftsForm form = new AdminShiftsForm(_login, _dbHelper);
				this.Hide();
				form.ShowDialog();
			}
			if (clbShiftTypes.GetItemCheckState(2) == CheckState.Checked)
			{
				_shiftType = ShiftType.Evening;

				Shift _newShift = new Shift(_selectedEmployee, _date, _shiftType);
				_shiftController.AddShift(_newShift);
				if (_dbHelper.CreateShift(_newShift))
					MessageBox.Show("The shift has been created successfully!");
				else
					MessageBox.Show("Error creating shift");

				AdminShiftsForm form = new AdminShiftsForm(_login, _dbHelper);
				this.Hide();
				form.ShowDialog();
			}
			if (clbShiftTypes.CheckedItems.Count == 2 || clbShiftTypes.CheckedItems.Count == 3)
			{
				MessageBox.Show("It is not possible to select more than one type for the shift!");
				return;
			}
			if (clbShiftTypes.CheckedItems.Count == 0)
			{
				MessageBox.Show("Invalid shift type. You have to select one of the shift types to create a shift.");
				return;
			}

		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			AdminShiftsForm form = new AdminShiftsForm(_login, _dbHelper);
			this.Hide();
			form.ShowDialog();
		}

		private void AdminAddingShiftForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			_login.Close();
		}
	}
}
