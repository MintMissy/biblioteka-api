using System.Text.Json.Serialization;

namespace biblioteka_api.DTOs;

public class CopyDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("book")]
    public BookDto Book { get; set; } = null!;
}

