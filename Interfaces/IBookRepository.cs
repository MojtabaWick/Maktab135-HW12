using HW12.Entities;

namespace HW12.Interfaces
{
    public interface IBookRepository
    {
        public void AddBook(Book newBook);
        public List<BorrowedBook> GetBorrowedBooks();
        public List<Book> GetAvailableBooks();
        public List<BorrowedBook> GetUserBorrowedBooks(int userId);
        public void ReturnBook(int borrowedBookId);
        public void BorrowBook(int bookId);
    }
}
