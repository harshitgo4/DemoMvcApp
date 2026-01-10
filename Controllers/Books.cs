using Microsoft.AspNetCore.Mvc;
using DemoMvcApp.Models;
using DemoMvcApp.Data;
using Microsoft.EntityFrameworkCore;

namespace DemoMvcApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RussianBooksController : ControllerBase
    {
     /*   public static List<Book> books = new List<Book>
        {
            new Book { Id =1,Title = "1984", Author = "George Orwell" },
            new Book { Id =2,Title = "To Kill a Mocking", Author = "Harper Lee" },
            new Book { Id= 3 , Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" }
        };
  */
    private readonly FirstAPI _context;
        public RussianBooksController(FirstAPI context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<Book>> getbooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet]
        [Route("{title}")]
        public async Task<ActionResult<Book>> getbookbytitle(string title)
        {
            var books = await _context.Books.ToListAsync();
            var book = books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }
        [HttpPost]
        public async Task<ActionResult<Book>> addbook(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(getbookbytitle), new { title = book.Title }, book);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book book)
        {
            var bookToUpdate = await _context.Books.FindAsync(id);

            if (bookToUpdate == null)
                return NotFound();

            bookToUpdate.Title = book.Title;
            bookToUpdate.Author = book.Author;

            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
