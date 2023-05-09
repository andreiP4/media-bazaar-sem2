using ClassLibrary.Classes;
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
		LoginForm _login;
		List<Panel> panels = new List<Panel>();
		public AdminCancelledShiftsForm(LoginForm login)
		{
			InitializeComponent();
			_login = login;

			foreach (CancelledShift cancelledShift in _login.CancelledShiftController.GetAll())
			{
				Panel panel = new Panel();
				panel.Name = cancelledShift.ToString();
				Label lblCancelledShift = new Label();
				//lblEmployee.AutoSize = true;
				lblCancelledShift.Text = cancelledShift.GetShortToString();
				lblCancelledShift.Size = new Size(370, 200);
				panel.Size = new Size(380, 270);
				panel.MaximumSize = new Size(400, 270);
				panel.Controls.Add(lblCancelledShift);
				panel.BackColor = Color.LightGray;
				panel.Visible = true;

				panels.Add(panel);

				lbxCancelledShifts.Items.Add(cancelledShift.GetShortToString());
			}

			foreach (Panel panel in panels)
			{
				flowLayoutPanelCancelledShifts.Controls.Add(panel);
			}
		}

		private void btnCancelledShifts_Click(object sender, EventArgs e)
		{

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

		private void btnCancelledShiftDetails_Click(object sender, EventArgs e)
		{
			int index = lbxCancelledShifts.SelectedIndex;
			if (index == -1)
			{
				MessageBox.Show("No shift was selected.");
				return;
			}
			MessageBox.Show(_login.CancelledShiftController.GetAll()[index].ToString());
			lbxCancelledShifts.SelectedIndex = -1;

		}
	}
}
