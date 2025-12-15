using Microsoft.AspNetCore.Mvc;
using biblioteka_api.DTOs;
using biblioteka_api.Services;

namespace biblioteka_api.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly ICopyService _copyService;

    public CopiesController(ICopyService copyService)
    {
        _copyService = copyService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyDto>>> GetAll()
    {
        var copies = await _copyService.GetAllAsync();
        return Ok(copies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CopyDto>> GetById(string id)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        if (!int.TryParse(id, out int copyId))
            return NotFound();
        
        var copy = await _copyService.GetByIdAsync(copyId);
        if (copy == null)
            return NotFound();

        return Ok(copy);
    }

    [HttpPost]
    public async Task<ActionResult<CopyDto>> Create([FromBody] CreateCopyDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, copy) = await _copyService.CreateAsync(dto);
        
        return result switch
        {
            OperationResult.Success => CreatedAtAction(
                nameof(GetById),
                new { id = copy!.Id },
                copy),
            OperationResult.NotFound => BadRequest("Książka nie znaleziona"),
            OperationResult.ValidationError => BadRequest("Błąd walidacji"),
            _ => BadRequest()
        };
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateCopyDto dto)
    {
        // Parse id manually to handle invalid formats (e.g., very large numbers)
        if (!int.TryParse(id, out int copyId))
            return NotFound();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _copyService.UpdateAsync(copyId, dto);
        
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
        if (!int.TryParse(id, out int copyId))
            return NotFound();

        var result = await _copyService.DeleteAsync(copyId);
        
        return result switch
        {
            OperationResult.Success => NoContent(),
            OperationResult.NotFound => NotFound(),
            _ => NotFound()
        };
    }
}

