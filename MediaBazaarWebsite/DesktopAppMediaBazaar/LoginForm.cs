using ClassLibrary.Classes;
using ClassLibrary.Controllers;
using ClassLibrary.DBHelpers;
using DataAccessLayer;

namespace DesktopAppMediaBazaar
{
    public partial class LoginForm : Form
	{
		public UserController UserController { get; private set; } = new UserController();
		public EmployeeController EmployeeController { get; private set; } = new (new DALEmployeeController());
		public ShiftController ShiftController { get; private set; } = new(new DALShiftController());

		public CancelledShiftController CancelledShiftController { get; private set; } = new(new DALCancelledShiftController());

		public LoginForm()
		{
			InitializeComponent();

			UserController.AddUser(new User("admin1", "123", true));
			UserController.AddUser(new User("admin2", "123", true));
			UserController.AddUser(new User("mgr1", "123", false));
			UserController.AddUser(new User("mgr2", "123", false));
		}

		private void btnLogin_Click(object sender, EventArgs e)
		{
			string _username = txbUsername.Text;
			string _password = txbPassword.Text;

			User _loggedInuser = UserController.Login(_username, _password);


			if (_loggedInuser == null)
			{
				MessageBox.Show("Incorrect login details, try again.");
				return;
			}

			if (_loggedInuser.IsAdmin)
			{
				AdminLandingForm form = new AdminLandingForm(this);
				this.Hide();
				form.ShowDialog();
			}

			else if (_loggedInuser.IsAdmin == false)
			{
				ManagerLandingForm form = new ManagerLandingForm(this);
				this.Hide();
				form.ShowDialog();
			}

			else { MessageBox.Show("The user exists, but they are neither an admin or a manager."); }

		}

	}
}