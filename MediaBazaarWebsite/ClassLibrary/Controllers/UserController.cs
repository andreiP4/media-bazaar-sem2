using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.Classes;

namespace ClassLibrary.Controllers
{
    public class UserController
    {
        List<User> _users;
        public UserController()
        {
            _users = new List<User>();

        }
        public User LoggedInUser { get; set; }
        public void AddUser(User user)
        {
            _users.Add(user);
        }
        public void RemoveUser(User user)
        {
            _users.Remove(user);
        }
        public User Login(string username, string password)
        {
            foreach (User user in _users)
            {
                if (user.Username == username && user.Password == password)
                {
                    LoggedInUser = user;
                    return user;
                }
            }
            return null;
        }
        public User[] GetAll()
        {
            return _users.ToArray();
        }
    }
}
