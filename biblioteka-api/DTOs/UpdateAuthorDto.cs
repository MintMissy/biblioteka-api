using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace biblioteka_api.DTOs;

public class UpdateAuthorDto
{
    // Accept id from JSON body but ignore it (use route parameter instead)
    // Use JsonElement to accept any JSON value (including very large numbers)
    [JsonPropertyName("id")]
    public JsonElement? Id { get; set; }
    
    [Required(AllowEmptyStrings = false, ErrorMessage = "Imie jest wymagane")]
    [StringLength(255)]
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Nazwisko jest wymagane")]
    [StringLength(255)]
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;
}

