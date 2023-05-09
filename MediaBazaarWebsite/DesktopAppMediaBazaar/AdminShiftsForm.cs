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
using ClassLibrary.Interfaces;
using DataAccessLayer;

namespace DesktopAppMediaBazaar
{
	public partial class AdminShiftsForm : Form
	{
		EmployeeController _employeeController;
		ShiftController _shiftController;
		LoginForm _login;
		DepartmentController _departmentController = new(new DALDepartments());
		Department _selectedDepartment;
		DateTime _selectedDate;
		List<Panel> _morningPanels;
		List<Panel> _afternoonPanels;
		List<Panel> _eveningPanels;


		public AdminShiftsForm(LoginForm login)
		{
			InitializeComponent();
			_login = login;
			_employeeController = _login.EmployeeController;
			_shiftController = _login.ShiftController;

			lbxShifts.Items.Clear();
			foreach (var shift in _shiftController.GetAll())
			{
				lbxShifts.Items.Add(shift);
			}

			foreach (Department department in _departmentController.GetAll())
			{
				comboBoxDepartment.Items.Add(department.Name);
			}
			comboBoxDepartment.SelectedIndex = -1;
			_morningPanels = new();
			_afternoonPanels = new();
			_eveningPanels = new();
		}
		private void btnAdd_Click(object sender, EventArgs e)
		{
			AdminAddingShiftForm form = new AdminAddingShiftForm(_login);
			this.Hide();
			form.ShowDialog();
		}

		private void btnEmployees_Click_1(object sender, EventArgs e)
		{
			AdminEmployeesForm form = new AdminEmployeesForm(_login);
			this.Hide();
			form.ShowDialog();
		}

		private void AdminShiftsForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			_login.Close();
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (lbxShifts.SelectedIndex != -1)
			{
				string[] split = lbxShifts.SelectedItem.ToString().Split(new char[] { ':' });

				int _index = Convert.ToInt32(split[0]);

				Shift _shift = _shiftController.GetById(_index);
				_shiftController.DeleteShift(_shift);
				lbxShifts.Items.Clear();
				foreach (Shift shift in _shiftController.GetAll())
					lbxShifts.Items.Add(shift.ToString());
			}
			else MessageBox.Show("Please select an employee!");
		}

		private void btnEmployees_Click(object sender, EventArgs e)
		{
			AdminEmployeesForm form = new AdminEmployeesForm(_login);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void btnShifts_Click(object sender, EventArgs e)
		{
			AdminShiftsForm form = new AdminShiftsForm(_login);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void btnDepartments_Click(object sender, EventArgs e)
		{
			AdminDepartmentsForm form = new AdminDepartmentsForm(_login);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void btnCancelledShifts_Click(object sender, EventArgs e)
		{
			AdminCancelledShiftsForm form = new AdminCancelledShiftsForm(_login);
			this.Hide();
			form.ShowDialog();
			this.Close();
		}

		private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
		{
			_selectedDate = monthCalendar1.SelectionStart.Date;
		}

		private void comboBoxDepartment_SelectedIndexChanged(object sender, EventArgs e)
		{
			string departmentName = comboBoxDepartment.SelectedItem.ToString();
			_selectedDepartment = _departmentController.Get(departmentName);
		}

		private void buttonSearch_Click(object sender, EventArgs e)
		{
			flowLayoutPanelMorning.Controls.Clear();
			flowLayoutPanelAfternoon.Controls.Clear();
			flowLayoutPanelEvening.Controls.Clear();

			_morningPanels.Clear();
			_afternoonPanels.Clear();
			_eveningPanels.Clear();

			Shift[] shifts = _shiftController.GetAllByDateAndDepartment(_selectedDate, _selectedDepartment);

			lblSelectedDate.Text = $"Shifts for {_selectedDate.ToShortDateString()}";

			foreach (Shift shift in shifts)
			{
				Panel panel = new Panel();
				panel.Name = shift.ToString();
				Label lblEmployee = new Label();
				//lblEmployee.AutoSize = true;
				lblEmployee.Text = $"{shift.Employee.Id}: {shift.Employee.Name}";
				lblEmployee.Size = new Size(170, 200);
				panel.Size = new Size(180, 200);
				panel.MaximumSize = new Size(200, 280);
				panel.Controls.Add(lblEmployee);
				panel.BackColor = Color.LightGray;
				panel.Visible = true;

				if (shift.Type == 1)
				{
					_morningPanels.Add(panel);
				}
				if (shift.Type == 2)
				{
					_afternoonPanels.Add(panel);
				}
				if (shift.Type == 4)
				{
					_eveningPanels.Add(panel);
				}
			}
				foreach (Panel panel in _morningPanels)
			{
				flowLayoutPanelMorning.Controls.Add(panel);
			}
			foreach (Panel panel in _afternoonPanels)
			{
				flowLayoutPanelAfternoon.Controls.Add(panel);
			}
			foreach (Panel panel in _eveningPanels)
			{
				flowLayoutPanelEvening.Controls.Add(panel);
			}
		}
	}
}
