using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BookStoreAPI.Models;

public class Author
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Author name is required.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Author name must be between 1 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public List<Book> Books { get; set; } = new();
}