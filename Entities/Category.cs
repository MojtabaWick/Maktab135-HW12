using HW12.Framework;
using System.ComponentModel.DataAnnotations;

namespace HW12.Entities
{
    public class Category : BaseEntity
    {
        public Category()
        {
            
        }
        public Category(string name)
        {
            Name = name;
        }
        public string Name { get; set; }
        public List<Book> books { get; set; } = [];
    }
}
