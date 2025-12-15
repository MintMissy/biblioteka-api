using System.Text.Json.Serialization;

namespace biblioteka_api.DTOs;

public class BookDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("year")]
    public int Year { get; set; }
    
    [JsonPropertyName("author")]
    public AuthorDto Author { get; set; } = null!;
}

