using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreAPI.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Range(1000, 2100, ErrorMessage = "Publication year must be between 1000 and 2100.")]
    public int PublicationYear { get; set; }

    [ForeignKey("Author")]
    public int AuthorId { get; set; }

    public Author? Author { get; set; }
}