using HW12.Enums;
using HW12.Infrastructure.DataAccess;
using HW12.Interfaces;
using HW12.Services;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

IUserService _userService = new UserService();
IAdminService _adminService = new AdminService();

FirstPage();

void FirstPage()
{
    Console.Clear();
    try
    {
        if (InMemoryDB.CurrentUser is null)
        {
            NotLoggedIn();
        }
        else if (InMemoryDB.CurrentUser.Role == Role.Admin)
        {
            AdminMenue();
        }
        else if (InMemoryDB.CurrentUser.Role == Role.User)
        {
            UserMenue();
        }
        else
        {
            LogOut();
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Console.ReadKey();
        FirstPage();
    }

}
void NotLoggedIn()
{
    Console.Clear();
    try
    {
        Console.WriteLine("1.LogIn");
        Console.WriteLine("2.Register");
        Console.WriteLine("0.Exit");
        int choice = int.Parse(Console.ReadLine());
        switch (choice)
        {
            case 0:
                Environment.Exit(0);
                break;
            case 1:
                LogIn();
                break;
            case 2:
                Register();
                break;
            default:
                throw new Exception("Invalid choice.");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Console.ReadKey();
        NotLoggedIn();
    }

}
void LogIn()
{
    try
    {
        Console.Clear();
        Console.WriteLine("----------------LogIN----------------");
        Console.Write("UserName:");
        string username = Console.ReadLine()!;
        Console.Write("Password:");
        string password = Console.ReadLine()!;
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new Exception("Error: field empty.");
        }
        var login = _userService.Login(username, password);
        if (login == true)
        {
            FirstPage();
        }
        else
        {
            throw new Exception("username or password is wrong");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Console.ReadKey();
        FirstPage();
    }
}
void LogOut()
{
    Console.Clear();
    InMemoryDB.CurrentUser = null;
    NotLoggedIn();
}
void Register()
{
    Console.Clear();
    try
    {
        Console.WriteLine("----------------Register----------------");
        Console.Write("Enter your First name:");
        string fName = Console.ReadLine()!;
        Console.Write("Enter your Last name:");
        string lName = Console.ReadLine()!;
        Console.Write("Enter your username:");
        string userName = Console.ReadLine()!;
        Console.Write("Enter your Password:");
        string password = Console.ReadLine()!;
        if (string.IsNullOrWhiteSpace(fName) ||
            string.IsNullOrWhiteSpace(lName) ||
            string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new Exception("Error: field empty.");
        }
        _userService.Register(fName, lName, userName, password);
        Console.WriteLine("registered successfully");
        Console.ReadKey();
        LogIn();
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
        Console.ReadKey();
        Register();
    }

}
   void UserMenue()
{
    while (true)
    {
        try
        {
            Console.Clear();
            Console.WriteLine($"{InMemoryDB.CurrentUser!.FirstName} {InMemoryDB.CurrentUser.LastName}-------------User Menue-------------");
            Console.WriteLine("1.Show all Books");
            Console.WriteLine("2.Borrow a book");
            Console.WriteLine("3.Borrowed Books by me");
            Console.WriteLine("4.Return a Book");
            Console.WriteLine("0.LogOut");

            int choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {
                case 0:
                    LogOut();
                    return; 
                case 1:
                    Console.Clear();
                    var books = _userService.GetAvailableBooks();
                    foreach (var book in books)
                    {
                        Console.WriteLine(book.ToString());
                        Console.WriteLine("----------------------------------------------------------");
                    }
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    Console.Write("Enter Book id to borrow:");
                    int bookId = int.Parse(Console.ReadLine()!);
                    _userService.BorrowBook(bookId);
                    Console.WriteLine("Book borrowed successfully.");
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Clear();
                    var myBooks = _userService.GetMyBorrowedBooks(InMemoryDB.CurrentUser);
                    foreach (var book in myBooks)
                    {
                        Console.WriteLine(book.ToString());
                    }
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    Console.Write("Enter the book id you want to return:");
                    int borrowBookId = int.Parse(Console.ReadLine()!);
                    _userService.ReturnBook(borrowBookId);
                    Console.WriteLine("book returned successfully.");
                    Console.ReadKey();
                    break;
                default:
                    Console.WriteLine("invalid choice.");
                    Console.ReadKey();
                    break;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            Console.ReadKey();
        }
    }
}

void AdminMenue()
{
    while (true)
    {
        try
        {
            Console.Clear();
            Console.WriteLine($"{InMemoryDB.CurrentUser.FirstName} {InMemoryDB.CurrentUser.LastName}-------------Admin Menue-------------");
            Console.WriteLine("1.Add Category");
            Console.WriteLine("2.Add Book");
            Console.WriteLine("3.Show All Books and Categories");
            Console.WriteLine("0.LogOut");

            int choice = int.Parse(Console.ReadLine()!);

            switch (choice)
            {
                case 0:
                    LogOut();
                    return; 

                case 1:
                    Console.Clear();
                    Console.Write("Enter Category Name:");
                    string categoryName = Console.ReadLine()!;
                    _adminService.AddCategory(categoryName);
                    Console.WriteLine("Category added successfully.");
                    Console.ReadKey();
                    break;

                case 2:
                    Console.Clear();
                    var categories = _adminService.GetCategories();
                    if (categories.Count == 0)
                    {
                        Console.WriteLine("there isn't any categories to add a book");
                        Console.ReadKey();
                        break;
                    }

                    Console.WriteLine("--------------------Categories--------------------");
                    foreach (var category in categories)
                    {
                        Console.WriteLine($"Id: {category.Id}\nName: {category.Name}");
                        Console.WriteLine("--------------------------------------");
                    }

                    Console.Write("Choose the category id: ");
                    int categoryId = int.Parse(Console.ReadLine()!);

                    Console.Write("Enter your Book title: ");
                    string bookTitle = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(bookTitle))
                    {
                        Console.WriteLine("error: book title is empty");
                        Console.ReadKey();
                        break;
                    }

                    _adminService.AddBook(bookTitle, categoryId);
                    Console.WriteLine("Book added successfully.");
                    Console.ReadKey();
                    break;

                case 3:
                    Console.Clear();
                    var availableBooks = _adminService.GetAvailableBooks();
                    var borrowedBooks = _adminService.GetBorrowedBooks();

                    Console.WriteLine("----------------------Available books------------------------------");
                    foreach (var avBook in availableBooks)
                    {
                        Console.WriteLine(avBook.ToString());
                        Console.WriteLine("--------------------------------------------------");
                    }

                    Console.WriteLine("----------------------Borrowed books----------------------");
                    foreach (var borrowedBook in borrowedBooks)
                    {
                        Console.WriteLine(borrowedBook.ToString());
                        Console.WriteLine("----------------------------------------------------------");
                    }

                    Console.ReadKey();
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    break;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            Console.ReadKey();
        }
    }
}
