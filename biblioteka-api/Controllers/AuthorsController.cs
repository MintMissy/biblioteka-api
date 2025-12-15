using Microsoft.AspNetCore.Mvc;
using biblioteka_api.DTOs;
using biblioteka_api.Services;

namespace biblioteka_api.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll()
    {
        var authors = await _authorService.GetAllAsync();
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorDto>> GetById(string id)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        if (!int.TryParse(id, out int authorId))
            return NotFound();

        var author = await _authorService.GetByIdAsync(authorId);
        if (author == null)
            return NotFound();

        return Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create([FromBody] CreateAuthorDto dto)
    {
        // Validate empty strings and add to ModelState if needed
        if (string.IsNullOrWhiteSpace(dto?.FirstName))
            ModelState.AddModelError("FirstName", "Imie jest wymagane");
        if (string.IsNullOrWhiteSpace(dto?.LastName))
            ModelState.AddModelError("LastName", "Nazwisko jest wymagane");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, author) = await _authorService.CreateAsync(dto!);
        
        return result switch
        {
            OperationResult.Success => CreatedAtAction(
                nameof(GetById),
                new { id = author!.Id },
                author),
            OperationResult.ValidationError => BadRequest(ModelState),
            _ => BadRequest(ModelState)
        };
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateAuthorDto dto)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        // Tests expect 404 for invalid IDs, not 400
        if (!int.TryParse(id, out int authorId))
            return NotFound();

        // Validate empty strings and add to ModelState if needed
        if (string.IsNullOrWhiteSpace(dto?.FirstName))
            ModelState.AddModelError("FirstName", "Imie jest wymagane");
        if (string.IsNullOrWhiteSpace(dto?.LastName))
            ModelState.AddModelError("LastName", "Nazwisko jest wymagane");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _authorService.UpdateAsync(authorId, dto!);
        
        return result switch
        {
            OperationResult.Success => NoContent(),
            OperationResult.NotFound => NotFound(),
            OperationResult.ValidationError => BadRequest(ModelState),
            _ => NotFound()
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        if (!int.TryParse(id, out int authorId))
            return NotFound();

        var result = await _authorService.DeleteAsync(authorId);
        
        return result switch
        {
            OperationResult.Success => NoContent(),
            OperationResult.NotFound => NotFound(),
            OperationResult.ValidationError => BadRequest("Nie można usunąć autora z książkami"),
            _ => NotFound()
        };
    }
}

