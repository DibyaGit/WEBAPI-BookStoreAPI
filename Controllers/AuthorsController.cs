using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStoreAPI.Data;
using BookStoreAPI.Models;

namespace BookStoreAPI.Controllers;

[Route("api/authors")]
[ApiController]
public class AuthorsController : ControllerBase
{
    private readonly BookStoreContext _db;

    public AuthorsController(BookStoreContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Author>>> GetAllAuthors()
    {
        var authors = await _db.Authors.Include(a => a.Books).ToListAsync();
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Author>> GetAuthorById(int id)
    {
        var author = await _db.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);

        if (author == null)
            return NotFound(new { message = $"Author with ID {id} not found." });

        return Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult<Author>> CreateAuthor([FromBody] Author author)
    {
        if (string.IsNullOrWhiteSpace(author.Name))
            return BadRequest(new { message = "Author name is required." });

        _db.Authors.Add(author);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAuthorById), new { id = author.Id }, author);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Author>> UpdateAuthor(int id, [FromBody] Author updatedAuthor)
    {
        if (string.IsNullOrWhiteSpace(updatedAuthor.Name))
            return BadRequest(new { message = "Author name is required." });

        var author = await _db.Authors.FindAsync(id);
        if (author == null)
            return NotFound(new { message = $"Author with ID {id} not found." });

        author.Name = updatedAuthor.Name;
        await _db.SaveChangesAsync();

        return Ok(author);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAuthor(int id)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null)
            return NotFound(new { message = $"Author with ID {id} not found." });

        _db.Authors.Remove(author);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Author '{author.Name}' deleted successfully." });
    }

    [HttpGet("{authorId}/books")]
    public async Task<ActionResult<List<Book>>> GetBooksByAuthor(int authorId)
    {
        var authorExists = await _db.Authors.AnyAsync(a => a.Id == authorId);
        if (!authorExists)
            return NotFound(new { message = $"Author with ID {authorId} not found." });

        var books = await _db.Books
            .Where(b => b.AuthorId == authorId)
            .Include(b => b.Author)
            .ToListAsync();

        return Ok(books);
    }
}