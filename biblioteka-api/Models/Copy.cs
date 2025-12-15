namespace biblioteka_api.Models;

public class Copy
{
    public int Id { get; set; }
    public int BookId { get; set; }
    
    public Book Book { get; set; } = null!;
}

