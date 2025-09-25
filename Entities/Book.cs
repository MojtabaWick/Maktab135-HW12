using HW12.Framework;
using System.ComponentModel.DataAnnotations;

namespace HW12.Entities
{
    public class Book : BaseEntity
    {
        public Book()
        {
            
        }
        public Book(string title, Category category)
        {
            Title = title;
            CategoryId = category.Id;
        }
        public string Title { get; set; }
        public Category Category { get; set; }
        public int CategoryId { get; set; }

        public override string ToString()
        {
            return $"Id:{Id}\nTitle:{Title}\nCategory:{Category.Name}";
        }
    }
}
