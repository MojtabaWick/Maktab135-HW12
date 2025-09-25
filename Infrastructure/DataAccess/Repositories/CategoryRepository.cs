using HW12.Entities;
using HW12.Infrastructure.DataBase;
using HW12.Interfaces;

namespace HW12.Infrastructure.DataAccess.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        AppDbContext _context = new AppDbContext();
        public void AddCategory(Category c)
        {
            _context.Categories.Add(c);
            _context.SaveChanges();
        }

        public List<Category> GetCategories()
        {
            return _context.Categories.ToList();
        }
        public Category? GetCategoryById(int id)
        {
            return _context.Categories.FirstOrDefault(c => c.Id == id);
        }
    }
}
