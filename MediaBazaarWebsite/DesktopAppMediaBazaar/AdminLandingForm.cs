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
	public partial class AdminLandingForm : Form
	{
		UserController _userController;
		EmployeeController _employeeController = new EmployeeController();
		ShiftController _shiftController = new ShiftController();
		public AdminLandingForm(UserController userController)
		{
			InitializeComponent();
			_userController = userController;
			labelWelcome.Text = "Welcome, " + _userController.LoggedInUser.Username + "!";
		}

		private void btnEmployees_Click(object sender, EventArgs e)
		{
			

			AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController);
			this.Hide();
			form.ShowDialog();
		}

		private void btnShifts_Click(object sender, EventArgs e)
		{
			AdminShiftsForm form = new AdminShiftsForm(_employeeController, _shiftController);
			this.Hide();
			form.ShowDialog();
		}
	}
}
