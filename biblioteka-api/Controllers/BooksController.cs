using Microsoft.AspNetCore.Mvc;
using biblioteka_api.DTOs;
using biblioteka_api.Services;

namespace biblioteka_api.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll([FromQuery] int? authorId)
    {
        var books = await _bookService.GetAllAsync(authorId);
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookDto>> GetById(string id)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        if (!int.TryParse(id, out int bookId))
            return NotFound();
        
        var book = await _bookService.GetByIdAsync(bookId);
        if (book == null)
            return NotFound();

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, book) = await _bookService.CreateAsync(dto);
        
        return result switch
        {
            OperationResult.Success => CreatedAtAction(
                nameof(GetById),
                new { id = book!.Id },
                book),
            OperationResult.NotFound => BadRequest("Autor nie znaleziony"),
            OperationResult.ValidationError => BadRequest("Błąd walidacji"),
            _ => BadRequest()
        };
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateBookDto dto)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        if (!int.TryParse(id, out int bookId))
            return NotFound();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _bookService.UpdateAsync(bookId, dto);
        
        return result switch
        {
            OperationResult.Success => NoContent(),
            OperationResult.NotFound => NotFound(),
            OperationResult.ValidationError => BadRequest("Błąd walidacji"),
            _ => NotFound()
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        if (!int.TryParse(id, out int bookId))
            return NotFound();

        var result = await _bookService.DeleteAsync(bookId);
        
        return result switch
        {
            OperationResult.Success => NoContent(),
            OperationResult.NotFound => NotFound(),
            OperationResult.ValidationError => BadRequest("Nie można usunąć książki z kopią"),
            _ => NotFound()
        };
    }
}

