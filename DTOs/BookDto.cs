namespace BookApi.DTOs;

public class BookDto
{
    public required string Title { get; set; }
    public required string Author { get; set; }
    public string? Description { get; set; }
    public int? PublishedYear { get; set; }
}
