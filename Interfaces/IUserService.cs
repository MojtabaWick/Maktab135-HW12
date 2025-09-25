using HW12.Entities;

namespace HW12.Interfaces
{
    public interface IUserService
    {
        public void Register(string firstName , string lastName , string username , string password);
        public bool Login(string username ,string password);
        public List<Book> GetAvailableBooks();
        public void BorrowBook(int bookId);
        public void ReturnBook(int bBookId);
        public List<BorrowedBook> GetMyBorrowedBooks(User user);
    }
}
