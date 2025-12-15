using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace biblioteka_api.DTOs;

public class CreateBookDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Tytuł jest wymagany")]
    [StringLength(500)]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Rok musi być dodatni")]
    [JsonPropertyName("year")]
    public int Year { get; set; }

    [Required(ErrorMessage = "IDautora jest wymagane")]
    [JsonPropertyName("authorId")]
    public int AuthorId { get; set; }
}

