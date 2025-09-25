using HW12.Entities;
using HW12.Infrastructure.DataBase;
using HW12.Interfaces;

namespace HW12.Infrastructure.DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        AppDbContext _context = new AppDbContext();

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public User? Authenticate(string username)
        {
            return _context.Users.FirstOrDefault(u => u.UserName == username);
        }

        public List<User> GetUsers()
        {
           return _context.Users.ToList();
        }
    }
}
