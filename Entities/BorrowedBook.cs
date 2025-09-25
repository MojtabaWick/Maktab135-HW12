using HW12.Framework;

namespace HW12.Entities
{
    public class BorrowedBook
    {
        public int Id { get; set; } // کلید BorrowedBook
        public int BookId { get; set; }
        public Book Book { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime BorrowedDate { get; set; }

        public override string ToString()
        {
            return $"Id:{Book.Id}\n" +
                   $"Title:{Book.Title}\n" +
                   $"Category:{Book.Category.Name}\n" +
                   $"Borrowed By:\nId:{User.Id}\n" +
                   $"Name:{User.FirstName} {User.LastName}\n" +
                   $"Borrowed date: {BorrowedDate}";
        }
    }
}
