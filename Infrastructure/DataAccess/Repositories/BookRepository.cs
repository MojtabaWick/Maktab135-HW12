using HW12.Entities;
using HW12.Infrastructure.DataBase;
using HW12.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net;

namespace HW12.Infrastructure.DataAccess.Repositories
{
    public class BookRepository : IBookRepository
    {
        AppDbContext _context = new AppDbContext();
        public void AddBook(Book newBook)
        {
            _context.Books.Add(newBook);
            _context.SaveChanges();
        }

        public List<BorrowedBook> GetBorrowedBooks()
        {
            return _context.BorrowedBooks
                           .Include(b => b.Book)
                           .ThenInclude(bk => bk.Category)
                           .Include(b => b.User)
                           .ToList();
        }

        public List<Book> GetAvailableBooks()
        {
            var borrowedBookIds = _context.BorrowedBooks.Select(b => b.BookId).ToList();

            return _context.Books
                           .Where(b => !borrowedBookIds.Contains(b.Id))
                           .Include(b => b.Category)
                           .ToList();
        }

        public void ReturnBook(int borrowedBookId)
        {
            var borrowed = _context.BorrowedBooks.FirstOrDefault(b => b.Id == borrowedBookId);

            if (borrowed != null)
            {
                _context.BorrowedBooks.Remove(borrowed);
                _context.SaveChanges();
            }
            else
            {
                throw new Exception("Borrowed book id not found");
            }
        }

        public void BorrowBook(int bookId)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null)
                throw new Exception("Book not found");

            var borrowed = new BorrowedBook
            {
                BookId = book.Id,
                UserId = InMemoryDB.CurrentUser!.Id,
                BorrowedDate = DateTime.Now
            };

            _context.BorrowedBooks.Add(borrowed);
            _context.SaveChanges();
        }
        public List<BorrowedBook> GetUserBorrowedBooks(int userId)
        {
            return _context.BorrowedBooks
                           .Include(b => b.Book)
                           .ThenInclude(bk => bk.Category)
                           .Include(b => b.User)
                           .Where(b => b.UserId == userId)
                           .ToList();
        }
    }
}
