using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using DataAccessLayer;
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
	public partial class ChooseEmployeeByAvailability : Form
	{
		EmployeeController _employeeController = new(new DALEmployeeController());
		CancelledShiftController _cancelledShiftController = new(new DALCancelledShiftController());
		ShiftController _shiftController = new(new DALShiftController());
		Employee[] _employees;
		Employee _loggedInEmployee;
		List<Employee> _temporaryEmployess = new();
		CancelledShift _cancelledShift;

		public ChooseEmployeeByAvailability(Employee loggedInEmployee, CancelledShift cancelledShift)
		{
			InitializeComponent();
			_loggedInEmployee = loggedInEmployee;
			_cancelledShift = cancelledShift;
			_employees = _employeeController.GetAvailableEmployees(_cancelledShift.Shift.Date, _cancelledShift.Shift.Type);

			foreach (Employee employee in _employees)
			{
				lbxEmployees.Items.Add(employee);
				_temporaryEmployess.Add(employee);
			}
		}

		private void txbSearch_TextChanged(object sender, EventArgs e)
		{
			lbxEmployees.Items.Clear();
			_temporaryEmployess.Clear();

			foreach (var employee in _employees)
			{
				if (employee.Name.Contains(txbSearch.Text))
				{
					lbxEmployees.Items.Add(employee);
					_temporaryEmployess.Add(employee);
				}
			}
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			if (lbxEmployees.SelectedIndex == -1)
			{
				MessageBox.Show("The employee was not selected");
				return;
			}
			Employee employee = _temporaryEmployess[lbxEmployees.SelectedIndex];
			Shift shift = _shiftController.GetById(_cancelledShift.Shift.Id);

			shift.IsCancelled = false;
			shift.Employee = employee; 

			_cancelledShift.NewEmployee = employee;
			_cancelledShift.IsViewed = true;

			if (_shiftController.Update(shift) && _cancelledShiftController.Update(_cancelledShift))
				MessageBox.Show("The employee has been assigned successfully! Please refresh the Form to see it.");
			else
				MessageBox.Show("The error has occured while assigning a new employee!");

			//AdminCancelledShiftsForm form = new AdminCancelledShiftsForm(_loggedInEmployee);
			this.Hide();
			//form.ShowDialog();
			this.Close();
		}
	}
}
