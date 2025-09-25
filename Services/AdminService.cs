using HW12.Entities;
using HW12.Infrastructure.DataAccess.Repositories;
using HW12.Interfaces;

namespace HW12.Services
{
    public class AdminService : IAdminService
    {
        ICategoryRepository _catRepo = new CategoryRepository();
        IBookRepository _bookRepo = new BookRepository();
        public void AddBook(string title , int categoryId)
        {
            var category = _catRepo.GetCategoryById(categoryId);
            if (category is null)
            {
                throw new Exception("category id not found");
            }
            Book newBook = new Book(title,category);
            _bookRepo.AddBook(newBook);
            
        }
        public void AddCategory(string cName)
        {
            Category category = new Category(cName);
            _catRepo.AddCategory(category);
        }
        public List<Category> GetCategories()
        {
           return _catRepo.GetCategories();
        }

        public void ChangeUserRole()
        {
            throw new NotImplementedException();
        }

        public List<Book> GetAvailableBooks()
        {
            return _bookRepo.GetAvailableBooks();
        }

        public List<BorrowedBook> GetBorrowedBooks()
        {
            return _bookRepo.GetBorrowedBooks();
        }
    }
}
