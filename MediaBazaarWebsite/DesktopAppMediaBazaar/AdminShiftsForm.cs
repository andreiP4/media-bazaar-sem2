using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary;

namespace DesktopAppMediaBazaar
{
    public partial class AdminShiftsForm : Form
    {
        EmployeeController _employeeController;
        ShiftController _shiftController;
        DBHelper _dbHelper;
        LoginForm _login;

        public AdminShiftsForm(LoginForm login, DBHelper dbHelper)
        {
            InitializeComponent();
            _login = login;
            _employeeController = _login.EmployeeController;
            _shiftController = _login.ShiftController;
            _dbHelper = dbHelper;

            var shifts = dbHelper.ReadShifts(_employeeController);
            foreach (var shift in shifts)
            {
                DateTime empShift = shift.Date;
                string employeeName = shift.Employee.Name;
                string tooltipText = $"Employee: {employeeName}/Shift Time: {empShift.ToString()}";

                monthCalendar1.AddBoldedDate(empShift.Date);
            }
            foreach (var shift in _dbHelper.ReadShifts(_employeeController))
            {
                lbxShifts.Items.Add(shift);
                _shiftController.AddShift(shift);
            }

        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            AdminAddingShiftForm form = new AdminAddingShiftForm(_login, _dbHelper);
            this.Hide();
            form.ShowDialog();
        }

        private void btnEmployees_Click_1(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_login, _dbHelper);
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

                Shift _shift = _shiftController.Get(_index);
                _dbHelper.DeleteShift(_shift);
                _shiftController.DeleteShift(_shift);
                lbxShifts.Items.Clear();
                foreach (Shift shift in _shiftController.GetAll())
                    lbxShifts.Items.Add(shift.ToString());
            }
            else MessageBox.Show("Please select an employee!");
        }
    }
}
