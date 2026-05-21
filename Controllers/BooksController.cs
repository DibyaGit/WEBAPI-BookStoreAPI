using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStoreAPI.Data;
using BookStoreAPI.Models;

namespace BookStoreAPI.Controllers;

[Route("api/books")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly BookStoreContext _db;

    public BooksController(BookStoreContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAllBooks()
    {
        var books = await _db.Books.Include(b => b.Author).ToListAsync();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBookById(int id)
    {
        var book = await _db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return NotFound(new { message = $"Book with ID {id} not found." });

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook([FromBody] Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            return BadRequest(new { message = "Title is required." });

        var authorExists = await _db.Authors.AnyAsync(a => a.Id == book.AuthorId);
        if (!authorExists)
            return BadRequest(new { message = $"Author with ID {book.AuthorId} does not exist." });

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        await _db.Entry(book).Reference(b => b.Author).LoadAsync();

        return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Book>> UpdateBook(int id, [FromBody] Book updatedBook)
    {
        if (string.IsNullOrWhiteSpace(updatedBook.Title))
            return BadRequest(new { message = "Title is required." });

        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return NotFound(new { message = $"Book with ID {id} not found." });

        var authorExists = await _db.Authors.AnyAsync(a => a.Id == updatedBook.AuthorId);
        if (!authorExists)
            return BadRequest(new { message = $"Author with ID {updatedBook.AuthorId} does not exist." });

        book.Title = updatedBook.Title;
        book.PublicationYear = updatedBook.PublicationYear;
        book.AuthorId = updatedBook.AuthorId;

        await _db.SaveChangesAsync();

        await _db.Entry(book).Reference(b => b.Author).LoadAsync();

        return Ok(book);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBook(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return NotFound(new { message = $"Book with ID {id} not found." });

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Book '{book.Title}' deleted successfully." });
    }
}