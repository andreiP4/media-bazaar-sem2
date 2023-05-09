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
        public EmployeeController EmployeeController { get; private set; } = new(new DALEmployeeController());
        public ShiftController ShiftController { get; private set; } = new(new DALShiftController());
		Employee _loggedInEmployee;
        public AdminAddingShiftForm(Employee loggedInEmployee)
		{
			InitializeComponent();
			_loggedInEmployee = loggedInEmployee;

			foreach (var emp in EmployeeController.GetAll())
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
			int _shiftType = 0;
			DateTime _date;

			if (_indexEmployee != -1)
			{
				_selectedEmployee = EmployeeController.GetAll()[_indexEmployee];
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
				_shiftType.AddShift(ShiftType.Morning);
			}
			else if (clbShiftTypes.GetItemCheckState(1) == CheckState.Checked)
			{
				_shiftType.AddShift(ShiftType.Afternoon);
			}
			else if (clbShiftTypes.GetItemCheckState(2) == CheckState.Checked)
			{
				_shiftType.AddShift(ShiftType.Evening);
			}

			if (clbShiftTypes.CheckedItems.Count > 1)
			{
				MessageBox.Show("It is not possible to select more than one type for the shift!");
				return;
			}

			if (clbShiftTypes.CheckedItems.Count == 0)
			{
				MessageBox.Show("Invalid shift type. You have to select one of the shift types to create a shift.");
				return;
			}

			Shift _newShift = new Shift(_selectedEmployee, _date, _shiftType);
			if (ShiftController.AddShift(_newShift))
				MessageBox.Show("The shift has been created successfully!");
			else
				MessageBox.Show("Error creating shift");

			AdminShiftsForm form = new AdminShiftsForm(_loggedInEmployee);
			this.Hide();
			form.ShowDialog();

		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			AdminShiftsForm form = new AdminShiftsForm(_loggedInEmployee);
			this.Hide();
			form.ShowDialog();
		}

		private void AdminAddingShiftForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}
	}
}
