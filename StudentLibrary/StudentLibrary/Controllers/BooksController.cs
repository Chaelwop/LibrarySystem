using Microsoft.AspNetCore.Mvc;
using StudentLibrary.Models;

namespace StudentLibrary.Controllers
{
    public class BooksController : Controller
    {
        // Static in-memory list — persists for the lifetime of the application
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", IsBorrowed = false },
            new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt & David Thomas", IsBorrowed = false },
            new Book { Id = 3, Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", IsBorrowed = true },
            new Book { Id = 4, Title = "Design Patterns", Author = "Gang of Four", IsBorrowed = false },
            new Book { Id = 5, Title = "You Don't Know JS", Author = "Kyle Simpson", IsBorrowed = false },
            new Book { Id = 6, Title = "The Art of Computer Programming", Author = "Donald E. Knuth", IsBorrowed = true },
            new Book { Id = 7, Title = "Structure and Interpretation of Computer Programs", Author = "Harold Abelson", IsBorrowed = false },
            new Book { Id = 8, Title = "Operating System Concepts", Author = "Abraham Silberschatz", IsBorrowed = false },
            new Book { Id = 9, Title = "Computer Networks", Author = "Andrew S. Tanenbaum", IsBorrowed = false },
            new Book { Id = 10, Title = "Database System Concepts", Author = "Abraham Silberschatz", IsBorrowed = false },
        };

        // GET: /Books
        public IActionResult Index()
        {
            return View(_books);
        }

        // POST: /Books/Borrow/5
        [HttpPost]
        public IActionResult Borrow(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null && !book.IsBorrowed)
            {
                book.IsBorrowed = true;
                TempData["Message"] = $"\"{book.Title}\" has been borrowed successfully.";
                TempData["MessageType"] = "success";
            }
            else if (book != null && book.IsBorrowed)
            {
                TempData["Message"] = $"\"{book.Title}\" is already borrowed.";
                TempData["MessageType"] = "warning";
            }
            return RedirectToAction("Index");
        }

        // POST: /Books/Return/5
        [HttpPost]
        public IActionResult Return(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null && book.IsBorrowed)
            {
                book.IsBorrowed = false;
                TempData["Message"] = $"\"{book.Title}\" has been returned successfully.";
                TempData["MessageType"] = "success";
            }
            else if (book != null && !book.IsBorrowed)
            {
                TempData["Message"] = $"\"{book.Title}\" is already available.";
                TempData["MessageType"] = "warning";
            }
            return RedirectToAction("Index");
        }
    }
}
