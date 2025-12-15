using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace biblioteka_api.DTOs;

public class UpdateCopyDto
{
    // Accept id from JSON body but ignore it (use route parameter instead)
    // Use JsonElement to accept any JSON value (including very large numbers)
    [JsonPropertyName("id")]
    public JsonElement? Id { get; set; }
    
    [Required(ErrorMessage = "ID książki jest wymagane")]
    [JsonPropertyName("bookId")]
    public int BookId { get; set; }
}

