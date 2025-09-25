using HW12.Entities;
using HW12.Infrastructure.DataAccess;
using HW12.Infrastructure.DataAccess.Repositories;
using HW12.Interfaces;

namespace HW12.Services
{
    public class UserService : IUserService
    {
        IUserRepository _userRepo = new UserRepository();
        IBookRepository _bookRepo = new BookRepository();
        public void Register(string firstName, string lastName, string username, string password)
        {
            User newUser = new User(firstName,lastName,username,password);
            _userRepo.Add(newUser);
        }

        public bool Login(string username, string password)
        {
            var FindUser = _userRepo.Authenticate(username);
            if (FindUser != null)
            {
                if (FindUser.Password.Equals(password))
                {
                    InMemoryDB.CurrentUser = FindUser;
                    return true;
                }
                else
                {
                    throw new Exception("username or password is wrong");
                 
                }
                
            }
            else
            {
                throw new Exception("username or password is wrong"); 
            }
                
        }

        public void BorrowBook(int bookId)
        {
            _bookRepo.BorrowBook(bookId);
        }

        public List<Book> GetAvailableBooks()
        {
           return _bookRepo.GetAvailableBooks();
        }

        public List<BorrowedBook> GetMyBorrowedBooks(User user)
        {
            return _bookRepo.GetUserBorrowedBooks(user.Id);
        }

        public void ReturnBook(int bBookId)
        {
            _bookRepo.ReturnBook(bBookId);
        }
    }
}
