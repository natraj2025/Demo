using System;
using System.Collections.Generic;
using System.Linq;
using MenuCartApp.Models;

namespace MenuCartApp.Services
{
    public class UserService
    {
        private List<User> _users;

        public UserService()
        {
            _users = new List<User>();
            InitializeUsers();
        }

        private void InitializeUsers()
        {
            // Sample users for demonstration
            _users.Add(new User
            {
                UserId = 1,
                UserName = "John Doe"
            });

            _users.Add(new User
            {
                UserId = 2,
                UserName = "Jane Smith"
            });
        }

        public List<User> GetAllUsers()
        {
            return _users.ToList();
        }

        public User GetUserById(int id)
        {
            return _users.FirstOrDefault(user => user.UserId == id);
        }

        public User GetUserByName(string userName)
        {
            return _users.FirstOrDefault(user => user.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));
        }

        public User CreateUser(string userName)
        {
            // Check if user already exists
            if (_users.Any(user => user.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase)))
            {
                return null; // User already exists
            }

            var newUser = new User
            {
                UserId = _users.Count > 0 ? _users.Max(u => u.UserId) + 1 : 1,
                UserName = userName
            };

            _users.Add(newUser);
            return newUser;
        }

        public bool UpdateUser(User user)
        {
            var existingUser = _users.FirstOrDefault(u => u.UserId == user.UserId);
            if (existingUser != null)
            {
                existingUser.UserName = user.UserName;
                return true;
            }
            return false;
        }

        public bool DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.UserId == id);
            if (user != null)
            {
                _users.Remove(user);
                return true;
            }
            return false;
        }
    }
}
