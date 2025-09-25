using HW12.Enums;
using HW12.Framework;
using System.ComponentModel.DataAnnotations;

namespace HW12.Entities
{
    public class User : BaseEntity
    {
        public User()
        {

        }
        public User(string firstName, string lastName, string userName, string password)
        {
            FirstName = firstName;
            LastName = lastName;
            UserName = userName;
            Password = password;
            Role = Role.User;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; private set; }
        public List<BorrowedBook> BorrowedBooks { get; set; } = [];
        public Role Role { get; private set; }
        public void SetRole(Role role)
        {
            Role = role;
        }
        public void SetPassword(string password)
        {
            Password = password;
        }
    }
}
