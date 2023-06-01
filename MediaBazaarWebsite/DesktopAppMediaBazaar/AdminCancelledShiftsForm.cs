using ClassLibrary.Classes;
using ClassLibrary.Controllers;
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
	public partial class AdminCancelledShiftsForm : Form
	{
		CancelledShiftController _cancelledShiftController = new(new DALCancelledShiftController());
		Employee _loggedInEmployee;
		Employee _selectedEmployee;
		public AdminCancelledShiftsForm(Employee loggedInEmployee)
		{
			InitializeComponent();
			_loggedInEmployee = loggedInEmployee;


			foreach (var shift in _cancelledShiftController.GetAll())
				lbxCancelledShifts.Items.Add(shift.GetShortToString());
		}

		private void btnCancelledShifts_Click(object sender, EventArgs e)
		{
			
		}

		private void btnEmployees_Click(object sender, EventArgs e)
		{
			AdminEmployeesForm form = new AdminEmployeesForm(_loggedInEmployee);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void btnShifts_Click(object sender, EventArgs e)
		{
			AdminShiftsForm form = new AdminShiftsForm(_loggedInEmployee);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void btnDepartments_Click(object sender, EventArgs e)
		{
			AdminDepartmentsForm form = new AdminDepartmentsForm(_loggedInEmployee);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void btnCancelledShiftDetails_Click(object sender, EventArgs e)
		{
			//int index = lbxCancelledShifts.SelectedIndex;
			//if (index == -1)
			//{
			//	MessageBox.Show("No shift was selected.");
			//	return;
			//}
			//MessageBox.Show(_login.CancelledShiftController.GetAll()[index].ToString());
			//lbxCancelledShifts.SelectedIndex = -1;

		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			_loggedInEmployee = null;
			LoginForm form = new LoginForm();
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void lbxCancelledShifts_SelectedIndexChanged(object sender, EventArgs e)
		{
			int index = lbxCancelledShifts.SelectedIndex;
			if (index != -1)
			{
				string[] split = lbxCancelledShifts.SelectedItem.ToString().Split(new char[] { ':' });

				int id = Convert.ToInt32(split[0]);

				CancelledShift cancelledShift = _cancelledShiftController.GetById(id);

				_selectedEmployee = cancelledShift.AssignedEmployee;
				labelId.Text = cancelledShift.Id.ToString();
				labelShift.Text = cancelledShift.Shift.Date.ToShortDateString();

				if (cancelledShift.NewEmployee == null)
					labelNewEmp.Text = "Not assigned";
				else
					labelNewEmp.Text = cancelledShift.NewEmployee.ToString();

				if (cancelledShift.IsViewed)
					checkBoxViewed.Checked = true;
				else
					checkBoxViewed.Checked = false;

				labelReason.Text = cancelledShift.Reason;

			}
		}

		private void btnViewAssignedEmployee_Click(object sender, EventArgs e)
		{
			if (_selectedEmployee == null)
			{
				MessageBox.Show("The cancelled shift was not selected!");
				return;
			}
			else
			{
				AdminEmployeeDetails form = new AdminEmployeeDetails(_loggedInEmployee, _selectedEmployee);
				form.ShowDialog();
			}

		}
	}
}
