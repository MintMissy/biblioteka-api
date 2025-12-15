using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace biblioteka_api.DTOs;

public class CreateAuthorDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Imie jest wymagane")]
    [StringLength(255)]
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Nazwisko jest wymagane")]
    [StringLength(255)]
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;
}

