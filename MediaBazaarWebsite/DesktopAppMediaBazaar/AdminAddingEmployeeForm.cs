namespace DesktopAppMediaBazaar
{
    public partial class AdminAddingEmployeeForm : Form
    {
        EmployeeController _employeeController;
        ShiftController _shiftController;
        public AdminAddingEmployeeForm(EmployeeController employeeController, ShiftController shiftController)
        {
            InitializeComponent();
            _employeeController = employeeController;
            _shiftController = shiftController;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string _name = tbxName.Text;
            string _password = tbxPassword.Text;
            string _username = tbxUsername.Text;
            decimal _salary = numUpDownSalary.Value;
            string _email = tbxEmail.Text;
            string _phone = tbxPhone.Text;

            if (_name.Length == 0 || _password.Length == 0 || _username.Length == 0)
            {
                MessageBox.Show("Name, username and password cannot be empty!");
                return;
            }

            Employee employee = new Employee(_username, _password, _name);
            if (cklMorning.Checked)
            {
                employee.AddAvailableTime(ShiftType.morning);
            }
            if (cklAfternoon.Checked)
            {
                employee.AddAvailableTime(ShiftType.afternoon);
            }
            if (cklEvening.Checked)
            {
                employee.AddAvailableTime(ShiftType.evening);
            }

            if (_salary != 0)
            {
                employee.Salary = _salary;
            }
            if (_email.Length != 0)
            {
                employee.Email = _email;
            }
            if (_phone.Length != 0)
            {
                employee.Phone = _phone;
            }

            _employeeController.AddEmployee(employee);
            MessageBox.Show("Employee has been added successfully");

            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController);
            this.Hide();
            form.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminEmployeesForm form = new AdminEmployeesForm(_employeeController, _shiftController);
            this.Hide();
            form.ShowDialog();
        }
    }
}
