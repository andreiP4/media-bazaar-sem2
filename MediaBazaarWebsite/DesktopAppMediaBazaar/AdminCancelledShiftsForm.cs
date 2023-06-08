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
		CancelledShift _cancelledShift;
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

				_cancelledShift = _cancelledShiftController.GetById(id);

				labelShift.Text = $"{_cancelledShift.Shift.Date.ToShortDateString()} " +
					$"in the {_cancelledShift.Shift.GetType()}";
				labelAssignedEmpName.Text = _cancelledShift.AssignedEmployee.Name;
				if (_cancelledShift.NewEmployee == null)
				{
					labelNewEmp.Text = "Not assigned";
					btnAssign.Visible = true;
				}
				else
				{
					labelNewEmp.Text = _cancelledShift.NewEmployee.Name;
					btnAssign.Visible = false;
				}

				if (_cancelledShift.IsViewed)
				{
					labelStatus.Text = "Viewed";
					btnMarkViewed.Visible = false;
				}
				else
				{
					labelStatus.Text = "Sent";
					btnMarkViewed.Visible = true;
				}
				labelReason.Text = _cancelledShift.Reason;
			}
		}

		private void btnMarkViewed_Click(object sender, EventArgs e)
		{
			_cancelledShift.IsViewed = true;

			if (_cancelledShiftController.Update(_cancelledShift))
				btnMarkViewed.Visible = false;
			else
				MessageBox.Show("Could not change the status of the cancelled shift");

		}

		private void btnAssign_Click(object sender, EventArgs e)
		{
			int index = lbxCancelledShifts.SelectedIndex;
			if (index != -1)
			{
				string[] split = lbxCancelledShifts.SelectedItem.ToString().Split(new char[] { ':' });
				int id = Convert.ToInt32(split[0]);
				_cancelledShift = _cancelledShiftController.GetById(id);

				ChooseEmployeeByAvailability form = new ChooseEmployeeByAvailability(_loggedInEmployee, _cancelledShift);
				this.Hide();
				form.ShowDialog();
			}
			else
			{
				MessageBox.Show("The cancelled shift was not selected!"); // maybe not needed
			}
		}
	}
}
