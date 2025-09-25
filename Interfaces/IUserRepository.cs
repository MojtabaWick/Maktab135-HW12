using HW12.Entities;

namespace HW12.Interfaces
{
    public interface IUserRepository
    {
        public void Add(User user);
        public List<User> GetUsers();
        public User? Authenticate(string username);
  

    }
}
