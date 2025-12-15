using System.ComponentModel.DataAnnotations;

namespace biblioteka_api.DTOs;

public class CreateCopyDto
{
    [Required(ErrorMessage = "ID książki jest wymagane")]
    public int BookId { get; set; }
}

