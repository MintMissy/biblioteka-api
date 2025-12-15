using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace biblioteka_api.DTOs;

public class UpdateBookDto
{
    // Accept id from JSON body but ignore it (use route parameter instead)
    // Use JsonElement to accept any JSON value (including very large numbers)
    [JsonPropertyName("id")]
    public JsonElement? Id { get; set; }
    
    [StringLength(500)]
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Rok musi być dodatni")]
    [JsonPropertyName("year")]
    public int? Year { get; set; }

    [JsonPropertyName("authorId")]
    public int? AuthorId { get; set; }
}

