using HW12.Entities;

namespace HW12.Interfaces
{
    public interface ICategoryRepository
    {
        public void AddCategory(Category c);
        public List<Category>GetCategories();
        public Category? GetCategoryById(int id);
    }
}
