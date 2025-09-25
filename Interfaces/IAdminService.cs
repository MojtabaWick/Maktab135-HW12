using HW12.Entities;

namespace HW12.Interfaces
{
    public interface IAdminService
    {
        public void AddCategory(string cName);
        public List<Category> GetCategories();
        public void AddBook(string title, int categoryId);
        public List <Book> GetAvailableBooks();
        public List<BorrowedBook> GetBorrowedBooks();
        public void ChangeUserRole();
    }
}
