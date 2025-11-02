using System.Collections.Generic;
using System.Linq;
using TutorChat.Models;

namespace TutorChat.Services
{
    public class UserService
    {
        private static List<User> Users = new List<User>();

        public bool Register(User user)
        {
            if (Users.Any(u => u.Username == user.Username)) return false;
            Users.Add(user);
            return true;
        }

        public User? Login(string username, string password)
        {
            return Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

    }
}
