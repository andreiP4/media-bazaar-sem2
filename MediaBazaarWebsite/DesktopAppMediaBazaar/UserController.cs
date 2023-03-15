namespace DesktopAppMediaBazaar
{
    internal class UserController
    {
        int check = 0;
        public List<User> users { get; set; }
        public UserController()
        {
            users = new List<User>();
        }
        public void CreateUser(User user)
        {
            users.Add(user);
        }
        public bool LogIn(string username, string password)
        {
            foreach (var user in users)
            {
                if (user.Username == "admin" && user.Password == "adminpass")
                {
                    return true;
                    check++;
                }
                if (check == 0 && user.Username == "manager" && user.Password == "pass")
                {
                    return true;
                    user.IsAdmin = false;
                }
                if (check == 0)
                { return false; }

            }
            return false;
        }
    }
}


//this.Hide();
//AdminPage admin = new AdminPage();
//admin.Show();