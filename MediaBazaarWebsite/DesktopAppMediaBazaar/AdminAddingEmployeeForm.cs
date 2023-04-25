using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using DataAccessLayer;

namespace DesktopAppMediaBazaar
{
    public partial class AdminAddingEmployeeForm : Form
    {
        DepartmentController _departmentController = new(new DALDepartments());
        EmployeeController _employeeController;
        ShiftController _shiftController;
        LoginForm _login;
        public AdminAddingEmployeeForm(LoginForm login)
        {
            InitializeComponent();
            _login = login;
            _employeeController = _login.EmployeeController;
            _shiftController = _login.ShiftController;
            foreach (Department department in _departmentController.GetAll())
            {
                comboBoxDepartment.Items.Add(department.Name);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string _name = tbxName.Text;
            string _password = tbxPassword.Text;
            string _username = tbxUsername.Text;
            decimal _salary = numUpDownSalary.Value;
            string _email = tbxEmail.Text;
            string _phone = tbxPhone.Text;
            string departmentName = null;
            if (comboBoxDepartment.SelectedIndex != -1)
            {
                departmentName = comboBoxDepartment.SelectedItem.ToString();
            }
            Department? _department = _departmentController.Get(departmentName);
            int _shifts = 0;

            if (_name.Length == 0 || _password.Length == 0 || _username.Length == 0)
            {
                MessageBox.Show("Name, username and password cannot be empty!");
                return;
            }

            if (_salary == 0)
            {
                MessageBox.Show("Salary cannot be 0!");
                return;
            }

            if (cklMorning.Checked == true && cklAfternoon.Checked == true && cklEvening.Checked == true)
            {
                MessageBox.Show("You cannot select more than 2 preferred shifts!");
                return;
            }
            else
            {
                if (cklMorning.Checked == false && cklAfternoon.Checked == false && cklEvening.Checked == false)
                {
                    MessageBox.Show("Please select at least one preferred shift!");
                    return;
                }
                else
                {
                    if (cklMorning.Checked == true && cklAfternoon.Checked == true)
                    {
                        _shifts.AddShift(ShiftType.Morning);
                        _shifts.AddShift(ShiftType.Afternoon);

                    }
                    else if (cklMorning.Checked == true && cklEvening.Checked == true)
                    {
						_shifts.AddShift(ShiftType.Morning);
						_shifts.AddShift(ShiftType.Evening);
					}
                    else if (cklAfternoon.Checked == true && cklEvening.Checked == true)
                    {
						_shifts.AddShift(ShiftType.Afternoon);
						_shifts.AddShift(ShiftType.Evening);
					}
                    else if (cklMorning.Checked == true) _shifts.AddShift(ShiftType.Morning);
					else if (cklAfternoon.Checked == true) _shifts.AddShift(ShiftType.Afternoon);
					else if (cklEvening.Checked == true) _shifts.AddShift(ShiftType.Evening);
                }
            }

			Employee employee = new Employee(_username, _password, _department, _name, _email, _phone, _salary, _shifts);



			if (_employeeController.AddEmployee(employee))
            {
                MessageBox.Show("Employee has been added successfully");
            }
            else
            {
                MessageBox.Show("Error creating employee");
            }

            AdminEmployeesForm form = new AdminEmployeesForm(_login);
            this.Hide();
            form.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_login);
            this.Hide();
            form.ShowDialog();
        }

        private void AdminAddingEmployeeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _login.Close();
        }

        private void comboBoxDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
