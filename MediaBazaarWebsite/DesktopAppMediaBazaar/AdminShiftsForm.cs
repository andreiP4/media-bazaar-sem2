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
using ClassLibrary;
using System.Data;

namespace DesktopAppMediaBazaar
{
    public partial class AdminShiftsForm : Form
    {
        EmployeeController _employeeController;
        ShiftController _shiftController;
        LoginForm _login;
        private List<Panel> panels = new List<Panel>();

        public AdminShiftsForm(LoginForm login)
        {
            InitializeComponent();
            _login = login;
            _employeeController = _login.EmployeeController;
            _shiftController = _login.ShiftController;

            var shifts = _shiftController.GetAll();
            foreach (var shift in shifts)
            {
                DateTime empShift = shift.Date;
                string employeeName = shift.Employee.Name;
                string tooltipText = $"Employee: {employeeName}/Shift Time: {empShift.ToString()}";

                monthCalendar1.AddBoldedDate(empShift.Date);
            }

            //foreach (var shift in _dbHelper.ReadShifts(_employeeController))
            //{
            //    lbxShifts.Items.Add(shift);
            //    _shiftController.AddShift(shift);
            //}
            //lbxShifts.Items.Clear();
            //foreach (var shift in _shiftController.GetAll())
            //{
            //	lbxShifts.Items.Add(shift);
            //}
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
            //         if (lbxShifts.SelectedIndex != -1)
            //         {
            //             string[] split = lbxShifts.SelectedItem.ToString().Split(new char[] { ':' });

            //             int _index = Convert.ToInt32(split[0]);

            //	Shift _shift = _shiftController.GetById(_index);
            //	_shiftController.DeleteShift(_shift);
            //	lbxShifts.Items.Clear();
            //	foreach (Shift shift in _shiftController.GetAll())
            //		lbxShifts.Items.Add(shift.ToString());
            //}
            //else MessageBox.Show("Please select an employee!");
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

        private void AdminShiftsForm_Load(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            //pnlShiftDetails.Controls.Clear();
            DateTime selectedDate = monthCalendar1.SelectionStart.Date;
            List<Shift> shifts = _shiftController.GetAll().Where(s => s.Date.Date == selectedDate).ToList();
            Label lblSelectedDate = new Label();
            lblSelectedDate.Text = $"Shifts for {selectedDate.ToShortDateString()}";
            lblSelectedDate.AutoSize = true;
            //pnlShiftDetails.Controls.Add(lblSelectedDate);
            foreach (Shift shift in shifts)
            {
                Panel panel = new Panel();
                panel.Name = shift.ToString();
                Label lblShift = new Label();
                lblShift.AutoSize = true;
                lblShift.Text = $"Employee: {shift.Employee.Name} / Shift Time: {shift.Date}";
                lblShift.AutoSize = true;
                lblShift.MaximumSize = new Size(95, 280);
                panel.Size = new Size(95, 185);
                panel.MaximumSize = new Size(95, 280);
                panel.VerticalScroll.Enabled = true;
                panel.Controls.Add(lblShift);
                panel.BackColor = Color.LightGray;
                panel.Visible = true;
                //pnlShiftDetails.Controls.Add(lblShift);
                panels.Add(panel);
            }
            foreach (Panel panel in panels)
            {
                flowLayoutPanel.Controls.Add(panel);
            }
        }
        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }
    }
}
