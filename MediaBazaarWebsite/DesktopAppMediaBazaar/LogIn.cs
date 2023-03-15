namespace DesktopAppMediaBazaar
{
    public partial class LogIn : Form
    {
        User newuser = new User();
        UserController controller = new UserController();
        public LogIn()
        {
            InitializeComponent();
        }
        private static List<User> users = new List<User>();

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if (controller.LogIn(tbUsername.Text, tbPassword.Text))
            {
                this.Hide();
                AdminPage admin = new AdminPage();
                admin.Show();
            }
            else
            { MessageBox.Show("Wrong log in details"); }
        }


    }
}
